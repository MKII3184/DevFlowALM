using DevFlowALM.BUS.Interfaces;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.BUS.Services;

/// <summary>
/// Cài đặt tầng Nghiệp vụ (BUS) cho Phân hệ Thành viên 1:
///   - Quản trị Dự án & Transaction Bootstrap khởi tạo đồng bộ Hạ tầng Server + Backlog nền tảng
///   - Quản trị Hồ sơ Nhân sự Developer (Role, Đơn giá giờ, Quỹ Capacity)
///   - Quản trị Product Backlog, Lọc đa tiêu chí bằng LINQ Async & Quy tắc xóa BR-04
/// </summary>
public class ProjectBacklogService : IProjectBacklogService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    // Constructor Dependency Injection: chỉ nhận Factory tạo UnitOfWork, không new cứng DbContext/DAL
    public ProjectBacklogService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public async Task InitializeSystemAsync()
    {
        await using var uow = _uowFactory.Create();
        await uow.InitializeDatabaseAsync();
    }

    public async Task<List<ProjectSummaryDto>> GetProjectsAsync()
    {
        await using var uow = _uowFactory.Create();
        var projects = await uow.Projects.GetAllWithWorkItemsAsync();

        return projects.Select(MapProjectSummary).ToList();
    }

    public async Task<ProjectSummaryDto?> GetProjectByIdAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var project = await uow.Projects.GetByIdAsync(projectId);
        return project == null ? null : MapProjectSummary(project);
    }

    /// <summary>
    /// TRANSACTION #1 (Phân hệ TV1 — Thao tác nguyên tử trên 4 bảng):
    ///   1. Projects            : Tạo mới bản ghi dự án
    ///   2. ServerEnvironments  : Tự động sinh 3 môi trường chuẩn DEV / STAGING / PRODUCTION (BR-03)
    ///   3. WorkItems           : (Tùy chọn) Sinh 2 hạng mục khởi tạo CI/CD & Thiết kế Kiến trúc
    ///   4. WorkItemHistories   : Ghi vết lịch sử khởi tạo cho 2 hạng mục trên
    /// Vì sao cần Transaction?
    ///   Nếu bước tạo môi trường hoặc starter backlog gặp lỗi, toàn bộ bản ghi Project vừa tạo ở Bước 1
    ///   sẽ bị ROLLBACK sạch sẽ — không bao giờ sinh ra "dự án mồ côi" bị thiếu Server Environments!
    /// </summary>
    public async Task<ProjectSummaryDto> CreateProjectBootstrapAsync(Project project, bool seedStarterBacklog, string actor)
    {
        if (project == null) throw new ArgumentNullException(nameof(project));

        // Kiểm tra quy tắc đầu vào BR-02 (tên, mã, ngân sách > 0, ngày kết thúc > ngày bắt đầu)
        ValidateProject(project);

        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync(); // Mở START TRANSACTION trên MySQL
        try
        {
            // Kiểm tra BR-01: Mã dự án không được trùng lặp
            if (await uow.Projects.ExistsByCodeAsync(project.ProjectCode))
            {
                throw new InvalidOperationException($"Mã dự án '{project.ProjectCode}' đã tồn tại trong hệ thống (BR-01)!");
            }

            project.SpentBudget = 0m;
            project.LoggedHours = 0m;

            // Bảng 1 (Projects): Lưu dự án để lấy ProjectId tự tăng từ MySQL
            await uow.Projects.AddAsync(project);
            await uow.SaveChangesAsync();

            // Tạo tiền tố ngắn gọn cho EnvCode và Starter ItemKey (tránh rỗng nếu user nhập đúng "PRJ-")
            string codePrefix = project.ProjectCode.Replace("PRJ-", "").Trim().Trim('-').ToUpperInvariant();
            if (string.IsNullOrEmpty(codePrefix)) codePrefix = $"P{project.ProjectId}";
            if (codePrefix.Length > 8) codePrefix = codePrefix[..8];

            // Bảng 2 (ServerEnvironments): Tự động tạo 3 môi trường chuẩn DevOps (BR-03)
            var envs = new List<ServerEnvironment>
            {
                new()
                {
                    ProjectId = project.ProjectId,
                    EnvCode = $"{codePrefix}-DEV",
                    EnvName = $"{project.ProjectCode} DEV Environment",
                    Tier = EnvironmentTier.Development,
                    ServerUrl = $"https://dev.{codePrefix.ToLowerInvariant()}.internal",
                    HealthStatus = ServerHealthStatus.Healthy
                },
                new()
                {
                    ProjectId = project.ProjectId,
                    EnvCode = $"{codePrefix}-STG",
                    EnvName = $"{project.ProjectCode} STAGING Environment",
                    Tier = EnvironmentTier.Staging,
                    ServerUrl = $"https://stg.{codePrefix.ToLowerInvariant()}.internal",
                    HealthStatus = ServerHealthStatus.Healthy
                },
                new()
                {
                    ProjectId = project.ProjectId,
                    EnvCode = $"{codePrefix}-PROD",
                    EnvName = $"{project.ProjectCode} PRODUCTION Cluster",
                    Tier = EnvironmentTier.Production,
                    ServerUrl = $"https://api.{codePrefix.ToLowerInvariant()}.vn",
                    HealthStatus = ServerHealthStatus.Healthy
                }
            };
            await uow.Releases.AddEnvironmentRangeAsync(envs);

            // Bảng 3 & 4 (WorkItems + WorkItemHistories): Khởi tạo 2 Backlog mẫu nếu người dùng tích chọn
            if (seedStarterBacklog)
            {
                string key1 = $"{codePrefix}-001";
                string key2 = $"{codePrefix}-002";

                // Bảo vệ chống trùng ItemKey nếu đã có dự án khác sinh cùng prefix
                if (await uow.WorkItems.ExistsByKeyAsync(key1)) key1 = $"{codePrefix}{project.ProjectId}-001";
                if (await uow.WorkItems.ExistsByKeyAsync(key2)) key2 = $"{codePrefix}{project.ProjectId}-002";

                var item1 = new WorkItem
                {
                    ItemKey = key1,
                    ProjectId = project.ProjectId,
                    Title = "Thiết lập Repository, CI/CD Pipeline & Docker Compose",
                    Description = "Khởi tạo luồng build/test tự động và cấu hình môi trường DEV/STAGING.",
                    ItemType = WorkItemType.TechDebt,
                    Priority = PriorityLevel.High,
                    StoryPoints = 3,
                    EstimatedHours = 8m,
                    ActualHours = 0m,
                    Status = WorkItemStatus.Backlog,
                    CreatedAt = DateTime.Now
                };

                var item2 = new WorkItem
                {
                    ItemKey = key2,
                    ProjectId = project.ProjectId,
                    Title = "Thiết kế Kiến trúc Phân lớp, ERD Cơ sở dữ liệu & Đặc tả API",
                    Description = "Chốt tài liệu đặc tả BA/Tech và khởi tạo Migration Code First.",
                    ItemType = WorkItemType.Feature,
                    Priority = PriorityLevel.Critical,
                    StoryPoints = 5,
                    EstimatedHours = 12m,
                    ActualHours = 0m,
                    Status = WorkItemStatus.Backlog,
                    CreatedAt = DateTime.Now
                };

                await uow.WorkItems.AddAsync(item1);
                await uow.WorkItems.AddAsync(item2);
                await uow.SaveChangesAsync(); // Lấy WorkItemId tự tăng trước khi ghi Audit Trail

                string actorName = string.IsNullOrWhiteSpace(actor) ? "Project Manager" : actor;
                await uow.WorkItems.AddHistoryAsync(new WorkItemHistory
                {
                    WorkItemId = item1.WorkItemId,
                    OldStatus = WorkItemStatus.Backlog,
                    NewStatus = WorkItemStatus.Backlog,
                    ChangedBy = actorName,
                    Note = $"Khởi tạo tự động cùng dự án {project.ProjectCode}",
                    ChangedAt = DateTime.Now
                });
                await uow.WorkItems.AddHistoryAsync(new WorkItemHistory
                {
                    WorkItemId = item2.WorkItemId,
                    OldStatus = WorkItemStatus.Backlog,
                    NewStatus = WorkItemStatus.Backlog,
                    ChangedBy = actorName,
                    Note = $"Khởi tạo tự động cùng dự án {project.ProjectCode}",
                    ChangedAt = DateTime.Now
                });
            }

            await uow.SaveChangesAsync();
            await uow.CommitTransactionAsync(); // COMMIT toàn bộ 4 bảng cùng lúc

            var created = await uow.Projects.GetByIdAsync(project.ProjectId);
            return MapProjectSummary(created!);
        }
        catch
        {
            await uow.RollbackTransactionAsync(); // Có bất kỳ lỗi nào -> ROLLBACK toàn bộ!
            throw;
        }
    }

    /// <summary>
    /// Cập nhật thông tin Dự án (giữ nguyên ProjectCode khóa định danh, kiểm tra ngân sách mới >= SpentBudget)
    /// </summary>
    public async Task UpdateProjectAsync(Project project)
    {
        if (project == null) throw new ArgumentNullException(nameof(project));
        ValidateProject(project);

        await using var uow = _uowFactory.Create();
        var existing = await uow.Projects.GetByIdAsync(project.ProjectId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy dự án cần cập nhật!");

        if (project.TotalBudget < existing.SpentBudget)
        {
            throw new InvalidOperationException(
                $"Ngân sách mới ({project.TotalBudget:N0}đ) không được thấp hơn số tiền đã chi ({existing.SpentBudget:N0}đ)!");
        }

        existing.ProjectName = project.ProjectName;
        existing.ClientName = project.ClientName;
        existing.TotalBudget = project.TotalBudget;
        existing.PlannedHours = project.PlannedHours;
        existing.StartDate = project.StartDate;
        existing.TargetEndDate = project.TargetEndDate;
        existing.Status = project.Status;

        await uow.SaveChangesAsync();
    }

    public async Task DeleteProjectCascadeAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            await uow.Projects.DeleteProjectCascadeDataAsync(projectId);
            await uow.SaveChangesAsync();
            await uow.CommitTransactionAsync();
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<List<DeveloperDto>> GetDevelopersAsync(bool activeOnly = false)
    {
        await using var uow = _uowFactory.Create();
        var devs = await uow.Developers.GetAllAsync(activeOnly);

        // Chuyển đổi Entity -> DeveloperDto kèm đếm số Task đang mở của từng Developer bằng LINQ
        return devs.Select(d => new DeveloperDto
        {
            DeveloperId = d.DeveloperId,
            EmployeeCode = d.EmployeeCode,
            FullName = d.FullName,
            Email = d.Email,
            RoleTitle = d.RoleTitle,
            SkillStack = d.SkillStack,
            HourlyRate = d.HourlyRate,
            DefaultSprintCapacityHours = d.DefaultSprintCapacityHours,
            ActiveTasksCount = d.AssignedWorkItems.Count(w => w.Status != WorkItemStatus.Done && w.Status != WorkItemStatus.Released),
            IsActive = d.IsActive
        }).ToList();
    }

    public async Task<DeveloperDto> CreateDeveloperAsync(Developer developer)
    {
        if (developer == null) throw new ArgumentNullException(nameof(developer));
        ValidateDeveloper(developer);

        await using var uow = _uowFactory.Create();
        if (await uow.Developers.ExistsByCodeAsync(developer.EmployeeCode))
        {
            throw new InvalidOperationException($"Mã nhân viên '{developer.EmployeeCode}' đã tồn tại (BR-01)!");
        }

        await uow.Developers.AddAsync(developer);
        await uow.SaveChangesAsync();

        return new DeveloperDto
        {
            DeveloperId = developer.DeveloperId,
            EmployeeCode = developer.EmployeeCode,
            FullName = developer.FullName,
            Email = developer.Email,
            RoleTitle = developer.RoleTitle,
            SkillStack = developer.SkillStack,
            HourlyRate = developer.HourlyRate,
            DefaultSprintCapacityHours = developer.DefaultSprintCapacityHours,
            ActiveTasksCount = 0,
            IsActive = developer.IsActive
        };
    }

    public async Task UpdateDeveloperAsync(Developer developer)
    {
        if (developer == null) throw new ArgumentNullException(nameof(developer));
        ValidateDeveloper(developer);

        await using var uow = _uowFactory.Create();
        var existing = await uow.Developers.GetByIdAsync(developer.DeveloperId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy nhân sự cần cập nhật!");

        existing.FullName = developer.FullName;
        existing.Email = developer.Email;
        existing.RoleTitle = developer.RoleTitle;
        existing.SkillStack = developer.SkillStack;
        existing.HourlyRate = developer.HourlyRate;
        existing.DefaultSprintCapacityHours = developer.DefaultSprintCapacityHours;
        existing.IsActive = developer.IsActive;

        await uow.SaveChangesAsync();
    }

    public async Task ToggleDeveloperActiveAsync(int developerId)
    {
        await using var uow = _uowFactory.Create();
        var existing = await uow.Developers.GetByIdAsync(developerId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy nhân sự!");

        existing.IsActive = !existing.IsActive;
        await uow.SaveChangesAsync();
    }

    public async Task<List<WorkItemDto>> GetWorkItemsAsync(
        int projectId,
        int? sprintId = null,
        WorkItemType? itemType = null,
        WorkItemStatus? status = null,
        bool backlogOnly = false,
        string? keyword = null)
    {
        await using var uow = _uowFactory.Create();
        var items = await uow.WorkItems.GetFilteredAsync(projectId, sprintId, itemType, status, backlogOnly, keyword);

        return items.Select(MapWorkItemDto).ToList();
    }

    /// <summary>
    /// Thêm mới 1 hạng mục vào Product Backlog kèm ghi vết lịch sử WorkItemHistory trong cùng Transaction
    /// </summary>
    public async Task<WorkItemDto> CreateWorkItemAsync(WorkItem item, string actor)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        ValidateWorkItem(item);

        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            if (await uow.WorkItems.ExistsByKeyAsync(item.ItemKey))
            {
                throw new InvalidOperationException($"Mã hạng mục '{item.ItemKey}' đã tồn tại trong hệ thống (BR-01)!");
            }

            // Mọi hạng mục tạo mới luôn bắt đầu ở trạng thái Backlog (chưa thuộc Sprint/Release nào)
            item.Status = WorkItemStatus.Backlog;
            item.SprintId = null;
            item.ReleaseId = null;
            item.ActualHours = 0m;
            item.CreatedAt = DateTime.Now;

            await uow.WorkItems.AddAsync(item);
            await uow.SaveChangesAsync();

            await uow.WorkItems.AddHistoryAsync(new WorkItemHistory
            {
                WorkItemId = item.WorkItemId,
                OldStatus = WorkItemStatus.Backlog,
                NewStatus = WorkItemStatus.Backlog,
                ChangedBy = string.IsNullOrWhiteSpace(actor) ? "Project Manager" : actor,
                Note = "Tạo mới trong Product Backlog",
                ChangedAt = DateTime.Now
            });

            await uow.SaveChangesAsync();
            await uow.CommitTransactionAsync();

            var created = await uow.WorkItems.GetByIdAsync(item.WorkItemId);
            return MapWorkItemDto(created!);
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    /// <summary>
    /// Cập nhật thông tin WorkItem.
    /// Lưu ý nghiệp vụ quan trọng: nếu Task đã nằm trong Sprint và người dùng sửa EstimatedHours,
    /// Transaction sẽ đồng bộ tính lại SprintAllocation.AllocatedHours và kiểm tra lại Capacity Guard (BR-05)!
    /// </summary>
    public async Task UpdateWorkItemAsync(WorkItem item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        ValidateWorkItem(item);

        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            var existing = await uow.WorkItems.GetByIdAsync(item.WorkItemId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy hạng mục cần cập nhật!");

            if (existing.Status == WorkItemStatus.Released)
            {
                throw new InvalidOperationException("Không thể chỉnh sửa hạng mục đã được đóng gói phát hành (Released)!");
            }

            // Kiểm tra và đồng bộ lại Capacity nếu giờ ước lượng của Task đang trong Sprint bị thay đổi
            decimal deltaHours = item.EstimatedHours - existing.EstimatedHours;
            if (deltaHours != 0m && existing.SprintId.HasValue && existing.AssigneeId.HasValue)
            {
                var alloc = await uow.Sprints.GetAllocationAsync(existing.SprintId.Value, existing.AssigneeId.Value, track: true);
                if (alloc != null)
                {
                    decimal newAllocated = alloc.AllocatedHours + deltaHours;
                    if (newAllocated > alloc.MaxCapacityHours)
                    {
                        throw new InvalidOperationException(
                            $"Không thể tăng giờ ước lượng: vượt quá tải Capacity của Developer ({newAllocated:0.#}h / {alloc.MaxCapacityHours:0.#}h tối đa)!");
                    }
                    alloc.AllocatedHours = Math.Max(0m, newAllocated);
                }
            }

            existing.Title = item.Title;
            existing.Description = item.Description;
            existing.ItemType = item.ItemType;
            existing.Priority = item.Priority;
            existing.StoryPoints = item.StoryPoints;
            existing.EstimatedHours = item.EstimatedHours;

            await uow.SaveChangesAsync();
            await uow.CommitTransactionAsync();
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    /// <summary>
    /// Xóa một hạng mục khỏi Product Backlog — thực thi nghiêm ngặt quy tắc BR-04:
    /// Chỉ được xóa khi còn ở trạng thái Backlog (chưa vào Sprint) và chưa có bản ghi WorkLog nào.
    /// </summary>
    public async Task DeleteBacklogItemAsync(int workItemId)
    {
        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            var existing = await uow.WorkItems.GetByIdAsync(workItemId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy hạng mục cần xóa!");

            if (existing.Status != WorkItemStatus.Backlog || existing.SprintId.HasValue)
            {
                throw new InvalidOperationException("Quy tắc BR-04: Chỉ được xóa hạng mục khi đang ở trạng thái Backlog (chưa đưa vào Sprint)!");
            }

            if (await uow.WorkItems.HasWorkLogsAsync(workItemId))
            {
                throw new InvalidOperationException("Quy tắc BR-04: Không thể xóa hạng mục đã phát sinh nhật ký giờ công WorkLog!");
            }

            // Xóa lịch sử WorkItemHistory trước để thỏa ràng buộc khóa ngoại DeleteBehavior.Restrict trên MySQL
            await uow.WorkItems.RemoveHistoriesByWorkItemIdAsync(workItemId);

            uow.WorkItems.Remove(existing);
            await uow.SaveChangesAsync();
            await uow.CommitTransactionAsync();
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    // =========================================================================
    // CÁC HÀM KIỂM TRA DỮ LIỆU ĐẦU VÀO (VALIDATION RULES BR-01, BR-02)
    // =========================================================================
    private static void ValidateProject(Project project)
    {
        if (string.IsNullOrWhiteSpace(project.ProjectCode))
            throw new ArgumentException("Mã dự án không được để trống!");
        project.ProjectCode = project.ProjectCode.Trim().ToUpperInvariant();
        if (project.ProjectCode.Length > 20)
            throw new ArgumentException("Mã dự án tối đa 20 ký tự!");

        if (string.IsNullOrWhiteSpace(project.ProjectName))
            throw new ArgumentException("Tên dự án không được để trống!");
        project.ProjectName = project.ProjectName.Trim();

        project.ClientName = string.IsNullOrWhiteSpace(project.ClientName) ? "Internal CSE" : project.ClientName.Trim();

        if (project.TotalBudget <= 0)
            throw new ArgumentException("Ngân sách dự án phải lớn hơn 0 (BR-02)!");
        if (project.PlannedHours <= 0)
            throw new ArgumentException("Quỹ giờ dự kiến phải lớn hơn 0 (BR-02)!");
        if (project.TargetEndDate.Date <= project.StartDate.Date)
            throw new ArgumentException("Ngày dự kiến hoàn thành phải lớn hơn ngày bắt đầu (BR-02)!");
    }

    private static void ValidateDeveloper(Developer dev)
    {
        if (string.IsNullOrWhiteSpace(dev.EmployeeCode))
            throw new ArgumentException("Mã nhân viên không được để trống!");
        dev.EmployeeCode = dev.EmployeeCode.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(dev.FullName))
            throw new ArgumentException("Họ tên nhân sự không được để trống!");
        dev.FullName = dev.FullName.Trim();

        if (string.IsNullOrWhiteSpace(dev.Email) || !dev.Email.Contains('@'))
            throw new ArgumentException("Email nhân sự không hợp lệ!");
        dev.Email = dev.Email.Trim();

        dev.SkillStack = string.IsNullOrWhiteSpace(dev.SkillStack) ? "C#, .NET" : dev.SkillStack.Trim();

        if (dev.HourlyRate <= 0)
            throw new ArgumentException("Đơn giá giờ công phải lớn hơn 0!");
        if (dev.DefaultSprintCapacityHours <= 0 || dev.DefaultSprintCapacityHours > 160)
            throw new ArgumentException("Quỹ giờ Sprint mặc định phải nằm trong khoảng 1 đến 160 giờ!");
    }

    private static void ValidateWorkItem(WorkItem item)
    {
        if (string.IsNullOrWhiteSpace(item.ItemKey))
            throw new ArgumentException("Mã hạng mục (ItemKey) không được để trống!");
        item.ItemKey = item.ItemKey.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(item.Title))
            throw new ArgumentException("Tiêu đề công việc không được để trống!");
        item.Title = item.Title.Trim();
        item.Description = (item.Description ?? string.Empty).Trim();

        if (item.StoryPoints < 1 || item.StoryPoints > 21)
            throw new ArgumentException("Story Points phải nằm trong khoảng từ 1 đến 21 (BR-02)!");
        if (item.EstimatedHours <= 0)
            throw new ArgumentException("Giờ ước lượng (EstimatedHours) phải lớn hơn 0 (BR-02)!");
    }

    internal static ProjectSummaryDto MapProjectSummary(Project p) => new()
    {
        ProjectId = p.ProjectId,
        ProjectCode = p.ProjectCode,
        ProjectName = p.ProjectName,
        ClientName = p.ClientName,
        TotalBudget = p.TotalBudget,
        SpentBudget = p.SpentBudget,
        PlannedHours = p.PlannedHours,
        LoggedHours = p.LoggedHours,
        TotalItems = p.WorkItems.Count,
        DoneItems = p.WorkItems.Count(w => w.Status == WorkItemStatus.Done || w.Status == WorkItemStatus.Released),
        Status = p.Status,
        StartDate = p.StartDate,
        TargetEndDate = p.TargetEndDate
    };

    internal static WorkItemDto MapWorkItemDto(WorkItem w) => new()
    {
        WorkItemId = w.WorkItemId,
        ItemKey = w.ItemKey,
        ProjectId = w.ProjectId,
        ProjectCode = w.Project?.ProjectCode ?? string.Empty,
        SprintId = w.SprintId,
        SprintName = w.Sprint != null ? w.Sprint.SprintCode : "(Product Backlog)",
        AssigneeId = w.AssigneeId,
        AssigneeName = w.Assignee != null ? w.Assignee.FullName : "(Chưa gán)",
        ReleaseId = w.ReleaseId,
        ReleaseVersion = w.Release != null ? w.Release.VersionTag : "-",
        Title = w.Title,
        Description = w.Description,
        ItemType = w.ItemType,
        Priority = w.Priority,
        StoryPoints = w.StoryPoints,
        EstimatedHours = w.EstimatedHours,
        ActualHours = w.ActualHours,
        Status = w.Status,
        CreatedAt = w.CreatedAt
    };
}
