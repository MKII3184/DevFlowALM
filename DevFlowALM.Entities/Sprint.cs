using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.Entities;

/// <summary>Bảng 3: Sprints — Chu kỳ làm việc của Dự án</summary>
[Table("Sprints")]
public class Sprint
{
    [Key]
    public int SprintId { get; set; }

    public int ProjectId { get; set; }

    [Required, StringLength(25)]
    public string SprintCode { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string SprintName { get; set; } = string.Empty;

    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(14);

    public SprintStatus Status { get; set; } = SprintStatus.Planned;

    [ForeignKey(nameof(ProjectId))]
    public virtual Project? Project { get; set; }

    public virtual ICollection<WorkItem> WorkItems { get; set; } = new List<WorkItem>();
}
