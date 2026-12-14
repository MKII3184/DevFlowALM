using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DevFlowALM.Entities;

/// <summary>
/// Bảng trung gian Quản lý Quỹ giờ Capacity của từng Developer trong từng Sprint (bảng SprintAllocations).
/// Có Unique Index kép (SprintId, DeveloperId) để đảm bảo 1 Dev chỉ có 1 dòng quỹ giờ trong mỗi Sprint.
/// Đây là bảng cốt lõi để thực thi chốt chặn chống quá tải Capacity Guard (BR-05).
/// </summary>
[Table("SprintAllocations")]
public class SprintAllocation
{
    [Key]
    public int SprintAllocationId { get; set; }

    public int SprintId { get; set; }

    public int DeveloperId { get; set; }

    // Quỹ giờ tối đa Developer có thể gánh trong Sprint này (mặc định lấy từ Developer.DefaultSprintCapacityHours, có thể giảm nếu Dev xin nghỉ phép)
    [Column(TypeName = "decimal(8,2)")]
    public decimal MaxCapacityHours { get; set; }

    // Tổng EstimatedHours của toàn bộ WorkItem đã gán cho Dev trong Sprint — kiểm tra bắt buộc AllocatedHours <= MaxCapacityHours (BR-05)
    [Column(TypeName = "decimal(8,2)")]
    public decimal AllocatedHours { get; set; }

    // Tổng số giờ thực tế Dev đã ghi nhận WorkLog trong Sprint này (cập nhật đồng bộ ở Transaction #4)
    [Column(TypeName = "decimal(8,2)")]
    public decimal LoggedHours { get; set; }

    [ForeignKey(nameof(SprintId))]
    public virtual Sprint? Sprint { get; set; }

    [ForeignKey(nameof(DeveloperId))]
    public virtual Developer? Developer { get; set; }
}
