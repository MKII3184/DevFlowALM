using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities;

/// <summary>
/// Nhật ký Triển khai & Hoàn tác khẩn cấp trên Server (bảng DeploymentRecords).
/// Lưu đồng thời bản mới (ReleaseId) và bản liền trước (PreviousReleaseId) để khi sự cố xảy ra,
/// Transaction Rollback #5c (BR-12) biết chính xác phiên bản ổn định cần khôi phục.
/// </summary>
[Table("DeploymentRecords")]
public class DeploymentRecord
{
    [Key]
    public int DeploymentId { get; set; }

    // Phiên bản đích được đưa lên chạy trên Server sau thao tác Deploy hoặc Rollback
    public int ReleaseId { get; set; }

    public int EnvironmentId { get; set; }

    // Khóa ngoại Nullable lưu phiên bản chạy trước đó trên Server — cơ sở dữ liệu bắt buộc cho tính năng Rollback (BR-12)
    public int? PreviousReleaseId { get; set; }

    // Phân biệt lệnh Deploy thường hay lệnh Rollback khẩn cấp
    public DeploymentAction ActionType { get; set; } = DeploymentAction.Deploy;

    [Required]
    [StringLength(100)]
    public string DeployedBy { get; set; } = string.Empty;

    public DeploymentResult ResultStatus { get; set; } = DeploymentResult.Success;

    [StringLength(1000)]
    public string DeploymentLog { get; set; } = string.Empty;

    public DateTime DeployedAt { get; set; } = DateTime.Now;

    [ForeignKey(nameof(ReleaseId))]
    public virtual ReleasePackage? Release { get; set; }

    [ForeignKey(nameof(EnvironmentId))]
    public virtual ServerEnvironment? Environment { get; set; }

    [ForeignKey(nameof(PreviousReleaseId))]
    public virtual ReleasePackage? PreviousRelease { get; set; }
}
