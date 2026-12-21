using System.Text;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.BUS.Services;

/// <summary>
/// Cài đặt tầng Nghiệp vụ (BUS) cho Phân hệ Thành viên 3 (Costing & Dashboard) và Thành viên 4 (Release & DevOps):
///   - Transaction #4 (5 bảng): Ghi nhận WorkLog Timesheet, tự chuyển Todo -> InProgress & Khấu trừ Ngân sách Dự án (BR-08, BR-09)
///   - Transaction #5a (3 bảng): Đóng gói các Task Done thành ReleasePackage & tự sinh ReleaseNotes (BR-10)
///   - Transaction #5b (3 bảng): Triển khai Server kèm Cổng chất lượng Staging -> Production (Quality Gate BR-11)
///   - Transaction #5c (5 bảng): Rollback khẩn cấp Server về bản trước & mở lại Task lỗi về QAVerify (BR-12)
///   - Tổng hợp KPI cho Dashboard Tổng quan
/// </summary>
public class ReleaseCostingService : IReleaseCostingService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public ReleaseCostingService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public async Task<List<WorkLogDto>> GetWorkLogsByProjectAsync(int projectId, int? sprintId = null)
    {
        await using var uow = _uowFactory.Create();
        var logs = await uow.WorkLogs.GetByProjectAsync(projectId, sprintId);

        return logs.Select(l => new WorkLogDto
        {
            WorkLogId = l.WorkLogId,
            WorkItemId = l.WorkItemId,
            ItemKey = l.WorkItem?.ItemKey ?? string.Empty,
            ItemTitle = l.WorkItem?.Title ?? string.Empty,
            DeveloperId = l.DeveloperId,
            DeveloperName = l.Developer?.FullName ?? string.Empty,
            WorkDate = l.WorkDate,
            HoursSpent = l.HoursSpent,
            HourlyRateSnapshot = l.HoursSpent > 0 ? Math.Round(l.CostAmount / l.HoursSpent, 0) : 0m,
            CostAmount = l.CostAmount,
            WorkNote = l.WorkNote,
            IsApproved = l.IsApproved
        }).ToList();
    }

    /// <summary>
    /// TRANSACTION #4 (Phân hệ TV3 — Thao tác nguyên tử trên 5 BẢNG cùng lúc):
    ///   1. WorkLogs          : Chèn bản ghi giờ công kèm CostAmount = HoursSpent * Developer.HourlyRate
    ///   2. WorkItems         : Cộng ActualHours và tự động chuyển Todo -> InProgress (BR-09)
    ///   3. WorkItemHistories : Ghi vết lịch sử nếu WorkItem tự chuyển trạng thái ở bước 2
    ///   4. SprintAllocations : Cộng giờ thực tế LoggedHours của Developer trong Sprint
    ///   5. Projects          : Cộng Project.LoggedHours & khấu trừ Project.SpentBudget += CostAmount
    /// Kiểm soát trần ngân sách (BR-08):
    ///   Nếu Project.SpentBudget > Project.TotalBudget -> ROLLBACK toàn bộ 5 bảng để tổng tiền luôn khớp tuyệt đối!
    /// </summary>
    public async Task<WorkLogDto> LogWorkAndBurnBudgetAsync(
        int workItemId,
        int developerId,
        DateTime workDate,
        decimal hoursSpent,
        string workNote,
        string actor)
    {
        if (hoursSpent <= 0 || hoursSpent > 16m)
            throw new ArgumentException("Số giờ ghi nhận mỗi lần phải lớn hơn 0 và không vượt quá 16 giờ (BR-08)!");
        if (workDate.Date > DateTime.Today)
            throw new ArgumentException("Ngày ghi nhận công việc không được lớn hơn ngày hiện tại!");

        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            var item = await uow.WorkItems.GetByIdAsync(workItemId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy hạng mục công việc!");

            if (item.Status == WorkItemStatus.Backlog || item.Status == WorkItemStatus.Released)
                throw new InvalidOperationException("Chỉ được ghi nhận Worklog cho các hạng mục đang triển khai trong Sprint (không ở Backlog/Released)!");

            var dev = await uow.Developers.GetByIdAsync(developerId)
                ?? throw new InvalidOperationException("Không tìm thấy Developer!");

            var project = await uow.Projects.GetByIdAsync(item.ProjectId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy Dự án!");

            if (project.Status == ProjectStatus.Completed || project.Status == ProjectStatus.OnHold)
                throw new InvalidOperationException($"Dự án '{project.ProjectCode}' đang ở trạng thái {project.Status}, không thể ghi nhận chi phí mới!");

            // Tính chi phí theo đơn giá giờ công hiện hành của Developer
            decimal costAmount = Math.Round(hoursSpent * dev.HourlyRate, 2);

            // Bảng 1 (WorkLogs): Lưu nhật ký giờ công
            var log = new WorkLog
            {
                WorkItemId = workItemId,
                DeveloperId = developerId,
                WorkDate = workDate.Date,
                HoursSpent = hoursSpent,
                CostAmount = costAmount,
                WorkNote = string.IsNullOrWhiteSpace(workNote) ? "Thực hiện phát triển & kiểm thử" : workNote.Trim(),
                IsApproved = true
            };
            await uow.WorkLogs.AddAsync(log);

            // Bảng 2 & 3 (WorkItems + WorkItemHistories): Cộng giờ thực tế & tự kích hoạt InProgress (BR-09)
            item.ActualHours += hoursSpent;
            if (item.Status == WorkItemStatus.Todo)
            {
                item.Status = WorkItemStatus.InProgress;
                await uow.WorkItems.AddHistoryAsync(new WorkItemHistory
                {
                    WorkItemId = item.WorkItemId,
                    OldStatus = WorkItemStatus.Todo,
                    NewStatus = WorkItemStatus.InProgress,
                    ChangedBy = string.IsNullOrWhiteSpace(actor) ? dev.FullName : actor,
                    Note = $"Tự động chuyển InProgress khi ghi nhận {hoursSpent:0.#}h WorkLog (BR-09)",
                    ChangedAt = DateTime.Now
                });
            }

            // Bảng 4 (SprintAllocations): Cộng giờ thực tế đã log trong Sprint của Developer
            if (item.SprintId.HasValue)
            {
                var alloc = await uow.Sprints.GetAllocationAsync(item.SprintId.Value, developerId, track: true);
                if (alloc != null)
                {
                    alloc.LoggedHours += hoursSpent;
                }
            }

            // Bảng 5 (Projects): Cập nhật tổng giờ & khấu trừ ngân sách dự án
            project.LoggedHours += hoursSpent;
            project.SpentBudget += costAmount;

            await uow.SaveChangesAsync(); // Ghi tạm trong Transaction

            // CHỐT CHẶN TRẦN NGÂN SÁCH (BR-08): Nếu vượt TotalBudget -> ném lỗi để ROLLBACK toàn bộ 5 bảng!
            if (project.SpentBudget > project.TotalBudget)
            {
                decimal remainingBefore = project.TotalBudget - (project.SpentBudget - costAmount);
                throw new InvalidOperationException(
                    $"VƯỢT TRẦN NGÂN SÁCH DỰ ÁN (BR-08) — ROLLBACK GIAO DỊCH!\n" +
                    $"Chi phí phát sinh: {costAmount:N0}đ ({hoursSpent:0.#}h × {dev.HourlyRate:N0}đ/h)\n" +
                    $"Ngân sách còn lại của {project.ProjectCode}: {remainingBefore:N0}đ.");
            }

            await uow.CommitTransactionAsync(); // COMMIT cả 5 bảng cùng lúc

            return new WorkLogDto
            {
                WorkLogId = log.WorkLogId,
                WorkItemId = item.WorkItemId,
                ItemKey = item.ItemKey,
                ItemTitle = item.Title,
                DeveloperId = dev.DeveloperId,
                DeveloperName = dev.FullName,
                WorkDate = log.WorkDate,
                HoursSpent = log.HoursSpent,
                HourlyRateSnapshot = dev.HourlyRate,
                CostAmount = log.CostAmount,
                WorkNote = log.WorkNote,
                IsApproved = log.IsApproved
            };
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<List<WorkItemDto>> GetDoneUnpackagedItemsAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var items = await uow.WorkItems.GetDoneUnpackagedAsync(projectId);
        return items.Select(ProjectBacklogService.MapWorkItemDto).ToList();
    }

    public async Task<List<ReleasePackageDto>> GetReleasesByProjectAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var releases = await uow.Releases.GetReleasesByProjectAsync(projectId);

        return releases.Select(r => new ReleasePackageDto
        {
            ReleaseId = r.ReleaseId,
            ProjectId = r.ProjectId,
            VersionTag = r.VersionTag,
            ReleaseTitle = r.ReleaseTitle,
            BuildNumber = r.BuildNumber,
            Status = r.Status,
            IncludedItemsCount = r.WorkItems.Count,
            TotalStoryPoints = r.WorkItems.Sum(w => w.StoryPoints),
            ContainsHotfix = r.WorkItems.Any(w => w.ItemType == WorkItemType.Hotfix),
            PassedStaging = r.DeploymentRecords.Any(d =>
                d.ActionType == DeploymentAction.Deploy &&
                d.ResultStatus == DeploymentResult.Success &&
                d.Environment != null &&
                d.Environment.Tier == EnvironmentTier.Staging),
            ReleaseNotes = r.ReleaseNotes,
            CreatedAt = r.CreatedAt
        }).ToList();
    }

    /// <summary>
    /// TRANSACTION #5a (Phân hệ TV4 — Đóng gói Bản phát hành trên 3 bảng):
    ///   1. ReleasePackages   : Tạo bản phát hành mới ở trạng thái Draft với ReleaseNotes tự sinh
    ///   2. WorkItems         : Kiểm tra BR-10 (phải ở Done & chưa có ReleaseId), gán ReleaseId & khóa sang Released
    ///   3. WorkItemHistories : Lưu vết Audit Trail từng hạng mục được đóng gói
    /// </summary>
    public async Task<ReleasePackageDto> CreateReleasePackageAsync(
        int projectId,
        string versionTag,
        string releaseTitle,
        string buildNumber,
        List<int> doneWorkItemIds,
        string actor)
    {
        if (string.IsNullOrWhiteSpace(versionTag))
            throw new ArgumentException("Version Tag (VD: v1.1.0) không được để trống!");
        versionTag = versionTag.Trim();

        if (string.IsNullOrWhiteSpace(releaseTitle))
            throw new ArgumentException("Tiêu đề bản phát hành không được để trống!");
        releaseTitle = releaseTitle.Trim();

        buildNumber = string.IsNullOrWhiteSpace(buildNumber)
            ? $"build-{DateTime.Now:yyyyMMdd.HHmm}"
            : buildNumber.Trim();

        if (doneWorkItemIds == null || doneWorkItemIds.Count == 0)
            throw new ArgumentException("Vui lòng chọn ít nhất 1 hạng mục ở trạng thái Done để đóng gói!");

        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            if (await uow.Releases.ExistsVersionTagAsync(projectId, versionTag))
                throw new InvalidOperationException($"Phiên bản '{versionTag}' đã tồn tại trong dự án này (BR-01)!");

            var items = await uow.WorkItems.GetByIdsAsync(doneWorkItemIds, track: true);
            if (items.Count != doneWorkItemIds.Distinct().Count())
                throw new InvalidOperationException("Danh sách hạng mục đóng gói có phần tử không tồn tại!");

            // Tự động biên soạn ReleaseNotes và xác minh quy tắc BR-10 cho từng item
            var notesBuilder = new StringBuilder();
            foreach (var item in items)
            {
                if (item.ProjectId != projectId)
                    throw new InvalidOperationException($"Hạng mục '{item.ItemKey}' không thuộc dự án hiện tại!");

                if (item.Status != WorkItemStatus.Done || item.ReleaseId.HasValue)
                    throw new InvalidOperationException($"Quy tắc BR-10: Hạng mục '{item.ItemKey}' phải ở trạng thái Done và chưa thuộc bản Release nào!");

                notesBuilder.AppendLine($"- [{item.ItemType}] {item.ItemKey}: {item.Title} ({item.StoryPoints} SP)");
            }

            string releaseNotes = notesBuilder.ToString().Trim();
            if (releaseNotes.Length > 1000) releaseNotes = releaseNotes[..997] + "...";

            // Bảng 1 (ReleasePackages): Tạo gói phát hành và lấy ReleaseId tự tăng
            var release = new ReleasePackage
            {
                ProjectId = projectId,
                VersionTag = versionTag,
                ReleaseTitle = releaseTitle,
                BuildNumber = buildNumber,
                ReleaseNotes = releaseNotes,
                Status = ReleaseStatus.Draft,
                CreatedAt = DateTime.Now
            };

            await uow.Releases.AddReleaseAsync(release);
            await uow.SaveChangesAsync();

            // Bảng 2 & 3 (WorkItems + WorkItemHistories): Gắn ReleaseId và khóa trạng thái Released
            foreach (var item in items)
            {
                item.ReleaseId = release.ReleaseId;
                item.Status = WorkItemStatus.Released;

                await uow.WorkItems.AddHistoryAsync(new WorkItemHistory
                {
                    WorkItemId = item.WorkItemId,
                    OldStatus = WorkItemStatus.Done,
                    NewStatus = WorkItemStatus.Released,
                    ChangedBy = string.IsNullOrWhiteSpace(actor) ? "Release Engineer" : actor,
                    Note = $"Đóng gói vào bản phát hành {versionTag} ({buildNumber})",
                    ChangedAt = DateTime.Now
                });
            }

            await uow.SaveChangesAsync();
            await uow.CommitTransactionAsync();

            return new ReleasePackageDto
            {
                ReleaseId = release.ReleaseId,
                ProjectId = release.ProjectId,
                VersionTag = release.VersionTag,
                ReleaseTitle = release.ReleaseTitle,
                BuildNumber = release.BuildNumber,
                Status = release.Status,
                IncludedItemsCount = items.Count,
                TotalStoryPoints = items.Sum(i => i.StoryPoints),
                ContainsHotfix = items.Any(i => i.ItemType == WorkItemType.Hotfix),
                PassedStaging = false,
                ReleaseNotes = release.ReleaseNotes,
                CreatedAt = release.CreatedAt
            };
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<List<EnvironmentStatusDto>> GetEnvironmentsByProjectAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var envs = await uow.Releases.GetEnvironmentsByProjectAsync(projectId);
        var history = await uow.Releases.GetDeploymentHistoryByProjectAsync(projectId);

        var result = new List<EnvironmentStatusDto>();
        foreach (var env in envs)
        {
            // Tìm lượt Deploy thành công gần nhất của phiên bản đang chạy để xác định khả năng Rollback (BR-12)
            var lastDeployForCurrent = env.CurrentReleaseId.HasValue
                ? history.FirstOrDefault(d =>
                    d.EnvironmentId == env.EnvironmentId &&
                    d.ActionType == DeploymentAction.Deploy &&
                    d.ResultStatus == DeploymentResult.Success &&
                    d.ReleaseId == env.CurrentReleaseId.Value &&
                    d.PreviousReleaseId.HasValue)
                : null;

            result.Add(new EnvironmentStatusDto
            {
                EnvironmentId = env.EnvironmentId,
                ProjectId = env.ProjectId,
                EnvCode = env.EnvCode,
                EnvName = env.EnvName,
                Tier = env.Tier,
                ServerUrl = env.ServerUrl,
                CurrentReleaseId = env.CurrentReleaseId,
                CurrentVersionTag = env.CurrentRelease?.VersionTag ?? "(Chưa triển khai)",
                HealthStatus = env.HealthStatus,
                LastDeployedAt = env.LastDeployedAt,
                CanRollback = lastDeployForCurrent != null,
                PreviousVersionTag = lastDeployForCurrent?.PreviousRelease?.VersionTag ?? "-"
            });
        }

        return result;
    }

    public async Task<List<DeploymentRecordDto>> GetDeploymentHistoryAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var records = await uow.Releases.GetDeploymentHistoryByProjectAsync(projectId);

        return records.Select(d => new DeploymentRecordDto
        {
            DeploymentId = d.DeploymentId,
            EnvironmentName = d.Environment != null ? $"{d.Environment.EnvCode} ({d.Environment.Tier})" : string.Empty,
            VersionTag = d.Release?.VersionTag ?? string.Empty,
            PreviousVersionTag = d.PreviousRelease?.VersionTag ?? "-",
            ActionTypeText = d.ActionType.ToString(),
            ResultStatusText = d.ResultStatus.ToString(),
            DeployedBy = d.DeployedBy,
            DeploymentLog = d.DeploymentLog,
            DeployedAt = d.DeployedAt
        }).ToList();
    }

    /// <summary>
    /// TRANSACTION #5b (Phân hệ TV4 — Triển khai Server kèm Cổng Chất lượng Quality Gate BR-11):
    /// Thao tác nguyên tử trên 3 bảng:
    ///   1. ReleasePackages    : Cập nhật Status (StagingDeployed / ProductionLive) và hạ bản cũ sang Deprecated
    ///   2. ServerEnvironments : Cập nhật CurrentReleaseId, HealthStatus = Healthy, LastDeployedAt
    ///   3. DeploymentRecords  : Ghi nhật ký Deploy kèm PreviousReleaseId để hỗ trợ Rollback về sau
    /// Quy tắc Quality Gate (BR-11):
    ///   Khi đích là PRODUCTION, bắt buộc bản Release đã từng Deploy thành công lên STAGING trước đó
    ///   (ngoại trừ gói có chứa hạng mục Hotfix và kỹ sư bật cờ emergencyHotfixBypass).
    /// </summary>
    public async Task DeployReleaseAsync(int releaseId, int environmentId, string deployedBy, bool emergencyHotfixBypass = false)
    {
        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            var release = await uow.Releases.GetReleaseByIdAsync(releaseId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy gói phát hành Release!");

            var env = await uow.Releases.GetEnvironmentByIdAsync(environmentId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy môi trường máy chủ!");

            if (release.ProjectId != env.ProjectId)
                throw new InvalidOperationException("Bản phát hành và môi trường Server không thuộc cùng dự án!");

            if (release.Status == ReleaseStatus.RolledBack)
                throw new InvalidOperationException($"Bản '{release.VersionTag}' đã bị đánh dấu RolledBack vì sự cố, không thể triển khai lại!");

            if (env.CurrentReleaseId == release.ReleaseId)
                throw new InvalidOperationException($"Môi trường '{env.EnvName}' hiện đang chạy sẵn phiên bản {release.VersionTag}!");

            // Kiểm tra CỔNG CHẤT LƯỢNG QUALITY GATE (BR-11) đối với môi trường Production
            string gateNote = "Standard pipeline deployment";
            if (env.Tier == EnvironmentTier.Production)
            {
                bool passedStaging = await uow.Releases.HasSuccessfulStagingDeployAsync(releaseId);
                if (!passedStaging)
                {
                    bool containsHotfix = release.WorkItems.Any(w => w.ItemType == WorkItemType.Hotfix);
                    if (!(emergencyHotfixBypass && containsHotfix))
                    {
                        throw new InvalidOperationException(
                            $"CỔNG CHẤT LƯỢNG QUALITY GATE (BR-11) ĐÃ CHẶN TRIỂN KHAI!\n" +
                            $"Phiên bản '{release.VersionTag}' chưa được triển khai kiểm thử thành công trên STAGING.\n" +
                            $"Hãy Deploy lên STAGING trước (hoặc đánh dấu Hotfix Bypass nếu gói có chứa hạng mục Hotfix).");
                    }

                    gateNote = "Emergency Hotfix Bypass (Production fast-track)";
                }
                else
                {
                    gateNote = "Passed Staging Quality Gate -> Production Rollout";
                }
            }

            // Lưu lại ID phiên bản đang chạy trước khi thay thế (làm điểm khôi phục cho BR-12)
            int? previousReleaseId = env.CurrentReleaseId;

            // Bảng 1 (ReleasePackages): Hạ trạng thái bản Production cũ sang Deprecated
            if (env.Tier == EnvironmentTier.Production && previousReleaseId.HasValue)
            {
                var prevRelease = await uow.Releases.GetReleaseByIdAsync(previousReleaseId.Value, track: true);
                if (prevRelease != null && prevRelease.Status == ReleaseStatus.ProductionLive)
                {
                    prevRelease.Status = ReleaseStatus.Deprecated;
                }
            }

            // Bảng 2 (ServerEnvironments): Trỏ Server sang phiên bản mới
            env.CurrentReleaseId = release.ReleaseId;
            env.HealthStatus = ServerHealthStatus.Healthy;
            env.LastDeployedAt = DateTime.Now;

            if (env.Tier == EnvironmentTier.Production)
            {
                release.Status = ReleaseStatus.ProductionLive;
            }
            else if (env.Tier == EnvironmentTier.Staging && release.Status == ReleaseStatus.Draft)
            {
                release.Status = ReleaseStatus.StagingDeployed;
            }

            // Bảng 3 (DeploymentRecords): Ghi nhật ký triển khai
            await uow.Releases.AddDeploymentRecordAsync(new DeploymentRecord
            {
                ReleaseId = release.ReleaseId,
                EnvironmentId = env.EnvironmentId,
                PreviousReleaseId = previousReleaseId,
                ActionType = DeploymentAction.Deploy,
                DeployedBy = string.IsNullOrWhiteSpace(deployedBy) ? "DevOps Engineer" : deployedBy,
                ResultStatus = DeploymentResult.Success,
                DeploymentLog = $"[{env.EnvCode}] Triển khai {release.VersionTag} ({release.BuildNumber}). {gateNote}.",
                DeployedAt = DateTime.Now
            });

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
    /// TRANSACTION #5c (Phân hệ TV4 — Rollback Khẩn cấp Server về bản ổn định trước đó trên 5 BẢNG — BR-12):
    ///   1. ReleasePackages    : Đánh dấu bản lỗi -> RolledBack; khôi phục bản cũ -> ProductionLive / StagingDeployed
    ///   2. ServerEnvironments : Đưa CurrentReleaseId quay về bản ổn định cũ, đánh dấu HealthStatus = RolledBack
    ///   3. WorkItems          : Tự động mở lại toàn bộ Task thuộc bản lỗi từ Released -> QAVerify & gỡ ReleaseId để Dev sửa vá
    ///   4. WorkItemHistories  : Ghi Audit Trail nguyên nhân mở lại cho từng Task
    ///   5. DeploymentRecords  : Ghi nhận 1 bản ghi ActionType = Rollback làm bằng chứng sự cố
    /// </summary>
    public async Task RollbackEnvironmentAsync(int environmentId, string operatorName, string reason)
    {
        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            var env = await uow.Releases.GetEnvironmentByIdAsync(environmentId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy môi trường máy chủ!");

            if (!env.CurrentReleaseId.HasValue)
                throw new InvalidOperationException($"Môi trường '{env.EnvName}' chưa chạy bản phát hành nào để Rollback!");

            int faultyReleaseId = env.CurrentReleaseId.Value;
            var envHistory = await uow.Releases.GetDeploymentHistoryByEnvironmentAsync(environmentId);

            // Truy vết phiên bản ổn định liền trước từ bản ghi Deploy gần nhất của phiên bản đang chạy
            var lastDeploy = envHistory.FirstOrDefault(d =>
                d.ActionType == DeploymentAction.Deploy &&
                d.ResultStatus == DeploymentResult.Success &&
                d.ReleaseId == faultyReleaseId &&
                d.PreviousReleaseId.HasValue);

            if (lastDeploy == null || !lastDeploy.PreviousReleaseId.HasValue)
                throw new InvalidOperationException(
                    $"Quy tắc BR-12: Không tìm thấy phiên bản ổn định liền trước trên '{env.EnvName}' để thực hiện Rollback!");

            int stableReleaseId = lastDeploy.PreviousReleaseId.Value;

            var faultyRelease = await uow.Releases.GetReleaseByIdAsync(faultyReleaseId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy bản phát hành hiện tại!");
            var stableRelease = await uow.Releases.GetReleaseByIdAsync(stableReleaseId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy bản phát hành ổn định trước đó!");

            string actor = string.IsNullOrWhiteSpace(operatorName) ? "DevOps Engineer" : operatorName;
            string cleanReason = string.IsNullOrWhiteSpace(reason) ? "Phát hiện lỗi nghiêm trọng sau triển khai" : reason.Trim();

            // Bảng 1 (ReleasePackages): Đánh dấu bản lỗi và khôi phục bản ổn định
            faultyRelease.Status = ReleaseStatus.RolledBack;
            stableRelease.Status = env.Tier == EnvironmentTier.Production
                ? ReleaseStatus.ProductionLive
                : ReleaseStatus.StagingDeployed;

            // Bảng 2 (ServerEnvironments): Trả máy chủ về phiên bản ổn định
            env.CurrentReleaseId = stableRelease.ReleaseId;
            env.HealthStatus = ServerHealthStatus.RolledBack;
            env.LastDeployedAt = DateTime.Now;

            // Bảng 3 & 4 (WorkItems + WorkItemHistories): Mở lại các Task lỗi về QAVerify để kiểm định/vá lỗi cho bản patch tiếp theo
            var faultyItems = await uow.WorkItems.GetByReleaseIdAsync(faultyReleaseId, track: true);
            foreach (var wi in faultyItems)
            {
                WorkItemStatus oldStatus = wi.Status;
                wi.Status = WorkItemStatus.QAVerify;
                wi.ReleaseId = null;

                await uow.WorkItems.AddHistoryAsync(new WorkItemHistory
                {
                    WorkItemId = wi.WorkItemId,
                    OldStatus = oldStatus,
                    NewStatus = WorkItemStatus.QAVerify,
                    ChangedBy = actor,
                    Note = $"Mở lại kiểm định do Rollback {faultyRelease.VersionTag} trên {env.EnvCode}: {cleanReason}",
                    ChangedAt = DateTime.Now
                });
            }

            // Bảng 5 (DeploymentRecords): Lưu nhật ký sự cố Rollback
            await uow.Releases.AddDeploymentRecordAsync(new DeploymentRecord
            {
                ReleaseId = stableRelease.ReleaseId,
                EnvironmentId = env.EnvironmentId,
                PreviousReleaseId = faultyRelease.ReleaseId,
                ActionType = DeploymentAction.Rollback,
                DeployedBy = actor,
                ResultStatus = DeploymentResult.Success,
                DeploymentLog = $"[ROLLBACK {env.EnvCode}] Hoàn tác từ {faultyRelease.VersionTag} về {stableRelease.VersionTag}. Lý do: {cleanReason}",
                DeployedAt = DateTime.Now
            });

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
    /// Truy vấn tổng hợp đa bảng bằng LINQ phục vụ Dashboard KPI & thanh tiêu đề Header MainForm
    /// </summary>
    public async Task<ProjectDashboardKpiDto> GetProjectDashboardKpiAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var project = await uow.Projects.GetByIdAsync(projectId)
            ?? throw new InvalidOperationException("Không tìm thấy dự án!");

        var sprints = await uow.Sprints.GetByProjectAsync(projectId);
        var activeSprint = sprints.FirstOrDefault(s => s.Status == SprintStatus.Active);

        // Tính phần trăm tải trung bình của toàn đội trong Sprint Active bằng LINQ Average()
        decimal avgLoad = 0m;
        if (activeSprint != null)
        {
            var allocs = await uow.Sprints.GetAllocationsBySprintAsync(activeSprint.SprintId);
            if (allocs.Count > 0)
            {
                avgLoad = Math.Round(allocs.Average(a => a.MaxCapacityHours > 0 ? a.AllocatedHours * 100m / a.MaxCapacityHours : 0m), 1);
            }
        }

        var envs = await uow.Releases.GetEnvironmentsByProjectAsync(projectId);
        var prodEnv = envs.FirstOrDefault(e => e.Tier == EnvironmentTier.Production);
        var deploys = await uow.Releases.GetDeploymentHistoryByProjectAsync(projectId);

        var items = project.WorkItems;
        return new ProjectDashboardKpiDto
        {
            ProjectId = project.ProjectId,
            ProjectCode = project.ProjectCode,
            ProjectName = project.ProjectName,
            TotalBudget = project.TotalBudget,
            SpentBudget = project.SpentBudget,
            PlannedHours = project.PlannedHours,
            LoggedHours = project.LoggedHours,
            TotalItemsCount = items.Count,
            BacklogItemsCount = items.Count(w => w.Status == WorkItemStatus.Backlog),
            InProgressItemsCount = items.Count(w => w.Status == WorkItemStatus.Todo || w.Status == WorkItemStatus.InProgress || w.Status == WorkItemStatus.CodeReview || w.Status == WorkItemStatus.QAVerify),
            CompletedItemsCount = items.Count(w => w.Status == WorkItemStatus.Done || w.Status == WorkItemStatus.Released),
            ActiveSprintName = activeSprint != null ? $"{activeSprint.SprintCode} - {activeSprint.SprintName}" : "(Chưa có Sprint Active)",
            TeamAvgLoadPercent = avgLoad,
            LiveProdVersion = prodEnv?.CurrentRelease?.VersionTag ?? "(Chưa triển khai)",
            TotalDeployments = deploys.Count(d => d.ActionType == DeploymentAction.Deploy),
            TotalRollbacks = deploys.Count(d => d.ActionType == DeploymentAction.Rollback)
        };
    }
}
