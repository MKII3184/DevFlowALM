using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities;

/// <summary>
/// Thực thể Môi trường Máy chủ Triển khai (bảng ServerEnvironments — DEV / STAGING / UAT / PRODUCTION).
/// Được khởi tạo tự động 3 môi trường chuẩn khi tạo dự án qua Bootstrap Transaction #1 (BR-03).
/// Theo dõi phiên bản Release hiện đang chạy Live (CurrentReleaseId) và tình trạng HealthStatus.
/// </summary>
[Table("ServerEnvironments")]
public class ServerEnvironment
{
    [Key]
    public int EnvironmentId { get; set; }

    public int ProjectId { get; set; }

    [Required]
    [StringLength(30)] // Mã môi trường duy nhất trong phạm vi từng Dự án (VD: CLOUD-PROD)
    public string EnvCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string EnvName { get; set; } = string.Empty;

    // Cấp độ môi trường: dùng để kiểm tra Cổng chất lượng Staging trước Production (BR-11)
    public EnvironmentTier Tier { get; set; } = EnvironmentTier.Development;

    [Required]
    [StringLength(200)]
    public string ServerUrl { get; set; } = string.Empty;

    // Khóa ngoại Nullable trỏ tới bản ReleasePackage đang chạy Live trên Server này (NULL nếu chưa từng deploy)
    public int? CurrentReleaseId { get; set; }

    public ServerHealthStatus HealthStatus { get; set; } = ServerHealthStatus.Healthy;

    public DateTime? LastDeployedAt { get; set; }

    [ForeignKey(nameof(ProjectId))]
    public virtual Project? Project { get; set; }

    [ForeignKey(nameof(CurrentReleaseId))]
    public virtual ReleasePackage? CurrentRelease { get; set; }

    // Lịch sử toàn bộ các lần Deploy & Rollback trên môi trường máy chủ này
    public virtual ICollection<DeploymentRecord> DeploymentRecords { get; set; } = new List<DeploymentRecord>();
}
