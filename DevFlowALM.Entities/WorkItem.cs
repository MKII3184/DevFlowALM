using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities;

/// <summary>Bảng 4: WorkItems — Hạng mục công việc kết nối cả 4 thành viên</summary>
[Table("WorkItems")]
public class WorkItem
{
    [Key]
    public int WorkItemId { get; set; }

    [Required, StringLength(30)]
    public string ItemKey { get; set; } = string.Empty;

    public int ProjectId { get; set; }
    public int? SprintId { get; set; }
    public int? AssigneeId { get; set; }
    public int? ReleaseId { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public WorkItemType ItemType { get; set; } = WorkItemType.Feature;
    public PriorityLevel Priority { get; set; } = PriorityLevel.Medium;

    [Column(TypeName = "decimal(8,2)")]
    public decimal EstimatedHours { get; set; }

    [Column(TypeName = "decimal(8,2)")]
    public decimal ActualHours { get; set; }

    public WorkItemStatus Status { get; set; } = WorkItemStatus.Backlog;

    [ForeignKey(nameof(ProjectId))]
    public virtual Project? Project { get; set; }

    [ForeignKey(nameof(SprintId))]
    public virtual Sprint? Sprint { get; set; }

    [ForeignKey(nameof(AssigneeId))]
    public virtual Developer? Assignee { get; set; }

    [ForeignKey(nameof(ReleaseId))]
    public virtual Release? Release { get; set; }

    public virtual ICollection<WorkLog> WorkLogs { get; set; } = new List<WorkLog>();
}
