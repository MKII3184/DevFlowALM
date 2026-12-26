using System.Configuration;
using DevFlowALM.BUS.DependencyInjection;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.Enums;
using Microsoft.Extensions.DependencyInjection;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=============================================================");
Console.WriteLine("  DEVFLOW ALM LITE — KIỂM THỬ TỰ ĐỘNG (6 BẢNG / 4 THÀNH VIÊN)");
Console.WriteLine("=============================================================\n");

string? connStr = ResolveConnectionString();
if (string.IsNullOrWhiteSpace(connStr) || connStr.Contains("YOUR_MYSQL_PASSWORD", StringComparison.OrdinalIgnoreCase))
    throw new InvalidOperationException("Chưa cấu hình mật khẩu MySQL trong DevFlowALM.Verifier/App.config hoặc App.local.config!");

var services = new ServiceCollection();
services.AddDevFlowApplication(connStr);
await using var provider = services.BuildServiceProvider();

var tv1 = provider.GetRequiredService<IProjectBacklogService>();
var tv2 = provider.GetRequiredService<ISprintTeamService>();
var tv3 = provider.GetRequiredService<ITaskBoardService>();
var tv4 = provider.GetRequiredService<IReleaseReportService>();

int passed = 0;
void Assert(bool cond, string msg)
{
    if (!cond) throw new Exception($"[FAIL] {msg}");
    passed++;
    Console.WriteLine($"[PASS #{passed}] {msg}");
}

