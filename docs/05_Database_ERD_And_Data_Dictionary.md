> **Lưu ý:** Tài liệu này mô tả bản đầy đủ **v1-full (10 bảng)** — xem mã nguồn cũ bằng `git checkout v1-full`. Bản **Lite v2 (6 bảng / 4 tab / 4 thành viên)** hiện tại xem tại [`README.md`](../README.md).

# 05. Thiết kế Cơ sở Dữ liệu, Sơ đồ ERD & Từ điển Dữ liệu MySQL

> **Hệ quản trị CSDL:** MySQL 8+ (`utf8mb4`)  
> **Tên Cơ sở dữ liệu:** `DevFlowAlmDb`  
> **Phương pháp triển khai:** Entity Framework Core 10 Code First + Data Annotations + Fluent API + Migrations  

---

## 1. Sơ đồ Thực thể Liên kết (ERD — 10 Bảng)

```mermaid
erDiagram
    Projects ||--o{ WorkItems : "chứa Backlog/Task"
    Projects ||--o{ Sprints : "có các chu kỳ"
    Projects ||--o{ ServerEnvironments : "vận hành trên"
    Projects ||--o{ ReleasePackages : "đóng gói"

    Developers ||--o{ WorkItems : "được giao (Assignee)"
    Developers ||--o{ SprintAllocations : "quỹ giờ Sprint"
    Developers ||--o{ WorkLogs : "ghi nhận giờ công"

    Sprints ||--o{ WorkItems : "lên kế hoạch"
    Sprints ||--o{ SprintAllocations : "phân bổ Capacity"

    WorkItems ||--o{ WorkItemHistories : "lưu vết trạng thái"
    WorkItems ||--o{ WorkLogs : "phát sinh giờ công"

    ReleasePackages ||--o{ WorkItems : "bao gồm hạng mục"
    ReleasePackages ||--o{ DeploymentRecords : "được triển khai"
    ReleasePackages ||--o{ ServerEnvironments : "đang chạy Live"
    ServerEnvironments ||--o{ DeploymentRecords : "lịch sử Deploy/Rollback"

    Projects {
        int ProjectId PK
        varchar ProjectCode UK
        varchar ProjectName
        varchar ClientName
        decimal TotalBudget
        decimal SpentBudget
        decimal PlannedHours
        decimal LoggedHours
        datetime StartDate
        datetime TargetEndDate
        int Status
    }

    Developers {
        int DeveloperId PK
        varchar EmployeeCode UK
        varchar FullName
        varchar Email
        int RoleTitle
        varchar SkillStack
        decimal HourlyRate
        decimal DefaultSprintCapacityHours
        bool IsActive
    }

    Sprints {
        int SprintId PK
        int ProjectId FK
        varchar SprintCode UK
        varchar SprintName
        varchar SprintGoal
        datetime StartDate
        datetime EndDate
        int Status
    }

    SprintAllocations {
        int SprintAllocationId PK
        int SprintId FK
        int DeveloperId FK
        decimal MaxCapacityHours
        decimal AllocatedHours
        decimal LoggedHours
    }

    WorkItems {
        int WorkItemId PK
        varchar ItemKey UK
        int ProjectId FK
        int SprintId FK
        int AssigneeId FK
        int ReleaseId FK
        varchar Title
        varchar Description
        int ItemType
        int Priority
        int StoryPoints
        decimal EstimatedHours
        decimal ActualHours
        int Status
        datetime CreatedAt
    }

    WorkItemHistories {
        int HistoryId PK
        int WorkItemId FK
        int OldStatus
        int NewStatus
        varchar ChangedBy
        varchar Note
        datetime ChangedAt
    }

    WorkLogs {
        int WorkLogId PK
        int WorkItemId FK
        int DeveloperId FK
        datetime WorkDate
        decimal HoursSpent
        decimal CostAmount
        varchar WorkNote
        bool IsApproved
    }

    ServerEnvironments {
        int EnvironmentId PK
        int ProjectId FK
        varchar EnvCode
        varchar EnvName
        int Tier
        varchar ServerUrl
        int CurrentReleaseId FK
        int HealthStatus
        datetime LastDeployedAt
    }

    ReleasePackages {
        int ReleaseId PK
        int ProjectId FK
        varchar VersionTag
        varchar ReleaseTitle
        varchar ReleaseNotes
        varchar BuildNumber
        int Status
        datetime CreatedAt
    }

    DeploymentRecords {
        int DeploymentId PK
        int ReleaseId FK
        int EnvironmentId FK
        int PreviousReleaseId FK
        int ActionType
        varchar DeployedBy
        int ResultStatus
        varchar DeploymentLog
        datetime DeployedAt
    }
```

---

## 2. Từ điển Dữ liệu Chi tiết (Data Dictionary)

