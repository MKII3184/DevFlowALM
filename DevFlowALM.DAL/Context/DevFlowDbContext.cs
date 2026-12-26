using DevFlowALM.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Context;

/// <summary>
/// DbContext ánh xạ đúng 6 bảng gọn nhẹ trong MySQL (DevFlowAlmDb).
/// </summary>
public class DevFlowDbContext : DbContext
{
    public DbSet<Project> Projects { get; set; } = null!;
    public DbSet<Developer> Developers { get; set; } = null!;
    public DbSet<Sprint> Sprints { get; set; } = null!;
    public DbSet<WorkItem> WorkItems { get; set; } = null!;
    public DbSet<WorkLog> WorkLogs { get; set; } = null!;
    public DbSet<Release> Releases { get; set; } = null!;

    public DevFlowDbContext(DbContextOptions<DevFlowDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Unique Indexes (chống trùng mã ở tầng CSDL)
        modelBuilder.Entity<Project>().HasIndex(p => p.ProjectCode).IsUnique();
        modelBuilder.Entity<Developer>().HasIndex(d => d.EmployeeCode).IsUnique();
        modelBuilder.Entity<Sprint>().HasIndex(s => s.SprintCode).IsUnique();
        modelBuilder.Entity<WorkItem>().HasIndex(w => w.ItemKey).IsUnique();
        modelBuilder.Entity<Release>().HasIndex(r => new { r.ProjectId, r.VersionTag }).IsUnique();

        // DeleteBehavior.Restrict để tránh xóa nhầm dây chuyền lịch sử trên MySQL
        modelBuilder.Entity<Sprint>()
            .HasOne(s => s.Project)
            .WithMany(p => p.Sprints)
            .HasForeignKey(s => s.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkItem>()
            .HasOne(w => w.Project)
            .WithMany(p => p.WorkItems)
            .HasForeignKey(w => w.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkItem>()
            .HasOne(w => w.Sprint)
            .WithMany(s => s.WorkItems)
            .HasForeignKey(w => w.SprintId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkItem>()
            .HasOne(w => w.Assignee)
            .WithMany(d => d.AssignedWorkItems)
            .HasForeignKey(w => w.AssigneeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkItem>()
            .HasOne(w => w.Release)
            .WithMany(r => r.WorkItems)
            .HasForeignKey(w => w.ReleaseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkLog>()
            .HasOne(l => l.WorkItem)
            .WithMany(w => w.WorkLogs)
            .HasForeignKey(l => l.WorkItemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkLog>()
            .HasOne(l => l.Developer)
            .WithMany(d => d.WorkLogs)
            .HasForeignKey(l => l.DeveloperId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Release>()
            .HasOne(r => r.Project)
            .WithMany(p => p.Releases)
            .HasForeignKey(r => r.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
