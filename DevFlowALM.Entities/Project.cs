using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities;

/// <summary>
/// Thực thể Dự án Phần mềm (bảng Projects trong MySQL).
/// Đóng vai trò gốc quản trị ngân sách (TotalBudget/SpentBudget), quỹ giờ và chứa toàn bộ
/// Backlog (WorkItems), chu kỳ Sprints, môi trường Server và các gói phát hành Release.
/// </summary>
[Table("Projects")] // Ánh xạ trực tiếp tới tên bảng "Projects" trong CSDL MySQL
public class Project
{
    [Key] // Khóa chính tự tăng (AUTO_INCREMENT trong MySQL)
    public int ProjectId { get; set; }

    [Required] // Bắt buộc nhập (NOT NULL) — cấu hình Unique Index trong DevFlowDbContext (BR-01)
    [StringLength(20)] // Giới hạn độ dài cột varchar(20)
    public string ProjectCode { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string ProjectName { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string ClientName { get; set; } = string.Empty;

    // Kiểu decimal(18,2) lưu chính xác số tiền tệ VNĐ tránh sai số dấu phẩy động của float/double
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalBudget { get; set; }

    // Tổng chi phí nhân sự thực tế đã tiêu hao — tự động cộng dồn trong Transaction WorkLog (BR-08)
    [Column(TypeName = "decimal(18,2)")]
    public decimal SpentBudget { get; set; }

    // Quỹ giờ dự kiến tổng của dự án
    [Column(TypeName = "decimal(10,2)")]
    public decimal PlannedHours { get; set; }

    // Tổng số giờ thực tế toàn đội đã ghi nhận qua WorkLog
    [Column(TypeName = "decimal(10,2)")]
    public decimal LoggedHours { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime TargetEndDate { get; set; }

    public ProjectStatus Status { get; set; } = ProjectStatus.Active;

    // =========================================================================
    // NAVIGATION PROPERTIES (Quan hệ 1 - Nhiều):
    // Giúp EF Core tự động hiểu khóa ngoại và cho phép dùng .Include() trong LINQ
    // =========================================================================
    public virtual ICollection<WorkItem> WorkItems { get; set; } = new List<WorkItem>();
    public virtual ICollection<Sprint> Sprints { get; set; } = new List<Sprint>();
    public virtual ICollection<ServerEnvironment> ServerEnvironments { get; set; } = new List<ServerEnvironment>();
    public virtual ICollection<ReleasePackage> ReleasePackages { get; set; } = new List<ReleasePackage>();
}
