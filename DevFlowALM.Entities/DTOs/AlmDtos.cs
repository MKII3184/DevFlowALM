using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities.DTOs;

// ============================================================================
// TẬP HỢP CÁC DTO (DATA TRANSFER OBJECTS) TRAO ĐỔI DỮ LIỆU GIỮA TẦNG BUS -> GUI
// Vì sao KHÔNG bind trực tiếp Entity lên DataGridView / ComboBox?
//   1. Entity chứa Navigation Properties phức tạp (dễ gây vòng lặp hoặc hiển thị tên lớp).
//   2. DTO "làm phẳng" (flatten) dữ liệu từ nhiều bảng (VD: AssigneeName, SprintName,
//      ReleaseVersion) thành thuộc tính đơn khớp chính xác với cột DataPropertyName trên WinForms.
//   3. DTO cung cấp sẵn các thuộc tính tính toán (Computed Properties như BudgetUsagePercent,
//      RemainingHours, LoadPercentage, DisplayLabel) giúp tầng GUI cực gọn và sạch nghiệp vụ.
// ============================================================================

/// <summary>
/// DTO tóm tắt Dự án hiển thị trên lưới Quản trị Dự án và ComboBox chọn dự án ở Header MainForm
/// </summary>
public class ProjectSummaryDto
{
    public int ProjectId { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public decimal TotalBudget { get; set; }
    public decimal SpentBudget { get; set; }

    // Thuộc tính tính toán % ngân sách đã tiêu thụ — dùng cho ProgressBar và cột "% Chi"
    public decimal BudgetUsagePercent => TotalBudget > 0 ? Math.Round(SpentBudget * 100m / TotalBudget, 1) : 0m;

    public decimal PlannedHours { get; set; }
    public decimal LoggedHours { get; set; }
    public int TotalItems { get; set; }
    public int DoneItems { get; set; }
    public ProjectStatus Status { get; set; }
    public string StatusText => Status.ToString();
    public DateTime StartDate { get; set; }
    public DateTime TargetEndDate { get; set; }

    // Thuộc tính hiển thị thân thiện dùng cho ComboBox.DisplayMember trên Header MainForm
    public string DisplayLabel => $"[{ProjectCode}] {ProjectName}";
}

/// <summary>
/// DTO hồ sơ Developer hiển thị trên bảng Nhân sự (TV1) và ComboBox chọn người ghi WorkLog (TV3)
/// </summary>
public class DeveloperDto
{
    public int DeveloperId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DevRole RoleTitle { get; set; }
    public string RoleText => RoleTitle.ToString();
    public string SkillStack { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public decimal DefaultSprintCapacityHours { get; set; }
    public int ActiveTasksCount { get; set; }
    public bool IsActive { get; set; }
    public string ActiveText => IsActive ? "Đang hoạt động" : "Tạm ngưng";

    // Hiển thị kèm đơn giá giờ công trong ComboBox WorkLog để người dùng nắm ngay chi phí
    public string DisplayLabel => $"{FullName} ({RoleTitle} - {HourlyRate:N0}đ/h)";
}

/// <summary>
/// DTO hạng mục công việc (WorkItem) làm phẳng thông tin từ 5 bảng:
/// WorkItems + Projects + Sprints + Developers + ReleasePackages
/// </summary>
public class WorkItemDto
{
    public int WorkItemId { get; set; }
    public string ItemKey { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public int? SprintId { get; set; }
    public string SprintName { get; set; } = "(Product Backlog)";
    public int? AssigneeId { get; set; }
    public string AssigneeName { get; set; } = "(Chưa gán)";
    public int? ReleaseId { get; set; }
    public string ReleaseVersion { get; set; } = "-";
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public WorkItemType ItemType { get; set; }
    public string TypeText => ItemType.ToString();
    public PriorityLevel Priority { get; set; }
    public string PriorityText => Priority.ToString();
    public int StoryPoints { get; set; }
    public decimal EstimatedHours { get; set; }
    public decimal ActualHours { get; set; }
    public WorkItemStatus Status { get; set; }
    public string StatusText => Status.ToString();
    public DateTime CreatedAt { get; set; }

    // Chuỗi hiển thị giàu thông tin dùng cho CheckedListBox (phân bổ Sprint & đóng gói Release)
    public string DisplayPickLabel => $"[{ItemKey}] [{ItemType}] {Title} ({EstimatedHours:0.#}h | {StoryPoints}SP)";
}

/// <summary>
/// DTO chu kỳ Sprint dùng cho ComboBox chọn Sprint ở Phân hệ TV2
/// </summary>
public class SprintDto
{
    public int SprintId { get; set; }
    public int ProjectId { get; set; }
    public string SprintCode { get; set; } = string.Empty;
    public string SprintName { get; set; } = string.Empty;
    public string SprintGoal { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public SprintStatus Status { get; set; }
    public string StatusText => Status.ToString();
    public int TotalItems { get; set; }
    public int DoneItems { get; set; }
    public string DisplayLabel => $"[{Status}] {SprintCode} - {SprintName}";
}

/// <summary>
/// DTO theo dõi mức tải Capacity của từng Developer trong Sprint (TV2 & Dashboard)
/// </summary>
public class SprintCapacityDto
{
    public int SprintAllocationId { get; set; }
    public int SprintId { get; set; }
    public string SprintName { get; set; } = string.Empty;
    public int DeveloperId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string DeveloperName { get; set; } = string.Empty;
    public string RoleText { get; set; } = string.Empty;
    public decimal MaxCapacityHours { get; set; }
    public decimal AllocatedHours { get; set; }

