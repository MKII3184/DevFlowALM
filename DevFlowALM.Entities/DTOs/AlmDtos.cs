using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities.DTOs;

/// <summary>DTO hiển thị Dự án (TV1 &amp; Header)</summary>
public class ProjectDto
{
    public int ProjectId { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public decimal TotalBudget { get; set; }
    public decimal SpentBudget { get; set; }
    public decimal BudgetPercent => TotalBudget > 0 ? Math.Round(SpentBudget * 100m / TotalBudget, 1) : 0m;
    public ProjectStatus Status { get; set; }
    public string StatusText => Status.ToString();
    public string DisplayLabel => $"[{ProjectCode}] {ProjectName}";
}

/// <summary>DTO hiển thị Nhân sự Developer (TV2 &amp; TV3)</summary>
public class DeveloperDto
{
    public int DeveloperId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DevRole RoleTitle { get; set; }
    public string RoleText => RoleTitle.ToString();
    public decimal HourlyRate { get; set; }
    public decimal CapacityHours { get; set; }
    public decimal AssignedHoursInActiveSprint { get; set; }
    public decimal RemainingHours => Math.Max(0m, CapacityHours - AssignedHoursInActiveSprint);
    public bool IsActive { get; set; }
    public string ActiveText => IsActive ? "Đang làm" : "Tạm ngưng";
    public string DisplayLabel => $"{FullName} ({HourlyRate:N0}đ/h - còn {RemainingHours:0.#}h)";
}

/// <summary>DTO hiển thị Chu kỳ Sprint (TV2 &amp; TV3)</summary>
public class SprintDto
{
    public int SprintId { get; set; }
    public int ProjectId { get; set; }
    public string SprintCode { get; set; } = string.Empty;
    public string SprintName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public SprintStatus Status { get; set; }
    public string StatusText => Status.ToString();
    public int TotalItems { get; set; }
    public int DoneItems { get; set; }
    public string DisplayLabel => $"[{Status}] {SprintCode} - {SprintName}";
}

/// <summary>DTO hiển thị Công việc (TV1, TV3, TV4)</summary>
public class WorkItemDto
{
    public int WorkItemId { get; set; }
    public string ItemKey { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public int? SprintId { get; set; }
    public string SprintCode { get; set; } = "(Backlog)";
    public int? AssigneeId { get; set; }
    public string AssigneeName { get; set; } = "-";
    public int? ReleaseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public WorkItemType ItemType { get; set; }
    public string TypeText => ItemType.ToString();
    public PriorityLevel Priority { get; set; }
    public string PriorityText => Priority.ToString();
    public decimal EstimatedHours { get; set; }
    public decimal ActualHours { get; set; }
    public WorkItemStatus Status { get; set; }
    public string StatusText => Status.ToString();
    public string PickLabel => $"[{ItemKey}] {Title} ({EstimatedHours:0.#}h)";
}

/// <summary>DTO hiển thị Nhật ký WorkLog (TV3)</summary>
public class WorkLogDto
{
    public int WorkLogId { get; set; }
    public string ItemKey { get; set; } = string.Empty;
    public string DeveloperName { get; set; } = string.Empty;
    public DateTime WorkDate { get; set; }
    public decimal HoursSpent { get; set; }
    public decimal CostAmount { get; set; }
    public string Note { get; set; } = string.Empty;
}

/// <summary>DTO hiển thị Bản phát hành Release (TV4)</summary>
public class ReleaseDto
{
    public int ReleaseId { get; set; }
    public int ProjectId { get; set; }
    public string VersionTag { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ReleaseNotes { get; set; } = string.Empty;
    public ReleaseStatus Status { get; set; }
    public string StatusText => Status.ToString();
    public int ItemCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DeployedAt { get; set; }
}

/// <summary>DTO Báo cáo KPI tổng quan cực gọn (TV4 &amp; Header)</summary>
public class ProjectKpiDto
{
    public decimal TotalBudget { get; set; }
    public decimal SpentBudget { get; set; }
    public decimal BudgetPercent => TotalBudget > 0 ? Math.Round(SpentBudget * 100m / TotalBudget, 1) : 0m;
    public int TotalTasks { get; set; }
    public int DoneTasks { get; set; }
    public int TotalReleases { get; set; }
    public string LiveProdVersion { get; set; } = "(Chưa có)";
}
