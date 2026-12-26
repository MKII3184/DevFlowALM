using DevFlowALM.DAL.Context;
using DevFlowALM.Entities;
using DevFlowALM.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Seed;

/// <summary>
/// Tự động chạy Migration và nạp dữ liệu mẫu gọn gàng (chỉ chạy 1 lần khi CSDL trống).
/// </summary>
public static class DevFlowDbInitializer
{
    public static async Task InitializeAsync(DevFlowDbContext db)
    {
        await db.Database.MigrateAsync();

        if (await db.Projects.AnyAsync())
            return;

        // 1. Dự án mẫu (1 dự án chính dễ demo + 1 dự án phụ để thử đổi trên Header)
        var p1 = new Project { ProjectCode = "PRJ-CLOUD", ProjectName = "CloudGate API Gateway", ClientName = "FinTech Corp", TotalBudget = 120_000_000m, SpentBudget = 7_500_000m, Status = ProjectStatus.Active };
        var p2 = new Project { ProjectCode = "PRJ-SHOP", ProjectName = "ShopLite E-Commerce", ClientName = "Retail VN", TotalBudget = 80_000_000m, SpentBudget = 0m, Status = ProjectStatus.Active };
        await db.Projects.AddRangeAsync(p1, p2);
        await db.SaveChangesAsync();

        // 2. Nhân sự mẫu (4 người gọn rõ)
        var d1 = new Developer { EmployeeCode = "DEV-01", FullName = "Nguyễn Minh Quân", RoleTitle = DevRole.TechLead, HourlyRate = 300_000m, CapacityHours = 60m, IsActive = true };
        var d2 = new Developer { EmployeeCode = "DEV-02", FullName = "Trần Thị Lan Anh", RoleTitle = DevRole.BackendDev, HourlyRate = 250_000m, CapacityHours = 40m, IsActive = true };
        var d3 = new Developer { EmployeeCode = "DEV-03", FullName = "Lê Hoàng Phúc", RoleTitle = DevRole.FrontendDev, HourlyRate = 200_000m, CapacityHours = 50m, IsActive = true };
        var d4 = new Developer { EmployeeCode = "DEV-04", FullName = "Phạm Ngọc Hà", RoleTitle = DevRole.QAEngineer, HourlyRate = 200_000m, CapacityHours = 40m, IsActive = true };
        await db.Developers.AddRangeAsync(d1, d2, d3, d4);
        await db.SaveChangesAsync();

        // 3. Sprint mẫu
        var sp1 = new Sprint { ProjectId = p1.ProjectId, SprintCode = "CLD-SP01", SprintName = "Sprint 1 - Core API", StartDate = DateTime.Today.AddDays(-7), EndDate = DateTime.Today.AddDays(7), Status = SprintStatus.Active };
        var sp2 = new Sprint { ProjectId = p1.ProjectId, SprintCode = "CLD-SP02", SprintName = "Sprint 2 - Dashboard", StartDate = DateTime.Today.AddDays(8), EndDate = DateTime.Today.AddDays(22), Status = SprintStatus.Planned };
        await db.Sprints.AddRangeAsync(sp1, sp2);
        await db.SaveChangesAsync();

        // 4. Release mẫu v1.0.0 đã lên Production
        var rel1 = new Release
        {
            ProjectId = p1.ProjectId,
            VersionTag = "v1.0.0",
            Title = "Bản phát hành nền tảng",
            ReleaseNotes = "- [CLD-01] Khởi tạo xác thực JWT",
            Status = ReleaseStatus.Production,
            CreatedAt = DateTime.Now.AddDays(-5),
            DeployedAt = DateTime.Now.AddDays(-4)
        };
        await db.Releases.AddAsync(rel1);
        await db.SaveChangesAsync();

        // 5. Công việc mẫu (đủ mọi trạng thái để test ngay tất cả 4 Tab!)
        var t1 = new WorkItem { ProjectId = p1.ProjectId, SprintId = sp1.SprintId, AssigneeId = d1.DeveloperId, ReleaseId = rel1.ReleaseId, ItemKey = "CLD-01", Title = "Xác thực JWT OAuth2", ItemType = WorkItemType.Feature, Priority = PriorityLevel.Critical, EstimatedHours = 16m, ActualHours = 15m, Status = WorkItemStatus.Released };
        var t2 = new WorkItem { ProjectId = p1.ProjectId, SprintId = sp1.SprintId, AssigneeId = d2.DeveloperId, ItemKey = "CLD-02", Title = "Giới hạn tần suất Redis Rate Limiter", ItemType = WorkItemType.Feature, Priority = PriorityLevel.High, EstimatedHours = 16m, ActualHours = 12m, Status = WorkItemStatus.Done };
        var t3 = new WorkItem { ProjectId = p1.ProjectId, SprintId = sp1.SprintId, AssigneeId = d2.DeveloperId, ItemKey = "CLD-03", Title = "Sửa lỗi rò bộ nhớ gRPC", ItemType = WorkItemType.Bug, Priority = PriorityLevel.Critical, EstimatedHours = 12m, ActualHours = 0m, Status = WorkItemStatus.Todo };
        var t4 = new WorkItem { ProjectId = p1.ProjectId, SprintId = sp1.SprintId, AssigneeId = d3.DeveloperId, ItemKey = "CLD-04", Title = "Giao diện biểu đồ lưu lượng", ItemType = WorkItemType.Feature, Priority = PriorityLevel.Medium, EstimatedHours = 20m, ActualHours = 0m, Status = WorkItemStatus.InProgress };
        var t5 = new WorkItem { ProjectId = p1.ProjectId, ItemKey = "CLD-05", Title = "Tích hợp Circuit Breaker", ItemType = WorkItemType.Feature, Priority = PriorityLevel.High, EstimatedHours = 18m, ActualHours = 0m, Status = WorkItemStatus.Backlog };
        var t6 = new WorkItem { ProjectId = p1.ProjectId, ItemKey = "CLD-06", Title = "Xuất báo cáo PDF hàng tháng", ItemType = WorkItemType.Feature, Priority = PriorityLevel.Low, EstimatedHours = 14m, ActualHours = 0m, Status = WorkItemStatus.Backlog };
        var t7 = new WorkItem { ProjectId = p2.ProjectId, ItemKey = "SHP-01", Title = "Giỏ hàng & Thanh toán VNPay", ItemType = WorkItemType.Feature, Priority = PriorityLevel.High, EstimatedHours = 20m, ActualHours = 0m, Status = WorkItemStatus.Backlog };
        await db.WorkItems.AddRangeAsync(t1, t2, t3, t4, t5, t6, t7);
        await db.SaveChangesAsync();

        // 6. WorkLog mẫu khớp chính xác với SpentBudget = 7,500,000đ
        await db.WorkLogs.AddRangeAsync(
            new WorkLog { WorkItemId = t1.WorkItemId, DeveloperId = d1.DeveloperId, WorkDate = DateTime.Today.AddDays(-6), HoursSpent = 15m, CostAmount = 4_500_000m, Note = "Hoàn thiện JWT middleware" },
            new WorkLog { WorkItemId = t2.WorkItemId, DeveloperId = d2.DeveloperId, WorkDate = DateTime.Today.AddDays(-2), HoursSpent = 12m, CostAmount = 3_000_000m, Note = "Cài đặt Redis Lua script" }
        );
        await db.SaveChangesAsync();
    }
}
