using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities;

/// <summary>Bảng 6: Releases — Bản phát hành phần mềm (Draft -> Staging -> Production / RolledBack)</summary>
[Table("Releases")]
public class Release
{
    [Key]
    public int ReleaseId { get; set; }

    public int ProjectId { get; set; }

    [Required, StringLength(25)]
    public string VersionTag { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string ReleaseNotes { get; set; } = string.Empty;

    public ReleaseStatus Status { get; set; } = ReleaseStatus.Draft;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? DeployedAt { get; set; }

    [ForeignKey(nameof(ProjectId))]
    public virtual Project? Project { get; set; }

    public virtual ICollection<WorkItem> WorkItems { get; set; } = new List<WorkItem>();
}