    // Quỹ giờ còn trống = Tối đa - Đã giao (dùng kiểm tra nhanh trước khi gán Backlog)
    public decimal RemainingHours => MaxCapacityHours - AllocatedHours;

    public decimal LoggedHours { get; set; }

    // Phần trăm tải Capacity — dùng cho ProgressBar và sự kiện CellFormatting tô màu Xanh/Vàng/Đỏ
    public decimal LoadPercentage => MaxCapacityHours > 0 ? Math.Round(AllocatedHours * 100m / MaxCapacityHours, 1) : 0m;

    public bool IsOverloaded => AllocatedHours > MaxCapacityHours;
}

/// <summary>
/// DTO hiển thị từng dòng lịch sử Audit Trail của một WorkItem
/// </summary>
public class WorkItemHistoryDto
{
    public int HistoryId { get; set; }
    public int WorkItemId { get; set; }
    public string ItemKey { get; set; } = string.Empty;
    public string TransitionText { get; set; } = string.Empty;
    public string ChangedBy { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
}

/// <summary>
/// DTO hiển thị lịch sử ghi nhận giờ công & chi phí nhân sự (TV3)
/// </summary>
public class WorkLogDto
{
    public int WorkLogId { get; set; }
    public int WorkItemId { get; set; }
    public string ItemKey { get; set; } = string.Empty;
    public string ItemTitle { get; set; } = string.Empty;
    public int DeveloperId { get; set; }
    public string DeveloperName { get; set; } = string.Empty;
    public DateTime WorkDate { get; set; }
    public decimal HoursSpent { get; set; }
    public decimal HourlyRateSnapshot { get; set; }
    public decimal CostAmount { get; set; }
    public string WorkNote { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
}

/// <summary>
/// DTO trạng thái Môi trường Server — gán vào thuộc tính Button.Tag của từng thẻ Server động (TV3)
/// </summary>
public class EnvironmentStatusDto
{
    public int EnvironmentId { get; set; }
    public int ProjectId { get; set; }
    public string EnvCode { get; set; } = string.Empty;
    public string EnvName { get; set; } = string.Empty;
    public EnvironmentTier Tier { get; set; }
    public string TierText => Tier.ToString();
    public string ServerUrl { get; set; } = string.Empty;
    public int? CurrentReleaseId { get; set; }
    public string CurrentVersionTag { get; set; } = "(Chưa triển khai)";
    public ServerHealthStatus HealthStatus { get; set; }
    public string HealthText => HealthStatus.ToString();
    public DateTime? LastDeployedAt { get; set; }

    // Quyết định trạng thái Enabled của nút "Rollback khẩn cấp" trên thẻ Server
    public bool CanRollback { get; set; }
    public string PreviousVersionTag { get; set; } = "-";
}

/// <summary>
/// DTO gói phát hành phiên bản ReleasePackage (kèm cờ PassedStaging kiểm tra Quality Gate BR-11)
/// </summary>
public class ReleasePackageDto
{
    public int ReleaseId { get; set; }
    public int ProjectId { get; set; }
    public string VersionTag { get; set; } = string.Empty;
    public string ReleaseTitle { get; set; } = string.Empty;
    public string BuildNumber { get; set; } = string.Empty;
    public ReleaseStatus Status { get; set; }
    public string StatusText => Status.ToString();
    public int IncludedItemsCount { get; set; }
    public int TotalStoryPoints { get; set; }
    public bool ContainsHotfix { get; set; }
    public bool PassedStaging { get; set; }
    public string ReleaseNotes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO dòng nhật ký Deploy / Rollback hiển thị trên lưới DeploymentRecords
/// </summary>
public class DeploymentRecordDto
{
    public int DeploymentId { get; set; }
    public string EnvironmentName { get; set; } = string.Empty;
    public string VersionTag { get; set; } = string.Empty;
    public string PreviousVersionTag { get; set; } = "-";
    public string ActionTypeText { get; set; } = string.Empty;
    public string ResultStatusText { get; set; } = string.Empty;
    public string DeployedBy { get; set; } = string.Empty;
    public string DeploymentLog { get; set; } = string.Empty;
    public DateTime DeployedAt { get; set; }
}

/// <summary>
/// DTO tổng hợp toàn bộ chỉ số KPI của Dự án (tính bằng LINQ qua 6 bảng) cho Dashboard & Header
/// </summary>
public class ProjectDashboardKpiDto
{
    public int ProjectId { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public decimal TotalBudget { get; set; }
    public decimal SpentBudget { get; set; }
    public decimal RemainingBudget => TotalBudget - SpentBudget;
    public decimal BudgetUsagePercent => TotalBudget > 0 ? Math.Round(SpentBudget * 100m / TotalBudget, 1) : 0m;
    public decimal PlannedHours { get; set; }
    public decimal LoggedHours { get; set; }
    public int TotalItemsCount { get; set; }
    public int BacklogItemsCount { get; set; }
    public int InProgressItemsCount { get; set; }
    public int CompletedItemsCount { get; set; }
    public decimal CompletionRatePercent => TotalItemsCount > 0 ? Math.Round(CompletedItemsCount * 100m / TotalItemsCount, 1) : 0m;
    public string ActiveSprintName { get; set; } = "(Không có Sprint Active)";
    public decimal TeamAvgLoadPercent { get; set; }
    public string LiveProdVersion { get; set; } = "(Chưa Live)";
    public int TotalDeployments { get; set; }
    public int TotalRollbacks { get; set; }
}
