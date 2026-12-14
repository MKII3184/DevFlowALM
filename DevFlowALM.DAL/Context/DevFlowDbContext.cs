using DevFlowALM.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Context;

/// <summary>
/// Lớp DbContext trung tâm của Entity Framework Core (Code First) ánh xạ 10 thực thể C#
/// sang 10 bảng trong cơ sở dữ liệu MySQL (DevFlowAlmDb).
/// Chỉ tồn tại ở tầng DAL — tầng GUI tuyệt đối không được tham chiếu lớp này.
/// </summary>
public class DevFlowDbContext : DbContext
{
    // Mỗi DbSet<T> đại diện cho 1 bảng vật lý trong MySQL để truy vấn bằng LINQ và lưu qua SaveChangesAsync()
    public DbSet<Project> Projects { get; set; } = null!;
    public DbSet<Developer> Developers { get; set; } = null!;
    public DbSet<WorkItem> WorkItems { get; set; } = null!;
    public DbSet<Sprint> Sprints { get; set; } = null!;
    public DbSet<SprintAllocation> SprintAllocations { get; set; } = null!;
    public DbSet<WorkItemHistory> WorkItemHistories { get; set; } = null!;
    public DbSet<WorkLog> WorkLogs { get; set; } = null!;
    public DbSet<ServerEnvironment> ServerEnvironments { get; set; } = null!;
    public DbSet<ReleasePackage> ReleasePackages { get; set; } = null!;
    public DbSet<DeploymentRecord> DeploymentRecords { get; set; } = null!;

