using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DevFlowALM.Entities;

/// <summary>Bảng 5: WorkLogs — Nhật ký chấm công &amp; Chi phí trừ vào Ngân sách Dự án</summary>
[Table("WorkLogs")]
public class WorkLog
{
    [Key]
    public int WorkLogId { get; set; }

    public int WorkItemId { get; set; }
    public int DeveloperId { get; set; }

    public DateTime WorkDate { get; set; } = DateTime.Today;

    [Column(TypeName = "decimal(6,2)")]
    public decimal HoursSpent { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal CostAmount { get; set; }

    [StringLength(250)]
    public string Note { get; set; } = string.Empty;

    [ForeignKey(nameof(WorkItemId))]
    public virtual WorkItem? WorkItem { get; set; }

    [ForeignKey(nameof(DeveloperId))]
    public virtual Developer? Developer { get; set; }
}
