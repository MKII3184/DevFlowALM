using DevFlowALM.Entities;

namespace DevFlowALM.DAL.Interfaces;

// ============================================================================
// TẬP HỢP INTERFACE REPOSITORY PATTERN (TẦNG DAL)
// Mọi truy vấn CSDL đều thiết kế bất đồng bộ (trả về Task / Task<T>) để không
// khóa UI Thread WinForms, và cho phép tiêm phụ thuộc (Dependency Injection).
// Tham số "bool track = false":
//   - false (mặc định khi đọc): dùng .AsNoTracking() giúp query nhanh & tiết kiệm RAM.
//   - true (khi cần sửa/xóa trong Transaction): EF ChangeTracker theo dõi thay đổi để sinh SQL UPDATE/DELETE.
// ============================================================================

/// <summary>Repository truy vấn & thao tác bảng Projects</summary>
public interface IProjectRepository
{
    Task<List<Project>> GetAllWithWorkItemsAsync();
    Task<Project?> GetByIdAsync(int projectId, bool track = false);
    Task<bool> ExistsByCodeAsync(string projectCode, int? excludeProjectId = null);
    Task AddAsync(Project project);
    Task DeleteProjectCascadeDataAsync(int projectId);
}

/// <summary>Repository truy vấn & thao tác bảng Developers</summary>
public interface IDeveloperRepository
{
    Task<List<Developer>> GetAllAsync(bool activeOnly = false);
    Task<Developer?> GetByIdAsync(int developerId, bool track = false);
    Task<bool> ExistsByCodeAsync(string employeeCode, int? excludeDeveloperId = null);
    Task AddAsync(Developer developer);
}

/// <summary>Repository truy vấn & thao tác bảng WorkItems + WorkItemHistories</summary>
public interface IWorkItemRepository
{
    Task<List<WorkItem>> GetFilteredAsync(
        int projectId,
        int? sprintId = null,
        Entities.Enums.WorkItemType? itemType = null,
        Entities.Enums.WorkItemStatus? status = null,
        bool backlogOnly = false,
        string? keyword = null);
    Task<WorkItem?> GetByIdAsync(int workItemId, bool track = false);
    Task<List<WorkItem>> GetByIdsAsync(List<int> workItemIds, bool track = false);
    Task<List<WorkItem>> GetBySprintIdAsync(int sprintId, bool track = false);
    Task<List<WorkItem>> GetByReleaseIdAsync(int releaseId, bool track = false);
    Task<List<WorkItem>> GetDoneUnpackagedAsync(int projectId);
    Task<bool> ExistsByKeyAsync(string itemKey, int? excludeWorkItemId = null);
    Task<bool> HasWorkLogsAsync(int workItemId);
    Task AddAsync(WorkItem item);
    void Remove(WorkItem item);
    Task AddHistoryAsync(WorkItemHistory history);
    Task RemoveHistoriesByWorkItemIdAsync(int workItemId);
    Task<List<WorkItemHistory>> GetHistoriesByWorkItemIdAsync(int workItemId);
}

/// <summary>Repository truy vấn & thao tác bảng Sprints + SprintAllocations</summary>
public interface ISprintRepository
{
    Task<List<Sprint>> GetByProjectAsync(int projectId);
    Task<Sprint?> GetByIdAsync(int sprintId, bool track = false);
    Task<bool> ExistsByCodeAsync(string sprintCode, int? excludeSprintId = null);
    Task<bool> HasActiveSprintAsync(int projectId, int? excludeSprintId = null);
    Task AddAsync(Sprint sprint);
    Task<List<SprintAllocation>> GetAllocationsBySprintAsync(int sprintId, bool track = false);
    Task<SprintAllocation?> GetAllocationAsync(int sprintId, int developerId, bool track = false);
    Task AddAllocationAsync(SprintAllocation allocation);
}

/// <summary>Repository truy vấn & thao tác bảng WorkLogs</summary>
public interface IWorkLogRepository
{
    Task<List<WorkLog>> GetByProjectAsync(int projectId, int? sprintId = null);
    Task AddAsync(WorkLog workLog);
}

/// <summary>Repository truy vấn & thao tác 3 bảng ServerEnvironments, ReleasePackages, DeploymentRecords</summary>
public interface IReleaseRepository
{
    Task<List<ServerEnvironment>> GetEnvironmentsByProjectAsync(int projectId, bool track = false);
    Task<ServerEnvironment?> GetEnvironmentByIdAsync(int environmentId, bool track = false);
    Task AddEnvironmentRangeAsync(IEnumerable<ServerEnvironment> environments);

    Task<List<ReleasePackage>> GetReleasesByProjectAsync(int projectId);
    Task<ReleasePackage?> GetReleaseByIdAsync(int releaseId, bool track = false);
    Task<bool> ExistsVersionTagAsync(int projectId, string versionTag);
    Task AddReleaseAsync(ReleasePackage release);

    Task<List<DeploymentRecord>> GetDeploymentHistoryByProjectAsync(int projectId);
    Task<List<DeploymentRecord>> GetDeploymentHistoryByEnvironmentAsync(int environmentId);
    Task<bool> HasSuccessfulStagingDeployAsync(int releaseId);
    Task AddDeploymentRecordAsync(DeploymentRecord record);
}
