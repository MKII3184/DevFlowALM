using DevFlowALM.Entities;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.DAL.Interfaces;

public interface IProjectRepository
{
    Task<List<Project>> GetAllAsync();
    Task<Project?> GetByIdAsync(int id, bool track = false);
    Task<bool> ExistsCodeAsync(string code, int? excludeId = null);
    Task AddAsync(Project project);
    void Remove(Project project);
    Task<bool> HasDependenciesAsync(int projectId);
    Task DeleteProjectCascadeAsync(int projectId);
}

public interface IDeveloperRepository
{
    Task<List<Developer>> GetAllAsync(bool activeOnly = false);
    Task<Developer?> GetByIdAsync(int id, bool track = false);
    Task<bool> ExistsCodeAsync(string code, int? excludeId = null);
    Task AddAsync(Developer developer);
}

public interface ISprintRepository
{
    Task<List<Sprint>> GetByProjectAsync(int projectId);
    Task<Sprint?> GetByIdAsync(int id, bool track = false);
    Task<Sprint?> GetActiveByProjectAsync(int projectId);
    Task<bool> ExistsCodeAsync(string code);
    Task<bool> HasOtherActiveAsync(int projectId, int excludeSprintId);
    Task AddAsync(Sprint sprint);
}

public interface IWorkItemRepository
{
    Task<List<WorkItem>> GetFilteredAsync(int projectId, int? sprintId = null, WorkItemStatus? status = null, string? keyword = null);
    Task<List<WorkItem>> GetBacklogAsync(int projectId);
    Task<List<WorkItem>> GetDoneUnpackagedAsync(int projectId);
    Task<List<WorkItem>> GetByIdsAsync(List<int> ids, bool track = false);
    Task<List<WorkItem>> GetBySprintAsync(int sprintId, bool track = false);
    Task<List<WorkItem>> GetByReleaseAsync(int releaseId, bool track = false);
    Task<WorkItem?> GetByIdAsync(int id, bool track = false);
    Task<bool> ExistsKeyAsync(string key);
    Task<bool> HasWorkLogsAsync(int workItemId);
    Task<decimal> GetAssignedHoursAsync(int sprintId, int developerId);
    Task AddAsync(WorkItem item);
    void Remove(WorkItem item);
}

public interface IWorkLogRepository
{
    Task<List<WorkLog>> GetByProjectAsync(int projectId);
    Task AddAsync(WorkLog log);
}

public interface IReleaseRepository
{
    Task<List<Release>> GetByProjectAsync(int projectId);
    Task<Release?> GetByIdAsync(int id, bool track = false);
    Task<bool> ExistsVersionAsync(int projectId, string versionTag);
    Task<Release?> GetCurrentProductionAsync(int projectId, bool track = false);
    Task AddAsync(Release release);
}