### 2.1. Bảng `Projects` (Dự án phần mềm)
| Cột | Kiểu C# | Kiểu MySQL | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- | :--- |
| `ProjectId` | `int` | `int` | PK, Auto Increment | Khóa chính tự tăng |
| `ProjectCode` | `string` | `varchar(20)` | NOT NULL, UNIQUE | Mã dự án (VD: `PRJ-CLOUD`) |
| `ProjectName` | `string` | `varchar(150)` | NOT NULL | Tên dự án |
| `ClientName` | `string` | `varchar(120)` | NOT NULL | Tên khách hàng / đơn vị đặt hàng |
| `TotalBudget` | `decimal` | `decimal(18,2)` | NOT NULL | Tổng ngân sách phê duyệt (VNĐ) |
| `SpentBudget` | `decimal` | `decimal(18,2)` | NOT NULL | Chi phí nhân sự thực tế đã tiêu hao |
| `PlannedHours` | `decimal` | `decimal(10,2)` | NOT NULL | Tổng quỹ giờ dự kiến |
| `LoggedHours` | `decimal` | `decimal(10,2)` | NOT NULL | Tổng giờ thực tế đã ghi nhận |
| `StartDate` | `DateTime` | `datetime(6)` | NOT NULL | Ngày bắt đầu dự án |
| `TargetEndDate` | `DateTime` | `datetime(6)` | NOT NULL | Ngày dự kiến hoàn thành |
| `Status` | `ProjectStatus` | `int` | NOT NULL | `0:Planning`, `1:Active`, `2:OnHold`, `3:Completed` |

### 2.2. Bảng `Developers` (Nhân sự Kỹ thuật)
| Cột | Kiểu C# | Kiểu MySQL | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- | :--- |
| `DeveloperId` | `int` | `int` | PK, Auto Increment | Khóa chính |
| `EmployeeCode` | `string` | `varchar(20)` | NOT NULL, UNIQUE | Mã nhân viên (VD: `DEV-001`) |
| `FullName` | `string` | `varchar(100)` | NOT NULL | Họ tên lập trình viên |
| `Email` | `string` | `varchar(120)` | NOT NULL | Địa chỉ email công việc |
| `RoleTitle` | `DevRole` | `int` | NOT NULL | `0:Backend`, `1:Frontend`, `2:Fullstack`, `3:QA`, `4:DevOps`, `5:TechLead` |
| `SkillStack` | `string` | `varchar(200)` | NOT NULL | Danh sách công nghệ (VD: `C#, .NET 10, MySQL`) |
| `HourlyRate` | `decimal` | `decimal(18,2)` | NOT NULL | Đơn giá chi phí / giờ công (VNĐ) |
| `DefaultSprintCapacityHours` | `decimal` | `decimal(8,2)` | NOT NULL | Quỹ giờ tối đa mặc định trong 1 Sprint |
| `IsActive` | `bool` | `tinyint(1)` | NOT NULL | Trạng thái đang làm việc |

### 2.3. Bảng `Sprints` & `SprintAllocations`
- **`Sprints`:** `SprintId` (PK), `ProjectId` (FK → `Projects`), `SprintCode` (`varchar(30)`, UNIQUE), `SprintName` (`varchar(120)`), `SprintGoal` (`varchar(300)`), `StartDate`, `EndDate`, `Status` (`0:Planned`, `1:Active`, `2:Closed`).
- **`SprintAllocations`:** `SprintAllocationId` (PK), `SprintId` (FK → `Sprints`), `DeveloperId` (FK → `Developers`), `MaxCapacityHours` (`decimal(8,2)`), `AllocatedHours` (`decimal(8,2)`), `LoggedHours` (`decimal(8,2)`). **Unique Index kép:** `UX_SprintAllocations_Sprint_Dev(SprintId, DeveloperId)`.

### 2.4. Bảng `WorkItems` & `WorkItemHistories`
- **`WorkItems`:** `WorkItemId` (PK), `ItemKey` (`varchar(30)`, UNIQUE), `ProjectId` (FK → `Projects`), `SprintId` (Nullable FK → `Sprints`), `AssigneeId` (Nullable FK → `Developers`), `ReleaseId` (Nullable FK → `ReleasePackages`), `Title` (`varchar(200)`), `Description` (`varchar(1000)`), `ItemType` (`0:Feature`, `1:Bug`, `2:TechDebt`, `3:Hotfix`), `Priority` (`0:Low`..`3:Critical`), `StoryPoints` (`int`), `EstimatedHours` (`decimal(8,2)`), `ActualHours` (`decimal(8,2)`), `Status` (`0:Backlog`..`6:Released`), `CreatedAt` (`datetime(6)`).
- **`WorkItemHistories`:** `HistoryId` (PK), `WorkItemId` (FK → `WorkItems`), `OldStatus`, `NewStatus`, `ChangedBy` (`varchar(100)`), `Note` (`varchar(300)`), `ChangedAt` (`datetime(6)`).

