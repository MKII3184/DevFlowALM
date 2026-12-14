using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities;

/// <summary>
/// Thực thể Chu kỳ phát triển Scrum (bảng Sprints trong MySQL — Phân hệ Thành viên 2).
/// Gom nhóm các WorkItem cần hoàn thành trong khoảng StartDate..EndDate và quản lý quỹ giờ
/// của từng Developer thông qua bảng trung gian SprintAllocations.
/// </summary>
[Table("Sprints")]
public class Sprint
{
    [Key]
    public int SprintId { get; set; }

    public int ProjectId { get; set; }

    [Required]
    [StringLength(30)] // Mã Sprint duy nhất toàn hệ thống (VD: CLOUD-SP02) — BR-01
    public string SprintCode { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string SprintName { get; set; } = string.Empty;

    [StringLength(300)] // Mục tiêu cốt lõi cần đạt được của Sprint
    public string SprintGoal { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    // Trạng thái Sprint: Planned -> Active -> Closed (tối đa 1 Sprint Active / 1 Dự án theo BR-06)
    public SprintStatus Status { get; set; } = SprintStatus.Planned;

    [ForeignKey(nameof(ProjectId))]
    public virtual Project? Project { get; set; }

    // Các WorkItem được phân bổ thực hiện trong Sprint này
    public virtual ICollection<WorkItem> WorkItems { get; set; } = new List<WorkItem>();

    // Bảng phân bổ quỹ giờ Capacity của từng Developer trong Sprint này
    public virtual ICollection<SprintAllocation> SprintAllocations { get; set; } = new List<SprintAllocation>();
}
