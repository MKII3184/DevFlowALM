using DevFlowALM.BUS.Interfaces;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.BUS.Services;

/// <summary>TV1 — Quản lý Dự án (Transaction 2 bảng) &amp; Product Backlog (CRUD + Lọc LINQ)</summary>
public class ProjectBacklogService : IProjectBacklogService
{
    private readonly IUnitOfWorkFactory _uowFactory;
    public ProjectBacklogService(IUnitOfWorkFactory uowFactory) => _uowFactory = uowFactory;

    public async Task InitializeSystemAsync()
    {
        await using var uow = _uowFactory.Create();
        await uow.InitializeDatabaseAsync();
    }

    public async Task<List<ProjectDto>> GetProjectsAsync()
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.Projects.GetAllAsync();
        return list.Select(MapProject).ToList();
    }

    /// <summary>TRANSACTION #1 (TV1 — 2 bảng): Tạo Dự án + 1 công việc mẫu khởi đầu</summary>
    public async Task<ProjectDto> CreateProjectAsync(Project project, bool addSampleTask)
    {
        ValidateProject(project);
        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            if (await uow.Projects.ExistsCodeAsync(project.ProjectCode))
                throw new InvalidOperationException($"Mã dự án '{project.ProjectCode}' đã tồn tại!");

            await uow.Projects.AddAsync(project);
            await uow.SaveChangesAsync();

            if (addSampleTask)
            {
                string prefix = project.ProjectCode.Replace("PRJ-", "").Trim();
                if (string.IsNullOrWhiteSpace(prefix)) prefix = "TASK";
                string key = $"{prefix}-01";
                if (await uow.WorkItems.ExistsKeyAsync(key)) key = $"{prefix}{project.ProjectId}-01";

                await uow.WorkItems.AddAsync(new WorkItem
                {
                    ProjectId = project.ProjectId,
                    ItemKey = key,
                    Title = "Thiết lập dự án & phân tích yêu cầu",
                    ItemType = WorkItemType.Feature,
                    Priority = PriorityLevel.High,
                    EstimatedHours = 8m,
                    Status = WorkItemStatus.Backlog
                });
                await uow.SaveChangesAsync();
            }

            await uow.CommitTransactionAsync();
            return MapProject(project);
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task UpdateProjectAsync(Project project)
    {
        ValidateProject(project);
        await using var uow = _uowFactory.Create();
        var existing = await uow.Projects.GetByIdAsync(project.ProjectId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy dự án!");

        if (project.TotalBudget < existing.SpentBudget)
            throw new InvalidOperationException($"Ngân sách mới không được thấp hơn số tiền đã chi ({existing.SpentBudget:N0}đ)!");

        existing.ProjectName = project.ProjectName;
        existing.ClientName = project.ClientName;
        existing.TotalBudget = project.TotalBudget;
        existing.Status = project.Status;
        await uow.SaveChangesAsync();
    }

    public async Task DeleteProjectAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var existing = await uow.Projects.GetByIdAsync(projectId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy dự án!");

        if (await uow.Projects.HasDependenciesAsync(projectId))
            throw new InvalidOperationException("Không thể xóa dự án đã có công việc, Sprint hoặc bản phát hành!");

        uow.Projects.Remove(existing);
        await uow.SaveChangesAsync();
    }

    public async Task DeleteProjectCascadeAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            await uow.Projects.DeleteProjectCascadeAsync(projectId);
            await uow.SaveChangesAsync();
            await uow.CommitTransactionAsync();
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<List<WorkItemDto>> GetWorkItemsAsync(int projectId, WorkItemStatus? status = null, string? keyword = null)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.WorkItems.GetFilteredAsync(projectId, status: status, keyword: keyword);
        return list.Select(MapWorkItem).ToList();
    }

    public async Task<WorkItemDto> CreateWorkItemAsync(WorkItem item)
    {
        ValidateWorkItem(item);
        await using var uow = _uowFactory.Create();
        if (await uow.WorkItems.ExistsKeyAsync(item.ItemKey))
            throw new InvalidOperationException($"Mã công việc '{item.ItemKey}' đã tồn tại!");

        item.Status = WorkItemStatus.Backlog;
        item.SprintId = null;
        item.AssigneeId = null;
        item.ReleaseId = null;
        item.ActualHours = 0m;

        await uow.WorkItems.AddAsync(item);
        await uow.SaveChangesAsync();
        return MapWorkItem(item);
    }

    public async Task UpdateWorkItemAsync(WorkItem item)
    {
        ValidateWorkItem(item);
        await using var uow = _uowFactory.Create();
        var existing = await uow.WorkItems.GetByIdAsync(item.WorkItemId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy công việc!");

        if (existing.Status == WorkItemStatus.Released)
            throw new InvalidOperationException("Công việc đã phát hành (Released), không thể sửa!");

        existing.Title = item.Title;
        existing.ItemType = item.ItemType;
        existing.Priority = item.Priority;
        existing.EstimatedHours = item.EstimatedHours;
        await uow.SaveChangesAsync();
    }

    public async Task DeleteBacklogItemAsync(int workItemId)
    {
        await using var uow = _uowFactory.Create();
        var existing = await uow.WorkItems.GetByIdAsync(workItemId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy công việc!");

        if (existing.Status != WorkItemStatus.Backlog || existing.SprintId.HasValue)
            throw new InvalidOperationException("Chỉ được xóa công việc còn nằm ở Backlog!");

        if (await uow.WorkItems.HasWorkLogsAsync(workItemId))
            throw new InvalidOperationException("Không thể xóa công việc đã có nhật ký chấm công!");

        uow.WorkItems.Remove(existing);
        await uow.SaveChangesAsync();
    }

    private static void ValidateProject(Project p)
    {
        p.ProjectCode = (p.ProjectCode ?? string.Empty).Trim().ToUpperInvariant();
        p.ProjectName = (p.ProjectName ?? string.Empty).Trim();
        p.ClientName = (p.ClientName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(p.ProjectCode)) throw new ArgumentException("Mã dự án không được để trống!");
        if (string.IsNullOrWhiteSpace(p.ProjectName)) throw new ArgumentException("Tên dự án không được để trống!");
        if (p.TotalBudget <= 0) throw new ArgumentException("Ngân sách phải lớn hơn 0!");
    }

    private static void ValidateWorkItem(WorkItem w)
    {
        w.ItemKey = (w.ItemKey ?? string.Empty).Trim().ToUpperInvariant();
        w.Title = (w.Title ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(w.ItemKey)) throw new ArgumentException("Mã công việc không được để trống!");
        if (string.IsNullOrWhiteSpace(w.Title)) throw new ArgumentException("Tiêu đề công việc không được để trống!");
        if (w.EstimatedHours <= 0 || w.EstimatedHours > 200) throw new ArgumentException("Giờ ước lượng phải từ 0.5 đến 200!");
    }

    internal static ProjectDto MapProject(Project p) => new()
    {
        ProjectId = p.ProjectId,
        ProjectCode = p.ProjectCode,
        ProjectName = p.ProjectName,
        ClientName = p.ClientName,
        TotalBudget = p.TotalBudget,
        SpentBudget = p.SpentBudget,
        Status = p.Status
    };

    internal static WorkItemDto MapWorkItem(WorkItem w) => new()
    {
        WorkItemId = w.WorkItemId,
        ItemKey = w.ItemKey,
        ProjectId = w.ProjectId,
        SprintId = w.SprintId,
        SprintCode = w.Sprint?.SprintCode ?? "(Backlog)",
        AssigneeId = w.AssigneeId,
        AssigneeName = w.Assignee?.FullName ?? "-",
        ReleaseId = w.ReleaseId,
        Title = w.Title,
        ItemType = w.ItemType,
        Priority = w.Priority,
        EstimatedHours = w.EstimatedHours,
        ActualHours = w.ActualHours,
        Status = w.Status
    };
}
