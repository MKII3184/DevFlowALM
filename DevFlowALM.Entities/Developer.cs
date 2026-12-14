using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities;

/// <summary>
/// Thực thể Nhân sự Kỹ thuật / Developer (bảng Developers trong MySQL).
/// Lưu thông tin đơn giá giờ công (HourlyRate — dùng tính chi phí WorkLog) và quỹ giờ
/// mặc định mỗi Sprint (DefaultSprintCapacityHours — dùng làm chuẩn kiểm soát quá tải BR-05).
/// </summary>
[Table("Developers")]
public class Developer
{
    [Key]
    public int DeveloperId { get; set; }

    [Required]
    [StringLength(20)] // Mã nhân viên duy nhất toàn hệ thống (VD: DEV-001) — Unique Index BR-01
    public string EmployeeCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    public DevRole RoleTitle { get; set; } = DevRole.BackendDev;

    [Required]
    [StringLength(200)] // Danh sách công nghệ chuyên môn (VD: C#, .NET 10, MySQL, Docker)
    public string SkillStack { get; set; } = string.Empty;

    // Đơn giá chi phí nhân sự / 1 giờ làm việc (VNĐ). Khi log work: CostAmount = HoursSpent * HourlyRate
    [Column(TypeName = "decimal(18,2)")]
    public decimal HourlyRate { get; set; }

    // Định mức quỹ giờ tối đa mặc định trong 1 chu kỳ Sprint (thường 60-80h cho Sprint 2 tuần)
    [Column(TypeName = "decimal(8,2)")]
    public decimal DefaultSprintCapacityHours { get; set; } = 80m;

    // Cờ trạng thái hoạt động (nhân sự tạm ngưng sẽ bị chặn không cho nhận thêm Task mới ở TV2)
    public bool IsActive { get; set; } = true;

    // Navigation Properties (1 Developer tham gia nhiều Task, nhiều SprintAllocation và nhiều WorkLog)
    public virtual ICollection<WorkItem> AssignedWorkItems { get; set; } = new List<WorkItem>();
    public virtual ICollection<SprintAllocation> SprintAllocations { get; set; } = new List<SprintAllocation>();
    public virtual ICollection<WorkLog> WorkLogs { get; set; } = new List<WorkLog>();
}
