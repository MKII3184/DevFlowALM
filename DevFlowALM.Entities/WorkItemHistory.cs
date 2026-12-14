using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities;

/// <summary>
/// Nhật ký kiểm toán lịch sử chuyển trạng thái của WorkItem (Audit Trail — bảng WorkItemHistories).
/// Mọi thao tác: tạo Backlog, phân bổ vào Sprint, chuyển Kanban, Rollover Sprint, đóng gói Release,
/// hay mở lại Task khi Rollback Production đều ghi lại 1 dòng vết lịch sử bất biến tại đây.
/// </summary>
[Table("WorkItemHistories")]
public class WorkItemHistory
{
    [Key]
    public int HistoryId { get; set; }

    public int WorkItemId { get; set; }

    // Trạng thái trước khi thay đổi
    public WorkItemStatus OldStatus { get; set; }

    // Trạng thái sau khi thay đổi
    public WorkItemStatus NewStatus { get; set; }

    [Required]
    [StringLength(100)] // Người vận hành thực hiện thao tác (lấy từ ComboBox Operator trên Header MainForm)
    public string ChangedBy { get; set; } = string.Empty;

    [StringLength(300)] // Ghi chú giải thích (VD: PR#, lý do QA trả lại, lý do Rollback Production)
    public string Note { get; set; } = string.Empty;

    public DateTime ChangedAt { get; set; } = DateTime.Now;

    [ForeignKey(nameof(WorkItemId))]
    public virtual WorkItem? WorkItem { get; set; }
}
