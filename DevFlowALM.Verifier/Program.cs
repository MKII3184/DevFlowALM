using System.Configuration;
using DevFlowALM.BUS.DependencyInjection;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.Enums;
using Microsoft.Extensions.DependencyInjection;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=========================================================================");
Console.WriteLine("  DEVFLOW ALM — BỘ KIỂM THỬ TỰ ĐỘNG (DI + ASYNC + LINQ + TRANSACTIONS)  ");
Console.WriteLine("=========================================================================\n");

string? connStr = ResolveConnectionString();
if (string.IsNullOrWhiteSpace(connStr) || connStr.Contains("YOUR_MYSQL_PASSWORD", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException(
        "Chưa cấu hình mật khẩu MySQL! Hãy thay YOUR_MYSQL_PASSWORD trong DevFlowALM.Verifier/App.config " +
        "(hoặc tạo App.local.config / đặt biến môi trường DEVFLOW_MYSQL_CONN).");
}

static string? ResolveConnectionString()
{
    string? cfgConn = ConfigurationManager.ConnectionStrings["DevFlowAlmConnection"]?.ConnectionString;
    if (!string.IsNullOrWhiteSpace(cfgConn) && !cfgConn.Contains("YOUR_MYSQL_PASSWORD", StringComparison.OrdinalIgnoreCase))
        return cfgConn;

    string? envConn = Environment.GetEnvironmentVariable("DEVFLOW_MYSQL_CONN");
    if (!string.IsNullOrWhiteSpace(envConn))
        return envConn;

    string localCfgPath = Path.Combine(AppContext.BaseDirectory, "App.local.config");
    if (File.Exists(localCfgPath))
    {
        var fileMap = new ExeConfigurationFileMap { ExeConfigFilename = localCfgPath };
        var localConfig = ConfigurationManager.OpenMappedExeConfiguration(fileMap, ConfigurationUserLevel.None);
        string? localConn = localConfig.ConnectionStrings.ConnectionStrings["DevFlowAlmConnection"]?.ConnectionString;
        if (!string.IsNullOrWhiteSpace(localConn))
            return localConn;
    }

    return cfgConn;
}

var services = new ServiceCollection();
services.AddDevFlowApplication(connStr);
await using var provider = services.BuildServiceProvider();

var projectService = provider.GetRequiredService<IProjectBacklogService>();
var sprintService = provider.GetRequiredService<ISprintExecutionService>();
var releaseService = provider.GetRequiredService<IReleaseCostingService>();

int passed = 0;
void AssertTrue(bool condition, string message)
{
    if (!condition) throw new Exception($"[FAIL] {message}");
    passed++;
    Console.WriteLine($"[PASS #{passed:00}] {message}");
}

int? testProjectId = null;

try
{
    // TC-01: Migration + Idempotent Seed (run twice)
    await projectService.InitializeSystemAsync();
    await projectService.InitializeSystemAsync();
    var initialProjects = await projectService.GetProjectsAsync();
    var initialDevs = await projectService.GetDevelopersAsync();
    AssertTrue(initialProjects.Any(p => p.ProjectCode == "PRJ-CLOUD") && initialProjects.Any(p => p.ProjectCode == "PRJ-AIOPS"),
        $"TC-01: Migration & Seed bất biến (Chạy 2 lần có {initialProjects.Count} dự án, {initialDevs.Count} Developers).");

    // Cleanup leftover PRJ-TEST-AUTO if exists from previous interrupted run
    var staleTest = initialProjects.FirstOrDefault(p => p.ProjectCode == "PRJ-TEST-AUTO");
    if (staleTest != null)
    {
        await projectService.DeleteProjectCascadeAsync(staleTest.ProjectId);
    }

    // TC-02: TV1 Bootstrap Transaction (Project + 3 ServerEnvironments + 2 Starter Backlog Items)
    var testPrj = await projectService.CreateProjectBootstrapAsync(new Project
    {
        ProjectCode = "PRJ-TEST-AUTO",
        ProjectName = "Automated Transaction Verification Project",
        ClientName = "CSE QA Verification",
        TotalBudget = 5000000m,
        PlannedHours = 100m,
        StartDate = DateTime.Today.AddDays(-10),
        TargetEndDate = DateTime.Today.AddDays(60),
        Status = ProjectStatus.Active
    }, seedStarterBacklog: true, actor: "AutoVerifier");
    testProjectId = testPrj.ProjectId;

    var testEnvs = await releaseService.GetEnvironmentsByProjectAsync(testPrj.ProjectId);
    var starterItems = await projectService.GetWorkItemsAsync(testPrj.ProjectId, backlogOnly: true);
    AssertTrue(testEnvs.Count == 3 && starterItems.Count == 2,
        $"TC-02 (TV1 Transaction #1): Bootstrap tạo nguyên tử 1 Project + {testEnvs.Count} ServerEnvironments + {starterItems.Count} Starter WorkItems.");

    // TC-03: TV1 Backlog CRUD + LINQ Dynamic Filter + Delete Backlog Item
    var itemA = await projectService.CreateWorkItemAsync(new WorkItem
    {
        ItemKey = "TST-101",
        ProjectId = testPrj.ProjectId,
        Title = "Xây dựng Auth Token Engine",
        ItemType = WorkItemType.Feature,
        Priority = PriorityLevel.Critical,
        StoryPoints = 5,
        EstimatedHours = 15m
    }, "AutoVerifier");

    var itemB = await projectService.CreateWorkItemAsync(new WorkItem
    {
        ItemKey = "TST-102",
        ProjectId = testPrj.ProjectId,
        Title = "Sửa lỗi Timeout Cache",
        ItemType = WorkItemType.Bug,
        Priority = PriorityLevel.High,
        StoryPoints = 3,
        EstimatedHours = 12m
    }, "AutoVerifier");

    var tempDel = await projectService.CreateWorkItemAsync(new WorkItem
    {
        ItemKey = "TST-DEL",
        ProjectId = testPrj.ProjectId,
        Title = "Hạng mục tạm để kiểm thử xóa BR-04",
        ItemType = WorkItemType.TechDebt,
        Priority = PriorityLevel.Low,
        StoryPoints = 1,
        EstimatedHours = 2m
    }, "AutoVerifier");
    await projectService.DeleteBacklogItemAsync(tempDel.WorkItemId);

    var filteredBugs = await projectService.GetWorkItemsAsync(
        testPrj.ProjectId, itemType: WorkItemType.Bug, backlogOnly: true, keyword: "Timeout");
    AssertTrue(filteredBugs.Count == 1 && filteredBugs[0].ItemKey == "TST-102",
        "TC-03 (TV1 LINQ & BR-04): Lọc đa tiêu chí Backlog chính xác & xóa Backlog hợp lệ thành công.");

    // TC-04: TV2 Create Sprint + Capacity Guard Rollback (Negative Transaction Test)
    var dev = initialDevs.First(d => d.EmployeeCode == "DEV-002"); // 250,000đ/h
    var sp1 = await sprintService.CreateSprintWithAllocationsAsync(new Sprint
    {
        ProjectId = testPrj.ProjectId,
        SprintCode = "TST-SP01",
        SprintName = "Test Sprint 01",
        SprintGoal = "Verify Capacity Guard & Rollover",
        StartDate = DateTime.Today.AddDays(-2),
        EndDate = DateTime.Today.AddDays(12),
        Status = SprintStatus.Active
    }, new List<(int, decimal)> { (dev.DeveloperId, 20m) }); // Max capacity = 20h!

    var sp2 = await sprintService.CreateSprintWithAllocationsAsync(new Sprint
    {
        ProjectId = testPrj.ProjectId,
        SprintCode = "TST-SP02",
        SprintName = "Test Sprint 02 (Next)",
        SprintGoal = "Rollover Target Sprint",
        StartDate = DateTime.Today.AddDays(13),
        EndDate = DateTime.Today.AddDays(27),
        Status = SprintStatus.Planned
    }, new List<(int, decimal)> { (dev.DeveloperId, 40m) });

    // Try assigning itemA (15h) + itemB (12h) = 27h > 20h max -> MUST ROLLBACK!
    bool rollbackCaught = false;
    try
    {
        await sprintService.AssignBacklogItemsToSprintAsync(
            sp1.SprintId, dev.DeveloperId, new List<int> { itemA.WorkItemId, itemB.WorkItemId }, "ScrumMaster");
    }
    catch (InvalidOperationException ex) when (ex.Message.Contains("CAPACITY GUARD"))
    {
        rollbackCaught = true;
    }

    var capsAfterRollback = await sprintService.GetSprintCapacitiesAsync(sp1.SprintId);
    var backlogAfterRollback = await projectService.GetWorkItemsAsync(testPrj.ProjectId, backlogOnly: true);
    AssertTrue(rollbackCaught
               && capsAfterRollback.First(c => c.DeveloperId == dev.DeveloperId).AllocatedHours == 0m
               && backlogAfterRollback.Any(w => w.ItemKey == "TST-101")
               && backlogAfterRollback.Any(w => w.ItemKey == "TST-102"),
        "TC-04 (TV2 Transaction #2 Rollback): Capacity Guard chặn 27h > 20h & Rollback toàn bộ 2 Task nguyên vẹn!");

    // TC-05: TV2 Positive Sprint Assignment (15h <= 20h -> Commit!)
    await sprintService.AssignBacklogItemsToSprintAsync(
        sp1.SprintId, dev.DeveloperId, new List<int> { itemA.WorkItemId }, "ScrumMaster");
    await sprintService.UpsertSprintCapacityAsync(sp1.SprintId, dev.DeveloperId, 30m);
    await sprintService.AssignBacklogItemsToSprintAsync(
        sp1.SprintId, dev.DeveloperId, new List<int> { itemB.WorkItemId }, "ScrumMaster");

    var capsAfterCommit = await sprintService.GetSprintCapacitiesAsync(sp1.SprintId);
    AssertTrue(capsAfterCommit.First(c => c.DeveloperId == dev.DeveloperId).AllocatedHours == 27m,
        "TC-05 (TV2 Transaction #2 Commit): Phân bổ hợp lệ cập nhật đúng AllocatedHours = 27h/30h.");

    // TC-06: TV2 State Machine Validation (Illegal jump Todo -> Done rejected, Valid chain passes)
    bool illegalJumpBlocked = false;
    try
    {
        await sprintService.TransitionWorkItemStatusAsync(itemA.WorkItemId, WorkItemStatus.Done, "Dev", "Illegal jump");
    }
    catch (InvalidOperationException)
    {
        illegalJumpBlocked = true;
    }

    // TC-08 & TC-09: TV3 Worklog 5-Table Costing Transaction (Budget Ceiling Rollback + Positive Commit)
    // Budget is 5,000,000đ. Dev rate = 250,000đ/h. 16h = 4,000,000đ (OK), then another 5h = 1,250,000đ (5.25M > 5M -> ROLLBACK!)
    var log1 = await releaseService.LogWorkAndBurnBudgetAsync(
        itemA.WorkItemId, dev.DeveloperId, DateTime.Today, 16m, "Code Auth Token Engine", dev.FullName);

    bool budgetRollbackCaught = false;
    try
    {
        await releaseService.LogWorkAndBurnBudgetAsync(
            itemA.WorkItemId, dev.DeveloperId, DateTime.Today, 5m, "Exceed budget test", dev.FullName);
    }
    catch (InvalidOperationException ex) when (ex.Message.Contains("NGÂN SÁCH"))
    {
        budgetRollbackCaught = true;
    }

    var prjAfterLog = await projectService.GetProjectByIdAsync(testPrj.ProjectId);
    var sprintItemsNow = await projectService.GetWorkItemsAsync(testPrj.ProjectId, sprintId: sp1.SprintId);
    var itemANow = sprintItemsNow.First(w => w.WorkItemId == itemA.WorkItemId);
    AssertTrue(illegalJumpBlocked && budgetRollbackCaught
               && log1.CostAmount == 4000000m
               && prjAfterLog!.SpentBudget == 4000000m
               && itemANow.Status == WorkItemStatus.InProgress
               && itemANow.ActualHours == 16m,
        "TC-06/08/09 (TV3 Transaction #4 + BR-08/09): Worklog trừ đúng 4,000,000đ, tự chuyển Todo->InProgress & Rollback khi vượt ngân sách 5,000,000đ!");

    // Complete itemA through full Kanban chain: InProgress -> CodeReview -> QAVerify -> Done
    await sprintService.TransitionWorkItemStatusAsync(itemA.WorkItemId, WorkItemStatus.CodeReview, dev.FullName, "PR ready");
    await sprintService.TransitionWorkItemStatusAsync(itemA.WorkItemId, WorkItemStatus.QAVerify, "TechLead", "LGTM");
    await sprintService.TransitionWorkItemStatusAsync(itemA.WorkItemId, WorkItemStatus.Done, "QA", "Passed all tests");

    // TC-07: TV2 Sprint Close & Rollover Transaction (itemA Done stays in sp1; itemB Todo rolls over to sp2!)
    int rolledOverCount = await sprintService.CloseSprintWithRolloverAsync(sp1.SprintId, sp2.SprintId, "ScrumMaster");
    var sp2Items = await projectService.GetWorkItemsAsync(testPrj.ProjectId, sprintId: sp2.SprintId);
    var sp2Caps = await sprintService.GetSprintCapacitiesAsync(sp2.SprintId);
    AssertTrue(rolledOverCount == 1
               && sp2Items.Any(w => w.ItemKey == "TST-102")
               && sp2Caps.First(c => c.DeveloperId == dev.DeveloperId).AllocatedHours == 12m,
        "TC-07 (TV2 Transaction #3 Rollover): Đóng Sprint 01 & tự động chuyển 1 Task tồn (TST-102, 12h) sang Sprint 02!");

    // TC-10 & TC-11: TV3 Release Packaging, Quality Gate Block, Staging -> Prod Deploy & Instant Rollback
    // First create base release v1.0.0 using starter item #1 moved to Done, deploy to Staging & Prod so Prod has a baseline
    var starter1 = starterItems[0];
    await sprintService.AssignBacklogItemsToSprintAsync(sp2.SprintId, dev.DeveloperId, new List<int> { starter1.WorkItemId }, "SM");
    await sprintService.TransitionWorkItemStatusAsync(starter1.WorkItemId, WorkItemStatus.InProgress, dev.FullName, "Start");
    await sprintService.TransitionWorkItemStatusAsync(starter1.WorkItemId, WorkItemStatus.CodeReview, dev.FullName, "PR");
    await sprintService.TransitionWorkItemStatusAsync(starter1.WorkItemId, WorkItemStatus.QAVerify, "Lead", "Review OK");
    await sprintService.TransitionWorkItemStatusAsync(starter1.WorkItemId, WorkItemStatus.Done, "QA", "Verified");

    var rel1 = await releaseService.CreateReleasePackageAsync(
        testPrj.ProjectId, "v1.0.0", "Baseline Release", "build-100", new List<int> { starter1.WorkItemId }, "DevOps");

    var stgEnv = testEnvs.First(e => e.Tier == EnvironmentTier.Staging);
    var prodEnv = testEnvs.First(e => e.Tier == EnvironmentTier.Production);

    // Quality Gate negative test: deploy v1.0.0 directly to PRODUCTION without STAGING -> MUST BLOCK!
    bool gateBlocked = false;
    try
    {
        await releaseService.DeployReleaseAsync(rel1.ReleaseId, prodEnv.EnvironmentId, "DevOps");
    }
    catch (InvalidOperationException ex) when (ex.Message.Contains("QUALITY GATE"))
    {
        gateBlocked = true;
    }
    AssertTrue(gateBlocked, "TC-10 (TV3 Quality Gate BR-11): Đã chặn triển khai thẳng v1.0.0 lên PRODUCTION khi chưa qua STAGING!");

    // Pass Staging -> Deploy Prod (v1.0.0 is now Live!)
    await releaseService.DeployReleaseAsync(rel1.ReleaseId, stgEnv.EnvironmentId, "DevOps");
    await releaseService.DeployReleaseAsync(rel1.ReleaseId, prodEnv.EnvironmentId, "DevOps");

    // Package itemA as v2.0.0 -> Deploy Staging -> Deploy Prod -> Trigger Emergency Rollback!
    var rel2 = await releaseService.CreateReleasePackageAsync(
        testPrj.ProjectId, "v2.0.0", "Feature Release Auth Engine", "build-200", new List<int> { itemA.WorkItemId }, "DevOps");
    await releaseService.DeployReleaseAsync(rel2.ReleaseId, stgEnv.EnvironmentId, "DevOps");
    await releaseService.DeployReleaseAsync(rel2.ReleaseId, prodEnv.EnvironmentId, "DevOps");

    await releaseService.RollbackEnvironmentAsync(prodEnv.EnvironmentId, "DevOps", "CPU spike 99% sau khi bật Auth Engine");

    var envsAfterRollback = await releaseService.GetEnvironmentsByProjectAsync(testPrj.ProjectId);
    var prodAfterRollback = envsAfterRollback.First(e => e.Tier == EnvironmentTier.Production);
    var allItemsAfterRollback = await projectService.GetWorkItemsAsync(testPrj.ProjectId);
    var itemAReopened = allItemsAfterRollback.First(w => w.WorkItemId == itemA.WorkItemId);
    var kpi = await releaseService.GetProjectDashboardKpiAsync(testPrj.ProjectId);

    AssertTrue(prodAfterRollback.CurrentVersionTag == "v1.0.0"
               && prodAfterRollback.HealthStatus == ServerHealthStatus.RolledBack
               && itemAReopened.Status == WorkItemStatus.QAVerify
               && itemAReopened.ReleaseId == null
               && kpi.TotalRollbacks == 1,
        "TC-11 (TV3 Transaction #5c Rollback): PRODUCTION hoàn tác tức thì v2.0.0 -> v1.0.0 & mở lại TST-101 về QAVerify!");

    Console.WriteLine($"\n=========================================================================");
    Console.WriteLine($"  TỔNG KẾT: {passed}/{passed} TEST CASES ĐẠT 100% TRÊN MYSQL THẬT!");
    Console.WriteLine($"=========================================================================");
}
finally
{
    if (testProjectId.HasValue)
    {
        await projectService.DeleteProjectCascadeAsync(testProjectId.Value);
        Console.WriteLine("  [CLEANUP] Đã dọn sạch dữ liệu kiểm thử tạm PRJ-TEST-AUTO khỏi MySQL.");
    }
}