int? testPrjId = null;
try
{
    await tv1.InitializeSystemAsync();
    await tv1.InitializeSystemAsync();
    var projects = await tv1.GetProjectsAsync();
    var devs = await tv2.GetDevelopersAsync();
    Assert(projects.Any(p => p.ProjectCode == "PRJ-CLOUD") && devs.Count >= 4,
        $"Seed bất biến: {projects.Count} dự án, {devs.Count} nhân sự.");

    var stale = projects.FirstOrDefault(p => p.ProjectCode == "PRJ-TEST-LITE");
    if (stale != null) await tv1.DeleteProjectCascadeAsync(stale.ProjectId);

    // TV1 Tx #1: Tạo Dự án + 1 việc mẫu
    var prj = await tv1.CreateProjectAsync(new Project
    {
        ProjectCode = "PRJ-TEST-LITE",
        ProjectName = "Test Lite",
        ClientName = "QA",
        TotalBudget = 5_000_000m
    }, addSampleTask: true);
    testPrjId = prj.ProjectId;

    var initItems = await tv1.GetWorkItemsAsync(prj.ProjectId);
    Assert(initItems.Count == 1, "TV1 Transaction #1: Tạo Dự án + 1 công việc mẫu.");

    // TV1 Backlog CRUD + LINQ filter
    var t1 = await tv1.CreateWorkItemAsync(new WorkItem { ProjectId = prj.ProjectId, ItemKey = "TL-01", Title = "API Login", ItemType = WorkItemType.Feature, Priority = PriorityLevel.High, EstimatedHours = 12m });
    var t2 = await tv1.CreateWorkItemAsync(new WorkItem { ProjectId = prj.ProjectId, ItemKey = "TL-02", Title = "Fix Bug UI", ItemType = WorkItemType.Bug, Priority = PriorityLevel.Medium, EstimatedHours = 15m });
    var filtered = await tv1.GetWorkItemsAsync(prj.ProjectId, WorkItemStatus.Backlog, "Login");
    Assert(filtered.Count == 1 && filtered[0].ItemKey == "TL-01", "TV1 LINQ lọc chính xác từ khóa & trạng thái.");

    // TV2 Sprint Create + Activate
    var sp = await tv2.CreateSprintAsync(new Sprint { ProjectId = prj.ProjectId, SprintCode = "TL-SP01", SprintName = "Sprint 1", StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(14) });
    await tv2.ActivateSprintAsync(sp.SprintId);

    var dev = devs.FirstOrDefault(d => d.EmployeeCode == "DEV-04")
              ?? await tv2.CreateDeveloperAsync(new Developer { EmployeeCode = "DEV-TEST-LITE", FullName = "Test Dev", RoleTitle = DevRole.BackendDev, HourlyRate = 500_000m, CapacityHours = 20m });
    decimal savedRate = dev.HourlyRate;
    decimal savedCap = dev.CapacityHours;
    await tv2.UpdateDeveloperAsync(new Developer { DeveloperId = dev.DeveloperId, EmployeeCode = dev.EmployeeCode, FullName = dev.FullName, RoleTitle = dev.RoleTitle, HourlyRate = 500_000m, CapacityHours = 20m, IsActive = true });
    try
    {
        // TV3 Capacity Guard Rollback (12 + 15 = 27h > 20h)
        bool capBlocked = false;
        try { await tv3.AssignTasksToSprintAsync(sp.SprintId, dev.DeveloperId, [t1.WorkItemId, t2.WorkItemId]); }
        catch (InvalidOperationException) { capBlocked = true; }
        var afterRollback = await tv3.GetBacklogItemsAsync(prj.ProjectId);
        Assert(capBlocked && afterRollback.Any(w => w.ItemKey == "TL-01") && afterRollback.Any(w => w.ItemKey == "TL-02"),
            "TV3 Transaction #3a (Rollback): Chặn quá tải 27h > 20h và hoàn tác cả 2 task.");

        // TV3 Positive assign (12h <= 20h)
        await tv3.AssignTasksToSprintAsync(sp.SprintId, dev.DeveloperId, [t1.WorkItemId]);
        // TV3 Worklog budget burn & rollback
        var log = await tv3.LogWorkAsync(t1.WorkItemId, dev.DeveloperId, DateTime.Today, 8m, "Code");
        bool budgetBlocked = false;
        try { await tv3.LogWorkAsync(t1.WorkItemId, dev.DeveloperId, DateTime.Today, 4m, "Over"); }
        catch (InvalidOperationException) { budgetBlocked = true; }
        var prjCheck = (await tv1.GetProjectsAsync()).First(p => p.ProjectId == prj.ProjectId);
        Assert(log.CostAmount == 4_000_000m && budgetBlocked && prjCheck.SpentBudget == 4_000_000m,
            "TV3 Transaction #3b: Trừ đúng 4.000.000đ & Rollback khi vượt ngân sách 5.000.000đ.");
    }
    finally
    {
        await tv2.UpdateDeveloperAsync(new Developer { DeveloperId = dev.DeveloperId, EmployeeCode = dev.EmployeeCode, FullName = dev.FullName, RoleTitle = dev.RoleTitle, HourlyRate = savedRate, CapacityHours = savedCap, IsActive = true });
    }

    // TV3 Done + TV4 Release Quality Gate + Rollback
    await tv3.ChangeTaskStatusAsync(t1.WorkItemId, WorkItemStatus.Done);
    var rel = await tv4.CreateReleaseAsync(prj.ProjectId, "v1.0.0", "First", [t1.WorkItemId]);
    bool gateBlocked = false;
    try { await tv4.DeployToProductionAsync(rel.ReleaseId); }
    catch (InvalidOperationException) { gateBlocked = true; }
    await tv4.DeployToStagingAsync(rel.ReleaseId);
    await tv4.DeployToProductionAsync(rel.ReleaseId);
    await tv4.RollbackReleaseAsync(rel.ReleaseId);
    var taskAfterRollback = (await tv1.GetWorkItemsAsync(prj.ProjectId)).First(w => w.WorkItemId == t1.WorkItemId);
    Assert(gateBlocked && taskAfterRollback.Status == WorkItemStatus.InProgress,
        "TV4 Quality Gate & Rollback Transaction #4b: Chặn nhảy cóc lên Prod và mở lại task về InProgress.");

    // TV2 Sprint Close Rollover
    int rolled = await tv2.CloseSprintAndRolloverAsync(sp.SprintId);
    Assert(rolled == 1, "TV2 Transaction #2: Đóng Sprint & tự trả 1 task chưa Done về Backlog.");

    Console.WriteLine($"\n=============================================================");
    Console.WriteLine($"  TỔNG KẾT: {passed}/{passed} TEST CASES ĐẠT 100%!");
    Console.WriteLine($"=============================================================");
}
finally
{
    if (testPrjId.HasValue)
    {
        await tv1.DeleteProjectCascadeAsync(testPrjId.Value);
    }
    Console.WriteLine("  [CLEANUP] Đã dọn dữ liệu kiểm thử tạm.");
}

static string? ResolveConnectionString()
{
    string? cfgConn = ConfigurationManager.ConnectionStrings["DevFlowAlmConnection"]?.ConnectionString;
    if (!string.IsNullOrWhiteSpace(cfgConn) && !cfgConn.Contains("YOUR_MYSQL_PASSWORD", StringComparison.OrdinalIgnoreCase))
        return cfgConn;

    string? envConn = Environment.GetEnvironmentVariable("DEVFLOW_MYSQL_CONN");
    if (!string.IsNullOrWhiteSpace(envConn)) return envConn;

    string localCfg = Path.Combine(AppContext.BaseDirectory, "App.local.config");
    if (File.Exists(localCfg))
    {
        var map = new ExeConfigurationFileMap { ExeConfigFilename = localCfg };
        return ConfigurationManager.OpenMappedExeConfiguration(map, ConfigurationUserLevel.None)
            .ConnectionStrings.ConnectionStrings["DevFlowAlmConnection"]?.ConnectionString;
    }
    return cfgConn;
}
