using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities;

/// <summary>Bảng 1: Projects — Dự án phần mềm &amp; Ngân sách</summary>
[Table("Projects")]
public class Project
{
    [Key]
    public int ProjectId { get; set; }

    [Required, StringLength(20)]
    public string ProjectCode { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string ProjectName { get; set; } = string.Empty;

    [StringLength(120)]
    public string ClientName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalBudget { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SpentBudget { get; set; }

    public ProjectStatus Status { get; set; } = ProjectStatus.Active;

    public virtual ICollection<Sprint> Sprints { get; set; } = new List<Sprint>();
    public virtual ICollection<WorkItem> WorkItems { get; set; } = new List<WorkItem>();
    public virtual ICollection<Release> Releases { get; set; } = new List<Release>();
}