### 2.5. Bảng `WorkLogs`
- **`WorkLogs`:** `WorkLogId` (PK), `WorkItemId` (FK → `WorkItems`), `DeveloperId` (FK → `Developers`), `WorkDate` (`datetime(6)`), `HoursSpent` (`decimal(6,2)`), `CostAmount` (`decimal(18,2)`), `WorkNote` (`varchar(300)`), `IsApproved` (`tinyint(1)`).

### 2.6. Bảng `ServerEnvironments`, `ReleasePackages` & `DeploymentRecords`
- **`ServerEnvironments`:** `EnvironmentId` (PK), `ProjectId` (FK → `Projects`), `EnvCode` (`varchar(30)`), `EnvName` (`varchar(100)`), `Tier` (`0:Dev`, `1:Staging`, `2:UAT`, `3:Prod`), `ServerUrl` (`varchar(200)`), `CurrentReleaseId` (Nullable FK → `ReleasePackages`), `HealthStatus` (`0:Healthy`..`3:RolledBack`), `LastDeployedAt` (Nullable). **Unique Index kép:** `(ProjectId, EnvCode)`.
- **`ReleasePackages`:** `ReleaseId` (PK), `ProjectId` (FK → `Projects`), `VersionTag` (`varchar(40)`), `ReleaseTitle` (`varchar(150)`), `ReleaseNotes` (`varchar(1000)`), `BuildNumber` (`varchar(50)`), `Status` (`0:Draft`..`4:RolledBack`), `CreatedAt`. **Unique Index kép:** `(ProjectId, VersionTag)`.
- **`DeploymentRecords`:** `DeploymentId` (PK), `ReleaseId` (FK → `ReleasePackages`), `EnvironmentId` (FK → `ServerEnvironments`), `PreviousReleaseId` (Nullable FK → `ReleasePackages`), `ActionType` (`0:Deploy`, `1:Rollback`), `DeployedBy` (`varchar(100)`), `ResultStatus` (`0:Success`, `1:Failed`), `DeploymentLog` (`varchar(1000)`), `DeployedAt`.

---

## 3. Chiến lược Khóa ngoại & Chống Xung đột Cascade trên MySQL

Trong InnoDB (MySQL), việc tạo nhiều đường `ON DELETE CASCADE` cùng trỏ tới một bảng (ví dụ `Projects` → `Sprints` → `WorkItems` và `Projects` → `WorkItems`, hoặc vòng giữa `ServerEnvironments` và `ReleasePackages`) dễ phát sinh lỗi ràng buộc tham chiếu. Vì vậy, `DevFlowDbContext.OnModelCreating` thiết lập đồng nhất `.OnDelete(DeleteBehavior.Restrict)` trên mọi quan hệ khóa ngoại, và tầng `BUS` chịu trách nhiệm kiểm soát chặt quy tắc xóa (chỉ xóa `WorkItem` khi đang là `Backlog` chưa có `WorkLog`, giữ nguyên lịch sử kiểm toán cho các thực thể đã đi vào vận hành).

---

## 4. Dữ liệu Mẫu Khởi tạo Tự động (`DevFlowDbInitializer`)

Khi ứng dụng khởi chạy lần đầu, `DevFlowDbInitializer.InitializeAsync()` tự động áp dụng Migration và nạp bộ dữ liệu mẫu sẵn sàng cho demo (kiểm tra chống trùng lặp khi chạy lại):
- **2 Dự án IT thực tế:** `PRJ-CLOUD` (*CloudGate Microservices & API Gateway*) và `PRJ-AIOPS` (*AIOps Log Anomaly Detection Platform*).
- **5 Nhân sự Kỹ thuật:** Nguyễn Minh Quân (TechLead), Trần Thị Lan Anh (BackendDev), Lê Hoàng Phúc (FrontendDev), Phạm Ngọc Hà (QAEngineer), Vũ Quốc Bảo (DevOpsEngineer).
- **6 Môi trường Server:** `DEV`, `STAGING`, `PRODUCTION` cho từng dự án.
- **2 Sprint cho `PRJ-CLOUD`:** `CLOUD-SP01` (`Closed`), `CLOUD-SP02` (`Active`) kèm bảng phân bổ Capacity (trong đó Trần Thị Lan Anh đang gánh `60h / 80h` để sẵn sàng test tình huống Capacity Guard Rollback ngay lập tức!).
- **10 WorkItems** đủ mọi trạng thái (`Backlog`, `Todo`, `InProgress`, `CodeReview`, `QAVerify`, `Done`, `Released`) + bản phát hành nền `v1.0.0` đang chạy Live trên `STAGING` và `PRODUCTION`.
