using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities;

/// <summary>Bảng 2: Developers — Nhân sự, Đơn giá giờ &amp; Quỹ giờ tối đa mỗi Sprint</summary>
[Table("Developers")]
public class Developer
{
    [Key]
    public int DeveloperId { get; set; }

    [Required, StringLength(20)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    public DevRole RoleTitle { get; set; } = DevRole.BackendDev;

    [Column(TypeName = "decimal(18,2)")]
    public decimal HourlyRate { get; set; }

    [Column(TypeName = "decimal(8,2)")]
    public decimal CapacityHours { get; set; } = 80m;

    public bool IsActive { get; set; } = true;

    public virtual ICollection<WorkItem> AssignedWorkItems { get; set; } = new List<WorkItem>();
    public virtual ICollection<WorkLog> WorkLogs { get; set; } = new List<WorkLog>();
}