    /// <summary>
    /// Constructor nhận DbContextOptions được tiêm tự động bởi Dependency Injection
    /// (chuỗi kết nối MySQL được cấu hình từ App.config tại Program.cs -> AddDevFlowDal)
    /// </summary>
    public DevFlowDbContext(DbContextOptions<DevFlowDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Cấu hình Fluent API bổ sung cho Data Annotations:
    ///   1. Unique Indexes (ràng buộc duy nhất ở mức CSDL theo quy tắc BR-01)
    ///   2. Quan hệ Khóa ngoại (Foreign Key) với DeleteBehavior.Restrict chống lỗi vòng lặp cascade trên MySQL InnoDB
    ///   3. Độ chính xác số thập phân (Precision/Scale) cho các cột tiền tệ và giờ công
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =====================================================================
        // 1. UNIQUE INDEXES (Đảm bảo tính duy nhất BR-01 ngay ở tầng MySQL)
        // =====================================================================
        modelBuilder.Entity<Project>()
            .HasIndex(p => p.ProjectCode)
            .IsUnique();

        modelBuilder.Entity<Developer>()
            .HasIndex(d => d.EmployeeCode)
            .IsUnique();

        modelBuilder.Entity<WorkItem>()
            .HasIndex(w => w.ItemKey)
            .IsUnique();

        modelBuilder.Entity<Sprint>()
            .HasIndex(s => s.SprintCode)
            .IsUnique();

        // Unique Index kép: Trong 1 Sprint, mỗi Developer chỉ có duy nhất 1 dòng quỹ giờ Capacity
        modelBuilder.Entity<SprintAllocation>()
            .HasIndex(sa => new { sa.SprintId, sa.DeveloperId })
            .IsUnique();

        // Unique Index kép: Mã môi trường (DEV/STG/PROD) duy nhất trong phạm vi từng Dự án
        modelBuilder.Entity<ServerEnvironment>()
            .HasIndex(e => new { e.ProjectId, e.EnvCode })
            .IsUnique();

        // Unique Index kép: VersionTag (v1.0.0, v1.1.0...) duy nhất trong phạm vi từng Dự án
        modelBuilder.Entity<ReleasePackage>()
            .HasIndex(r => new { r.ProjectId, r.VersionTag })
            .IsUnique();

        // =====================================================================
        // 2. QUAN HỆ KHÓA NGOẠI (Dùng DeleteBehavior.Restrict để tránh lỗi
        //    multiple cascade paths / vòng lặp khóa ngoại trên MySQL InnoDB)
        // =====================================================================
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

        modelBuilder.Entity<Sprint>()
            .HasOne(s => s.Project)
            .WithMany(p => p.Sprints)
            .HasForeignKey(s => s.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SprintAllocation>()
            .HasOne(sa => sa.Sprint)
            .WithMany(s => s.SprintAllocations)
            .HasForeignKey(sa => sa.SprintId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SprintAllocation>()
            .HasOne(sa => sa.Developer)
            .WithMany(d => d.SprintAllocations)
            .HasForeignKey(sa => sa.DeveloperId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkItemHistory>()
            .HasOne(h => h.WorkItem)
            .WithMany(w => w.Histories)
            .HasForeignKey(h => h.WorkItemId)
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

        modelBuilder.Entity<ServerEnvironment>()
            .HasOne(e => e.Project)
            .WithMany(p => p.ServerEnvironments)
            .HasForeignKey(e => e.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        // ServerEnvironment trỏ tới ReleasePackage hiện đang chạy Live (quan hệ N-1 tùy chọn)
        modelBuilder.Entity<ServerEnvironment>()
            .HasOne(e => e.CurrentRelease)
            .WithMany()
            .HasForeignKey(e => e.CurrentReleaseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ReleasePackage>()
            .HasOne(r => r.Project)
            .WithMany(p => p.ReleasePackages)
            .HasForeignKey(r => r.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DeploymentRecord>()
            .HasOne(d => d.Release)
            .WithMany(r => r.DeploymentRecords)
            .HasForeignKey(d => d.ReleaseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DeploymentRecord>()
            .HasOne(d => d.Environment)
            .WithMany(e => e.DeploymentRecords)
            .HasForeignKey(d => d.EnvironmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Khóa ngoại thứ 2 trên DeploymentRecord lưu phiên bản liền trước phục vụ Rollback khẩn cấp (BR-12)
        modelBuilder.Entity<DeploymentRecord>()
            .HasOne(d => d.PreviousRelease)
            .WithMany()
            .HasForeignKey(d => d.PreviousReleaseId)
            .OnDelete(DeleteBehavior.Restrict);

        // =====================================================================
        // 3. CẤU HÌNH ĐỘ CHÍNH XÁC DECIMAL (Tiền tệ VNĐ & Giờ công)
        // =====================================================================
        modelBuilder.Entity<Project>().Property(p => p.TotalBudget).HasPrecision(18, 2);
        modelBuilder.Entity<Project>().Property(p => p.SpentBudget).HasPrecision(18, 2);
        modelBuilder.Entity<Project>().Property(p => p.PlannedHours).HasPrecision(10, 2);
        modelBuilder.Entity<Project>().Property(p => p.LoggedHours).HasPrecision(10, 2);

        modelBuilder.Entity<Developer>().Property(d => d.HourlyRate).HasPrecision(18, 2);
        modelBuilder.Entity<Developer>().Property(d => d.DefaultSprintCapacityHours).HasPrecision(8, 2);

        modelBuilder.Entity<WorkItem>().Property(w => w.EstimatedHours).HasPrecision(8, 2);
        modelBuilder.Entity<WorkItem>().Property(w => w.ActualHours).HasPrecision(8, 2);

        modelBuilder.Entity<SprintAllocation>().Property(sa => sa.MaxCapacityHours).HasPrecision(8, 2);
        modelBuilder.Entity<SprintAllocation>().Property(sa => sa.AllocatedHours).HasPrecision(8, 2);
        modelBuilder.Entity<SprintAllocation>().Property(sa => sa.LoggedHours).HasPrecision(8, 2);

        modelBuilder.Entity<WorkLog>().Property(l => l.HoursSpent).HasPrecision(6, 2);
        modelBuilder.Entity<WorkLog>().Property(l => l.CostAmount).HasPrecision(18, 2);
    }
}
