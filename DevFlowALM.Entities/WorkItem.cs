using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities;

/// <summary>
/// Thực thể trung tâm Hạng mục Công việc (bảng WorkItems trong MySQL).
/// Kết nối trực tiếp cả 3 phân hệ của nhóm:
/// - TV1 tạo & lọc trong Product Backlog (SprintId == null)
/// - TV2 gán vào Sprint & theo dõi tiến độ Kanban (SprintId != null, AssigneeId != null)
/// - TV3 ghi nhận WorkLog (cộng ActualHours, trừ Ngân sách) &amp; TV4 đóng gói ReleasePackage (ReleaseId != null)
/// </summary>
[Table("WorkItems")]
public class WorkItem
{
    [Key]
    public int WorkItemId { get; set; }

    [Required]
    [StringLength(30)] // Mã duy nhất theo dự án (VD: CLD-101) — Unique Index BR-01
    public string ItemKey { get; set; } = string.Empty;

    // Khóa ngoại bắt buộc: Mọi WorkItem đều thuộc đúng 1 Dự án
    public int ProjectId { get; set; }

    // Khóa ngoại Nullable: NULL = đang nằm ở Product Backlog; có giá trị = đã đưa vào Sprint
    public int? SprintId { get; set; }

    // Khóa ngoại Nullable: NULL = chưa giao ai; có giá trị = giao cho Developer phụ trách
    public int? AssigneeId { get; set; }

    // Khóa ngoại Nullable: NULL = chưa đóng gói; có giá trị = thuộc gói phát hành ReleasePackage
    public int? ReleaseId { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    public WorkItemType ItemType { get; set; } = WorkItemType.Feature;

    public PriorityLevel Priority { get; set; } = PriorityLevel.Medium;

    // Độ phức tạp ước lượng theo dãy Fibonacci Agile (1..21)
    public int StoryPoints { get; set; } = 3;

    // Số giờ ước lượng ban đầu — dùng cộng dồn vào SprintAllocation.AllocatedHours để kiểm tra Capacity Guard (BR-05)
    [Column(TypeName = "decimal(8,2)")]
    public decimal EstimatedHours { get; set; }

    // Tổng số giờ thực tế đã làm — tự động cộng dồn từ bảng WorkLogs trong Transaction #4
    [Column(TypeName = "decimal(8,2)")]
    public decimal ActualHours { get; set; }

    public WorkItemStatus Status { get; set; } = WorkItemStatus.Backlog;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // =========================================================================
    // NAVIGATION PROPERTIES (Quan hệ Nhiều - 1 và 1 - Nhiều)
    // =========================================================================
    [ForeignKey(nameof(ProjectId))]
    public virtual Project? Project { get; set; }

    [ForeignKey(nameof(SprintId))]
    public virtual Sprint? Sprint { get; set; }

    [ForeignKey(nameof(AssigneeId))]
    public virtual Developer? Assignee { get; set; }

    [ForeignKey(nameof(ReleaseId))]
    public virtual ReleasePackage? Release { get; set; }

    // Danh sách nhật ký kiểm toán mỗi lần đổi trạng thái (Audit Trail)
    public virtual ICollection<WorkItemHistory> Histories { get; set; } = new List<WorkItemHistory>();

    // Danh sách nhật ký giờ công đã log trên hạng mục này
    public virtual ICollection<WorkLog> WorkLogs { get; set; } = new List<WorkLog>();
}
