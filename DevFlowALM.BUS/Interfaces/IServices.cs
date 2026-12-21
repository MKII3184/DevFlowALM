using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.BUS.Interfaces;

// ============================================================================
// TẬP HỢP INTERFACE TẦNG NGHIỆP VỤ (BUS / BLL) — CHIA ĐỀU CHO 4 THÀNH VIÊN
// Tầng GUI chỉ phụ thuộc vào 3 Interface này (thông qua Dependency Injection),
// hoàn toàn tách biệt khỏi cách cài đặt chi tiết và tầng DAL/MySQL.
// ============================================================================

/// <summary>
/// Phân hệ Thành viên 1: Quản trị Dự án (Bootstrap Transaction #1), Nhân sự Developer & Product Backlog (LINQ Async)
/// </summary>
public interface IProjectBacklogService
{
    /// <summary>Khởi tạo CSDL qua EF Core Migration & nạp dữ liệu mẫu bất biến</summary>
    Task InitializeSystemAsync();

    Task<List<ProjectSummaryDto>> GetProjectsAsync();
    Task<ProjectSummaryDto?> GetProjectByIdAsync(int projectId);

    /// <summary>Transaction #1 (4 bảng): Tạo Project + 3 Server Environments + Starter Backlog + Histories</summary>
    Task<ProjectSummaryDto> CreateProjectBootstrapAsync(Project project, bool seedStarterBacklog, string actor);
    Task UpdateProjectAsync(Project project);
    Task DeleteProjectCascadeAsync(int projectId);

    Task<List<DeveloperDto>> GetDevelopersAsync(bool activeOnly = false);
    Task<DeveloperDto> CreateDeveloperAsync(Developer developer);
    Task UpdateDeveloperAsync(Developer developer);
    Task ToggleDeveloperActiveAsync(int developerId);

    Task<List<WorkItemDto>> GetWorkItemsAsync(
        int projectId,
        int? sprintId = null,
        WorkItemType? itemType = null,
        WorkItemStatus? status = null,
        bool backlogOnly = false,
        string? keyword = null);
    Task<WorkItemDto> CreateWorkItemAsync(WorkItem item, string actor);
    Task UpdateWorkItemAsync(WorkItem item);
    Task DeleteBacklogItemAsync(int workItemId);
}

/// <summary>
/// Phân hệ Thành viên 2: Lập kế hoạch Sprint, Chốt chặn Capacity Guard (Transaction #2),
/// Điều phối Kanban (State Machine) & Đóng Sprint Rollover (Transaction #3)
/// </summary>
public interface ISprintExecutionService
{
    Task<List<SprintDto>> GetSprintsByProjectAsync(int projectId);
    Task<SprintDto> CreateSprintWithAllocationsAsync(
        Sprint sprint,
        List<(int DeveloperId, decimal MaxCapacityHours)>? customCapacities = null);
    Task ActivateSprintAsync(int sprintId);

    Task<List<SprintCapacityDto>> GetSprintCapacitiesAsync(int sprintId);
    Task UpsertSprintCapacityAsync(int sprintId, int developerId, decimal maxCapacityHours);

    /// <summary>Transaction #2 (3 bảng): Gán lô Backlog vào Sprint kèm kiểm soát 100% Capacity Guard (BR-05)</summary>
    Task AssignBacklogItemsToSprintAsync(int sprintId, int developerId, List<int> workItemIds, string actor);

    /// <summary>Chuyển trạng thái WorkItem theo State Machine BR-07 & lưu Audit Trail</summary>
    Task TransitionWorkItemStatusAsync(int workItemId, WorkItemStatus newStatus, string actor, string note);
    Task<List<WorkItemHistoryDto>> GetWorkItemHistoriesAsync(int workItemId);

    /// <summary>Transaction #3 (4 bảng): Đóng Sprint Active và tự động Rollover các Task chưa Done</summary>
    Task<int> CloseSprintWithRolloverAsync(int sprintId, int? targetNextSprintId, string actor);
}

/// <summary>
/// Phân hệ Thành viên 3 (Worklog Costing & Dashboard KPI) & Thành viên 4 (Release, Deploy Quality Gate & Rollback):
/// Tính chi phí Worklog (Transaction #4), Đóng gói Release (Transaction #5a),
/// Triển khai Server Quality Gate & Rollback Khẩn cấp (Transactions #5b/5c) + Dashboard KPI
/// </summary>
public interface IReleaseCostingService
{
    Task<List<WorkLogDto>> GetWorkLogsByProjectAsync(int projectId, int? sprintId = null);

    /// <summary>Transaction #4 (5 bảng): Lưu WorkLog, cộng giờ Task/Sprint, tự chuyển InProgress & trừ Ngân sách Dự án</summary>
    Task<WorkLogDto> LogWorkAndBurnBudgetAsync(
        int workItemId,
        int developerId,
        DateTime workDate,
        decimal hoursSpent,
        string workNote,
        string actor);

    Task<List<WorkItemDto>> GetDoneUnpackagedItemsAsync(int projectId);
    Task<List<ReleasePackageDto>> GetReleasesByProjectAsync(int projectId);

    /// <summary>Transaction #5a (3 bảng): Đóng gói các Task Done thành ReleasePackage & tự sinh Release Notes</summary>
    Task<ReleasePackageDto> CreateReleasePackageAsync(
        int projectId,
        string versionTag,
        string releaseTitle,
        string buildNumber,
        List<int> doneWorkItemIds,
        string actor);

    Task<List<EnvironmentStatusDto>> GetEnvironmentsByProjectAsync(int projectId);
    Task<List<DeploymentRecordDto>> GetDeploymentHistoryAsync(int projectId);

    /// <summary>Transaction #5b (3 bảng): Deploy Release lên Server kèm Cổng chất lượng Staging -> Prod (BR-11)</summary>
    Task DeployReleaseAsync(int releaseId, int environmentId, string deployedBy, bool emergencyHotfixBypass = false);

    /// <summary>Transaction #5c (5 bảng): Rollback khẩn cấp Server về bản trước & mở lại Task lỗi về QAVerify (BR-12)</summary>
    Task RollbackEnvironmentAsync(int environmentId, string operatorName, string reason);

    /// <summary>Tổng hợp chỉ số KPI dự án (Ngân sách, Tiến độ, Tải TB, Phiên bản Prod Live) cho Dashboard</summary>
    Task<ProjectDashboardKpiDto> GetProjectDashboardKpiAsync(int projectId);
}
