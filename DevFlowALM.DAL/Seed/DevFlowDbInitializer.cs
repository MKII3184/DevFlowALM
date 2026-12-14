using DevFlowALM.DAL.Context;
using DevFlowALM.Entities;
using DevFlowALM.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Seed;

/// <summary>
/// Lớp khởi tạo Cơ sở dữ liệu & nạp dữ liệu mẫu tự động (Code First Migration + Idempotent Data Seeding).
/// Quy tắc chống trùng lặp: luôn kiểm tra !await context.Developers.AnyAsync() và !await context.Projects.AnyAsync()
/// trước khi chèn, đảm bảo chạy lại ứng dụng bao nhiêu lần cũng không bao giờ tạo dữ liệu trùng!
/// </summary>
public static class DevFlowDbInitializer
{
    public static async Task InitializeAsync(DevFlowDbContext context)
    {
        // Tự động tạo database DevFlowAlmDb và áp dụng các file Migration Code First còn thiếu lên MySQL
        await context.Database.MigrateAsync();

        // 1. Seed Developers (idempotent)
        if (!await context.Developers.AnyAsync())
        {
            var devs = new List<Developer>
            {
                new()
                {
                    EmployeeCode = "DEV-001",
                    FullName = "Nguyễn Minh Quân",
                    Email = "quan.nm@devflow.vn",
                    RoleTitle = DevRole.TechLead,
                    SkillStack = "C#, .NET 10, System Architecture, MySQL, Kubernetes",
                    HourlyRate = 350000m,
                    DefaultSprintCapacityHours = 60m,
                    IsActive = true
                },
                new()
                {
                    EmployeeCode = "DEV-002",
                    FullName = "Trần Thị Lan Anh",
                    Email = "anh.ttl@devflow.vn",
                    RoleTitle = DevRole.BackendDev,
                    SkillStack = "C#, ASP.NET Core, EF Core, Redis, gRPC",
                    HourlyRate = 250000m,
                    DefaultSprintCapacityHours = 80m,
                    IsActive = true
                },
                new()
                {
                    EmployeeCode = "DEV-003",
                    FullName = "Lê Hoàng Phúc",
                    Email = "phuc.lh@devflow.vn",
                    RoleTitle = DevRole.FrontendDev,
                    SkillStack = "TypeScript, React, WinForms, Tailwind, GraphQL",
                    HourlyRate = 220000m,
                    DefaultSprintCapacityHours = 80m,
                    IsActive = true
                },
                new()
                {
                    EmployeeCode = "DEV-004",
                    FullName = "Phạm Ngọc Hà",
                    Email = "ha.pn@devflow.vn",
                    RoleTitle = DevRole.QAEngineer,
                    SkillStack = "Playwright, xUnit, JMeter, Postman, Automation QA",
                    HourlyRate = 200000m,
                    DefaultSprintCapacityHours = 70m,
                    IsActive = true
                },
                new()
                {
                    EmployeeCode = "DEV-005",
                    FullName = "Vũ Quốc Bảo",
                    Email = "bao.vq@devflow.vn",
                    RoleTitle = DevRole.DevOpsEngineer,
                    SkillStack = "Docker, GitHub Actions, Terraform, AWS EKS, Linux",
                    HourlyRate = 280000m,
                    DefaultSprintCapacityHours = 60m,
                    IsActive = true
                }
            };

            await context.Developers.AddRangeAsync(devs);
            await context.SaveChangesAsync();
        }

        // 2. Seed Projects, Environments, Sprints, WorkItems, WorkLogs, Release v1.0.0 (idempotent)
        if (!await context.Projects.AnyAsync())
        {
            var devs = await context.Developers.OrderBy(d => d.EmployeeCode).ToListAsync();
            var lead = devs[0];     // DEV-001
            var beDev = devs[1];    // DEV-002
            var feDev = devs[2];    // DEV-003
            var qaEng = devs[3];    // DEV-004
            var devOps = devs[4];   // DEV-005

            var prjCloud = new Project
            {
                ProjectCode = "PRJ-CLOUD",
                ProjectName = "CloudGate Microservices & API Gateway",
                ClientName = "VietCloud Enterprise Corp",
                TotalBudget = 450000000m,
                SpentBudget = 12350000m,
                PlannedHours = 1200m,
                LoggedHours = 45m,
                StartDate = new DateTime(2026, 10, 1),
                TargetEndDate = new DateTime(2027, 3, 31),
                Status = ProjectStatus.Active
            };

            var prjAiOps = new Project
            {
                ProjectCode = "PRJ-AIOPS",
                ProjectName = "AIOps Log Anomaly Detection Platform",
                ClientName = "CSE Research Lab",
                TotalBudget = 320000000m,
                SpentBudget = 0m,
                PlannedHours = 800m,
                LoggedHours = 0m,
                StartDate = new DateTime(2026, 11, 1),
                TargetEndDate = new DateTime(2027, 4, 30),
                Status = ProjectStatus.Active
            };

            await context.Projects.AddRangeAsync(prjCloud, prjAiOps);
            await context.SaveChangesAsync();

            // Server Environments for both projects
            var cloudDevEnv = new ServerEnvironment
            {
                ProjectId = prjCloud.ProjectId,
                EnvCode = "CLOUD-DEV",
                EnvName = "CloudGate DEV Cluster",
                Tier = EnvironmentTier.Development,
                ServerUrl = "https://dev-gateway.cloudgate.internal",
                HealthStatus = ServerHealthStatus.Healthy,
                LastDeployedAt = new DateTime(2026, 11, 20, 10, 0, 0)
            };
            var cloudStgEnv = new ServerEnvironment
            {
                ProjectId = prjCloud.ProjectId,
                EnvCode = "CLOUD-STG",
                EnvName = "CloudGate STAGING EKS",
                Tier = EnvironmentTier.Staging,
                ServerUrl = "https://stg-gateway.cloudgate.internal",
                HealthStatus = ServerHealthStatus.Healthy,
                LastDeployedAt = new DateTime(2026, 11, 22, 14, 30, 0)
            };
            var cloudProdEnv = new ServerEnvironment
            {
                ProjectId = prjCloud.ProjectId,
                EnvCode = "CLOUD-PROD",
                EnvName = "CloudGate PRODUCTION EKS",
                Tier = EnvironmentTier.Production,
                ServerUrl = "https://api.cloudgate.vn",
                HealthStatus = ServerHealthStatus.Healthy,
                LastDeployedAt = new DateTime(2026, 11, 25, 22, 0, 0)
            };

            var aiDevEnv = new ServerEnvironment
            {
                ProjectId = prjAiOps.ProjectId,
                EnvCode = "AIOPS-DEV",
                EnvName = "AIOps DEV Sandbox",
                Tier = EnvironmentTier.Development,
                ServerUrl = "https://dev.aiops.cse.edu.vn",
                HealthStatus = ServerHealthStatus.Healthy
            };
            var aiStgEnv = new ServerEnvironment
            {
                ProjectId = prjAiOps.ProjectId,
                EnvCode = "AIOPS-STG",
                EnvName = "AIOps STAGING GPU Node",
                Tier = EnvironmentTier.Staging,
                ServerUrl = "https://stg.aiops.cse.edu.vn",
                HealthStatus = ServerHealthStatus.Healthy
            };
            var aiProdEnv = new ServerEnvironment
            {
                ProjectId = prjAiOps.ProjectId,
                EnvCode = "AIOPS-PROD",
                EnvName = "AIOps PRODUCTION Cluster",
                Tier = EnvironmentTier.Production,
                ServerUrl = "https://aiops.cse.edu.vn",
                HealthStatus = ServerHealthStatus.Healthy
            };

            await context.ServerEnvironments.AddRangeAsync(
                cloudDevEnv, cloudStgEnv, cloudProdEnv, aiDevEnv, aiStgEnv, aiProdEnv);
            await context.SaveChangesAsync();

            // Sprints for PRJ-CLOUD
            var sp1 = new Sprint
            {
                ProjectId = prjCloud.ProjectId,
                SprintCode = "CLOUD-SP01",
                SprintName = "Sprint 01 - Core Auth & Gateway Routing",
                SprintGoal = "Hoàn thiện OAuth2 JWT và Reverse Proxy routing lõi",
                StartDate = new DateTime(2026, 11, 1),
                EndDate = new DateTime(2026, 11, 25),
                Status = SprintStatus.Closed
            };

            var sp2 = new Sprint
            {
                ProjectId = prjCloud.ProjectId,
                SprintCode = "CLOUD-SP02",
                SprintName = "Sprint 02 - Rate Limiter, Tracing & Billing",
                SprintGoal = "Triển khai Redis Rate Limiter, Distributed Tracing và Dashboard",
                StartDate = new DateTime(2026, 12, 1),
                EndDate = new DateTime(2026, 12, 21),
                Status = SprintStatus.Active
            };

            var sp3 = new Sprint
            {
                ProjectId = prjCloud.ProjectId,
                SprintCode = "CLOUD-SP03",
                SprintName = "Sprint 03 - Auto-Scaling & Chaos Testing",
                SprintGoal = "Chuẩn bị kế hoạch Rollover và tải cao Q1/2027",
                StartDate = new DateTime(2026, 12, 22),
                EndDate = new DateTime(2027, 1, 10),
                Status = SprintStatus.Planned
            };

            var aiSp1 = new Sprint
            {
                ProjectId = prjAiOps.ProjectId,
                SprintCode = "AIOPS-SP01",
                SprintName = "Sprint 01 - Log Ingestion Pipeline",
                SprintGoal = "Xây dựng Kafka consumer và chuẩn hóa log schema",
                StartDate = new DateTime(2026, 12, 5),
                EndDate = new DateTime(2026, 12, 26),
                Status = SprintStatus.Active
            };

            await context.Sprints.AddRangeAsync(sp1, sp2, sp3, aiSp1);
            await context.SaveChangesAsync();

            // Sprint Allocations for Active Sprint CLOUD-SP02 (beDev loaded at 60/80h so +25h tests Capacity Guard!)
            await context.SprintAllocations.AddRangeAsync(
                new SprintAllocation { SprintId = sp2.SprintId, DeveloperId = lead.DeveloperId, MaxCapacityHours = 60m, AllocatedHours = 24m, LoggedHours = 12m },
                new SprintAllocation { SprintId = sp2.SprintId, DeveloperId = beDev.DeveloperId, MaxCapacityHours = 80m, AllocatedHours = 60m, LoggedHours = 18m },
                new SprintAllocation { SprintId = sp2.SprintId, DeveloperId = feDev.DeveloperId, MaxCapacityHours = 80m, AllocatedHours = 32m, LoggedHours = 10m },
                new SprintAllocation { SprintId = sp2.SprintId, DeveloperId = qaEng.DeveloperId, MaxCapacityHours = 70m, AllocatedHours = 20m, LoggedHours = 5m },
                new SprintAllocation { SprintId = sp2.SprintId, DeveloperId = devOps.DeveloperId, MaxCapacityHours = 60m, AllocatedHours = 16m, LoggedHours = 0m },

                // Allocations for Planned Sprint CLOUD-SP03 (ready for Rollover!)
                new SprintAllocation { SprintId = sp3.SprintId, DeveloperId = lead.DeveloperId, MaxCapacityHours = 60m, AllocatedHours = 0m, LoggedHours = 0m },
                new SprintAllocation { SprintId = sp3.SprintId, DeveloperId = beDev.DeveloperId, MaxCapacityHours = 80m, AllocatedHours = 0m, LoggedHours = 0m },
                new SprintAllocation { SprintId = sp3.SprintId, DeveloperId = feDev.DeveloperId, MaxCapacityHours = 80m, AllocatedHours = 0m, LoggedHours = 0m },

                // Allocations for AIOps SP01
                new SprintAllocation { SprintId = aiSp1.SprintId, DeveloperId = lead.DeveloperId, MaxCapacityHours = 40m, AllocatedHours = 16m, LoggedHours = 0m },
                new SprintAllocation { SprintId = aiSp1.SprintId, DeveloperId = beDev.DeveloperId, MaxCapacityHours = 60m, AllocatedHours = 20m, LoggedHours = 0m }
            );
            await context.SaveChangesAsync();

            // Base Release v1.0.0 live on DEV, STAGING, PRODUCTION
            var rel100 = new ReleasePackage
            {
                ProjectId = prjCloud.ProjectId,
                VersionTag = "v1.0.0",
                ReleaseTitle = "CloudGate GA Foundation Release",
                BuildNumber = "build-20261125.1",
                Status = ReleaseStatus.ProductionLive,
                ReleaseNotes = "- [Feature] CLD-101: Xây dựng OAuth2 JWT Auth Service & Reverse Proxy lõi (8 SP)",
                CreatedAt = new DateTime(2026, 11, 20, 9, 0, 0)
            };
            await context.ReleasePackages.AddAsync(rel100);
            await context.SaveChangesAsync();

            // Link v1.0.0 to CloudGate environments
            cloudDevEnv.CurrentReleaseId = rel100.ReleaseId;
            cloudStgEnv.CurrentReleaseId = rel100.ReleaseId;
            cloudProdEnv.CurrentReleaseId = rel100.ReleaseId;

            await context.DeploymentRecords.AddRangeAsync(
                new DeploymentRecord
                {
                    ReleaseId = rel100.ReleaseId,
                    EnvironmentId = cloudDevEnv.EnvironmentId,
                    ActionType = DeploymentAction.Deploy,
                    DeployedBy = devOps.FullName,
                    ResultStatus = DeploymentResult.Success,
                    DeploymentLog = "Initial deploy v1.0.0 to DEV passed smoke tests.",
                    DeployedAt = new DateTime(2026, 11, 20, 10, 0, 0)
                },
                new DeploymentRecord
                {
                    ReleaseId = rel100.ReleaseId,
                    EnvironmentId = cloudStgEnv.EnvironmentId,
                    ActionType = DeploymentAction.Deploy,
                    DeployedBy = devOps.FullName,
                    ResultStatus = DeploymentResult.Success,
                    DeploymentLog = "Deploy v1.0.0 to STAGING passed QA regression suite (142/142).",
                    DeployedAt = new DateTime(2026, 11, 22, 14, 30, 0)
                },
                new DeploymentRecord
                {
                    ReleaseId = rel100.ReleaseId,
                    EnvironmentId = cloudProdEnv.EnvironmentId,
                    ActionType = DeploymentAction.Deploy,
                    DeployedBy = devOps.FullName,
                    ResultStatus = DeploymentResult.Success,
                    DeploymentLog = "Zero-downtime blue/green rollout v1.0.0 to PRODUCTION.",
                    DeployedAt = new DateTime(2026, 11, 25, 22, 0, 0)
                }
            );
            await context.SaveChangesAsync();

            // Seed 10 WorkItems for PRJ-CLOUD + 2 for PRJ-AIOPS
            var wi101 = new WorkItem
            {
                ItemKey = "CLD-101",
                ProjectId = prjCloud.ProjectId,
                SprintId = sp1.SprintId,
                AssigneeId = lead.DeveloperId,
                ReleaseId = rel100.ReleaseId,
                Title = "Xây dựng OAuth2 JWT Auth Service & Reverse Proxy lõi",
                Description = "Triển khai YARP reverse proxy tích hợp xác thực JWT RS256.",
                ItemType = WorkItemType.Feature,
                Priority = PriorityLevel.Critical,
                StoryPoints = 8,
                EstimatedHours = 24m,
                ActualHours = 22m,
                Status = WorkItemStatus.Released,
                CreatedAt = new DateTime(2026, 11, 1)
            };

            var wi102 = new WorkItem
            {
                ItemKey = "CLD-102",
                ProjectId = prjCloud.ProjectId,
                SprintId = sp2.SprintId,
                AssigneeId = beDev.DeveloperId,
                Title = "Triển khai Sliding Window Rate Limiter dùng Redis",
                Description = "Giới hạn 1000 req/phút theo API Key, hỗ trợ Redis cluster.",
                ItemType = WorkItemType.Feature,
                Priority = PriorityLevel.High,
                StoryPoints = 8,
                EstimatedHours = 30m,
                ActualHours = 18m,
                Status = WorkItemStatus.Done,
                CreatedAt = new DateTime(2026, 12, 1)
            };

            var wi103 = new WorkItem
            {
                ItemKey = "CLD-103",
                ProjectId = prjCloud.ProjectId,
                SprintId = sp2.SprintId,
                AssigneeId = beDev.DeveloperId,
                Title = "Vá lỗ hổng Memory Leak trong gRPC Stream Connection Pool",
                Description = "Giải phóng channel khi client ngắt kết nối đột ngột.",
                ItemType = WorkItemType.Hotfix,
                Priority = PriorityLevel.Critical,
                StoryPoints = 5,
                EstimatedHours = 16m,
                ActualHours = 0m,
                Status = WorkItemStatus.Done,
                CreatedAt = new DateTime(2026, 12, 3)
            };

            var wi104 = new WorkItem
            {
                ItemKey = "CLD-104",
                ProjectId = prjCloud.ProjectId,
                SprintId = sp2.SprintId,
                AssigneeId = lead.DeveloperId,
                Title = "Tích hợp OpenTelemetry Distributed Tracing & Prometheus",
                Description = "Thu thập span latency p95/p99 đẩy về Grafana.",
                ItemType = WorkItemType.Feature,
                Priority = PriorityLevel.High,
                StoryPoints = 8,
                EstimatedHours = 24m,
                ActualHours = 12m,
                Status = WorkItemStatus.QAVerify,
                CreatedAt = new DateTime(2026, 12, 4)
            };

            var wi105 = new WorkItem
            {
                ItemKey = "CLD-105",
                ProjectId = prjCloud.ProjectId,
                SprintId = sp2.SprintId,
                AssigneeId = feDev.DeveloperId,
                Title = "Thiết kế giao diện Biểu đồ Traffic Realtime & Alert Panel",
                Description = "Hiển thị throughput theo từng microservice và cảnh báo lỗi 5xx.",
                ItemType = WorkItemType.Feature,
                Priority = PriorityLevel.Medium,
                StoryPoints = 5,
                EstimatedHours = 32m,
                ActualHours = 10m,
                Status = WorkItemStatus.CodeReview,
                CreatedAt = new DateTime(2026, 12, 5)
            };

            var wi106 = new WorkItem
            {
                ItemKey = "CLD-106",
                ProjectId = prjCloud.ProjectId,
                SprintId = sp2.SprintId,
                AssigneeId = qaEng.DeveloperId,
                Title = "Viết bộ Kịch bản Load Test JMeter 5000 CCU",
                Description = "Kiểm tra chịu tải gateway ở ngưỡng 5000 kết nối đồng thời.",
                ItemType = WorkItemType.TechDebt,
                Priority = PriorityLevel.Medium,
                StoryPoints = 5,
                EstimatedHours = 20m,
                ActualHours = 5m,
                Status = WorkItemStatus.InProgress,
                CreatedAt = new DateTime(2026, 12, 6)
            };

            var wi107 = new WorkItem
            {
                ItemKey = "CLD-107",
                ProjectId = prjCloud.ProjectId,
                SprintId = sp2.SprintId,
                AssigneeId = beDev.DeveloperId,
                Title = "Sửa lỗi Deadlock khi gia hạn Refresh Token đồng thời",
                Description = "Thêm cơ chế distributed lock cho endpoint /auth/refresh.",
                ItemType = WorkItemType.Bug,
                Priority = PriorityLevel.High,
                StoryPoints = 3,
                EstimatedHours = 14m,
                ActualHours = 0m,
                Status = WorkItemStatus.Todo,
                CreatedAt = new DateTime(2026, 12, 7)
            };

            // 3 Unassigned Product Backlog Items (ready for Sprint Planning & Capacity Guard demo!)
            var wi108 = new WorkItem
            {
                ItemKey = "CLD-108",
                ProjectId = prjCloud.ProjectId,
                Title = "Tích hợp Circuit Breaker Polly v8 cho Upstream Service",
                Description = "Tự động ngắt mạch sau 5 lỗi liên tiếp và fallback cache.",
                ItemType = WorkItemType.Feature,
                Priority = PriorityLevel.High,
                StoryPoints = 5,
                EstimatedHours = 16m,
                ActualHours = 0m,
                Status = WorkItemStatus.Backlog,
                CreatedAt = new DateTime(2026, 12, 8)
            };

            var wi109 = new WorkItem
            {
                ItemKey = "CLD-109",
                ProjectId = prjCloud.ProjectId,
                Title = "Xây dựng Module Xuất Báo cáo SLA PDF hàng tháng",
                Description = "Tổng hợp uptime 99.95% và gửi tự động cho khách hàng.",
                ItemType = WorkItemType.Feature,
                Priority = PriorityLevel.Medium,
                StoryPoints = 8,
                EstimatedHours = 26m,
                ActualHours = 0m,
                Status = WorkItemStatus.Backlog,
                CreatedAt = new DateTime(2026, 12, 9)
            };

            var wi110 = new WorkItem
            {
                ItemKey = "CLD-110",
                ProjectId = prjCloud.ProjectId,
                Title = "Tối ưu Index truy vấn bảng AuditLog trên MySQL Partition",
                Description = "Phân vùng theo tháng để giảm thời gian query dưới 50ms.",
                ItemType = WorkItemType.TechDebt,
                Priority = PriorityLevel.Low,
                StoryPoints = 3,
                EstimatedHours = 12m,
                ActualHours = 0m,
                Status = WorkItemStatus.Backlog,
                CreatedAt = new DateTime(2026, 12, 10)
            };

            // AIOps project items
            var ai101 = new WorkItem
            {
                ItemKey = "AIO-101",
                ProjectId = prjAiOps.ProjectId,
                SprintId = aiSp1.SprintId,
                AssigneeId = beDev.DeveloperId,
                Title = "Xây dựng Kafka Consumer đọc Syslog thời gian thực",
                Description = "Xử lý 10k events/s đẩy sang tầng chuẩn hóa.",
                ItemType = WorkItemType.Feature,
                Priority = PriorityLevel.Critical,
                StoryPoints = 8,
                EstimatedHours = 20m,
                ActualHours = 0m,
                Status = WorkItemStatus.InProgress,
                CreatedAt = new DateTime(2026, 12, 6)
            };

            var ai102 = new WorkItem
            {
                ItemKey = "AIO-102",
                ProjectId = prjAiOps.ProjectId,
                Title = "Huấn luyện mô hình Isolation Forest phát hiện bất thường",
                Description = "Đánh giá F1-score trên tập log Kubernetes production.",
                ItemType = WorkItemType.Feature,
                Priority = PriorityLevel.High,
                StoryPoints = 13,
                EstimatedHours = 32m,
                ActualHours = 0m,
                Status = WorkItemStatus.Backlog,
                CreatedAt = new DateTime(2026, 12, 8)
            };

            await context.WorkItems.AddRangeAsync(
                wi101, wi102, wi103, wi104, wi105, wi106, wi107, wi108, wi109, wi110, ai101, ai102);
            await context.SaveChangesAsync();

            // Seed WorkLogs matching SpentBudget = 12,350,000 VNĐ and LoggedHours = 45h
            await context.WorkLogs.AddRangeAsync(
                new WorkLog
                {
                    WorkItemId = wi102.WorkItemId,
                    DeveloperId = beDev.DeveloperId,
                    WorkDate = new DateTime(2026, 12, 5),
                    HoursSpent = 18m,
                    CostAmount = 18m * beDev.HourlyRate, // 4,500,000
                    WorkNote = "Hoàn thiện Redis Sliding Window Lua Script và unit tests",
                    IsApproved = true
                },
                new WorkLog
                {
                    WorkItemId = wi104.WorkItemId,
                    DeveloperId = lead.DeveloperId,
                    WorkDate = new DateTime(2026, 12, 7),
                    HoursSpent = 12m,
                    CostAmount = 12m * lead.HourlyRate, // 4,200,000
                    WorkNote = "Cấu hình OpenTelemetry exporter & Prometheus scrape metrics",
                    IsApproved = true
                },
                new WorkLog
                {
                    WorkItemId = wi105.WorkItemId,
                    DeveloperId = feDev.DeveloperId,
                    WorkDate = new DateTime(2026, 12, 8),
                    HoursSpent = 10m,
                    CostAmount = 10m * feDev.HourlyRate, // 2,200,000
                    WorkNote = "Dựng UI realtime traffic charts & alert notifications",
                    IsApproved = true
                },
                new WorkLog
                {
                    WorkItemId = wi106.WorkItemId,
                    DeveloperId = qaEng.DeveloperId,
                    WorkDate = new DateTime(2026, 12, 9),
                    HoursSpent = 5m,
                    CostAmount = 5m * qaEng.HourlyRate, // 1,000,000 -> total 11,900,000 (let's match exact SpentBudget!)
                    WorkNote = "Khởi tạo kịch bản JMeter stress test cho Gateway",
                    IsApproved = true
                }
            );
            prjCloud.SpentBudget = 11900000m;
            prjCloud.LoggedHours = 45m;

            // Seed WorkItemHistories
            await context.WorkItemHistories.AddRangeAsync(
                new WorkItemHistory { WorkItemId = wi101.WorkItemId, OldStatus = WorkItemStatus.Done, NewStatus = WorkItemStatus.Released, ChangedBy = devOps.FullName, Note = "Đóng gói vào bản phát hành v1.0.0", ChangedAt = new DateTime(2026, 11, 20) },
                new WorkItemHistory { WorkItemId = wi102.WorkItemId, OldStatus = WorkItemStatus.QAVerify, NewStatus = WorkItemStatus.Done, ChangedBy = qaEng.FullName, Note = "QA xác nhận vượt qua toàn bộ test case Rate Limiter", ChangedAt = new DateTime(2026, 12, 8) },
                new WorkItemHistory { WorkItemId = wi103.WorkItemId, OldStatus = WorkItemStatus.QAVerify, NewStatus = WorkItemStatus.Done, ChangedBy = qaEng.FullName, Note = "Đã kiểm thử soak test 24h không còn memory leak", ChangedAt = new DateTime(2026, 12, 9) },
                new WorkItemHistory { WorkItemId = wi104.WorkItemId, OldStatus = WorkItemStatus.CodeReview, NewStatus = WorkItemStatus.QAVerify, ChangedBy = lead.FullName, Note = "Merged PR #42, chuyển QA xác minh metrics", ChangedAt = new DateTime(2026, 12, 10) },
                new WorkItemHistory { WorkItemId = wi107.WorkItemId, OldStatus = WorkItemStatus.Backlog, NewStatus = WorkItemStatus.Todo, ChangedBy = lead.FullName, Note = "Phân bổ vào CLOUD-SP02", ChangedAt = new DateTime(2026, 12, 7) }
            );

            await context.SaveChangesAsync();
        }
    }
}
