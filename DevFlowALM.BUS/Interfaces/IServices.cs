using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.BUS.Interfaces;

/// <summary>TV1 — Quản lý Dự án &amp; Product Backlog</summary>
public interface IProjectBacklogService
{
    Task InitializeSystemAsync();

    Task<List<ProjectDto>> GetProjectsAsync();
    Task<ProjectDto> CreateProjectAsync(Project project, bool addSampleTask);
    Task UpdateProjectAsync(Project project);
    Task DeleteProjectAsync(int projectId);
    Task DeleteProjectCascadeAsync(int projectId);

    Task<List<WorkItemDto>> GetWorkItemsAsync(int projectId, WorkItemStatus? status = null, string? keyword = null);
    Task<WorkItemDto> CreateWorkItemAsync(WorkItem item);
    Task UpdateWorkItemAsync(WorkItem item);
    Task DeleteBacklogItemAsync(int workItemId);
}

/// <summary>TV2 — Quản lý Nhân sự Developer &amp; Chu kỳ Sprint</summary>
public interface ISprintTeamService
{
    Task<List<DeveloperDto>> GetDevelopersAsync(int? projectId = null, bool activeOnly = false);
    Task<DeveloperDto> CreateDeveloperAsync(Developer dev);
    Task UpdateDeveloperAsync(Developer dev);
    Task ToggleDeveloperActiveAsync(int developerId);

    Task<List<SprintDto>> GetSprintsByProjectAsync(int projectId);
    Task<SprintDto> CreateSprintAsync(Sprint sprint);
    Task ActivateSprintAsync(int sprintId);
    Task<int> CloseSprintAndRolloverAsync(int sprintId);
}

/// <summary>TV3 — Giao việc vào Sprint (Capacity Guard), Kanban &amp; WorkLog Ngân sách</summary>
public interface ITaskBoardService
{
    Task<List<WorkItemDto>> GetBacklogItemsAsync(int projectId);
    Task<List<WorkItemDto>> GetSprintTasksAsync(int sprintId);
    Task AssignTasksToSprintAsync(int sprintId, int developerId, List<int> workItemIds);
    Task ChangeTaskStatusAsync(int workItemId, WorkItemStatus newStatus);

    Task<List<WorkLogDto>> GetWorkLogsAsync(int projectId);
    Task<WorkLogDto> LogWorkAsync(int workItemId, int developerId, DateTime workDate, decimal hours, string note);
}

/// <summary>TV4 — Đóng gói Release, Triển khai Staging -> Production, Rollback &amp; KPI</summary>
public interface IReleaseReportService
{
    Task<List<WorkItemDto>> GetDoneUnpackagedItemsAsync(int projectId);
    Task<List<ReleaseDto>> GetReleasesAsync(int projectId);
    Task<ReleaseDto> CreateReleaseAsync(int projectId, string versionTag, string title, List<int> doneItemIds);
    Task DeployToStagingAsync(int releaseId);
    Task DeployToProductionAsync(int releaseId);
    Task RollbackReleaseAsync(int releaseId);

    Task<ProjectKpiDto> GetProjectKpiAsync(int projectId);
}
