using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities;

/// <summary>
/// Thực thể Gói Phát hành Phần mềm (bảng ReleasePackages — Phân hệ Thành viên 3).
/// Gom nhiều WorkItem đã đạt trạng thái Done thành một phiên bản định danh (VD: v1.0.0, v1.1.0),
/// tự động tổng hợp ReleaseNotes và đi qua quy trình Deploy Staging -> Production (BR-11).
/// </summary>
[Table("ReleasePackages")]
public class ReleasePackage
{
    [Key]
    public int ReleaseId { get; set; }

    public int ProjectId { get; set; }

    [Required]
    [StringLength(40)] // Số hiệu phiên bản theo Semantic Versioning (VD: v1.0.0) — Unique theo ProjectId
    public string VersionTag { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string ReleaseTitle { get; set; } = string.Empty;

    [StringLength(1000)] // Ghi chú phát hành được tầng BUS tự động sinh ra từ danh sách WorkItems đóng gói
    public string ReleaseNotes { get; set; } = string.Empty;

    [Required]
    [StringLength(50)] // Mã build CI/CD (VD: build-20261214.1)
    public string BuildNumber { get; set; } = string.Empty;

    public ReleaseStatus Status { get; set; } = ReleaseStatus.Draft;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [ForeignKey(nameof(ProjectId))]
    public virtual Project? Project { get; set; }

    // Danh sách các WorkItem được đóng gói trong bản phát hành này
    public virtual ICollection<WorkItem> WorkItems { get; set; } = new List<WorkItem>();

    // Lịch sử triển khai của gói phát hành này trên các môi trường Server
    public virtual ICollection<DeploymentRecord> DeploymentRecords { get; set; } = new List<DeploymentRecord>();
}
