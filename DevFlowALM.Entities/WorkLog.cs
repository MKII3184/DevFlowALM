using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DevFlowALM.Entities;

/// <summary>
/// Nhật ký ghi nhận giờ công Timesheet & Chi phí nhân sự (bảng WorkLogs — Phân hệ Thành viên 3).
/// Mỗi dòng WorkLog được ghi nhận trong Transaction #4 sẽ đồng thời cộng giờ vào WorkItem,
/// SprintAllocation và khấu trừ CostAmount vào Project.SpentBudget (kiểm tra trần ngân sách BR-08).
/// </summary>
[Table("WorkLogs")]
public class WorkLog
{
    [Key]
    public int WorkLogId { get; set; }

    public int WorkItemId { get; set; }

    public int DeveloperId { get; set; }

    // Ngày làm việc thực tế (không được vượt quá DateTime.Today)
    public DateTime WorkDate { get; set; } = DateTime.Today;

    // Số giờ làm việc trong lượt ghi nhận (ràng buộc BUS: 0 < HoursSpent <= 16 giờ)
    [Column(TypeName = "decimal(6,2)")]
    public decimal HoursSpent { get; set; }

    // Chi phí nhân sự chốt tại thời điểm log = HoursSpent * Developer.HourlyRate (lưu cứng để tránh sai lệch nếu sau này Dev tăng lương)
    [Column(TypeName = "decimal(18,2)")]
    public decimal CostAmount { get; set; }

    [StringLength(300)]
    public string WorkNote { get; set; } = string.Empty;

    // Cờ xác nhận đã duyệt tính vào ngân sách dự án
    public bool IsApproved { get; set; } = true;

    [ForeignKey(nameof(WorkItemId))]
    public virtual WorkItem? WorkItem { get; set; }

    [ForeignKey(nameof(DeveloperId))]
    public virtual Developer? Developer { get; set; }
}
