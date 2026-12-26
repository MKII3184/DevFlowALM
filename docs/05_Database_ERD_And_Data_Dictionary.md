# 05 — Sơ đồ ERD & Từ điển Dữ liệu MySQL (`DevFlowAlmDb` — 6 Bảng)

Migration hiện tại: **`InitialLiteSchema`** (EF Core Code First). Toàn bộ khóa ngoại dùng **`DeleteBehavior.Restrict`** để chống xóa nhầm dây chuyền.

---

## 1. Sơ đồ Quan hệ Thực thể (ERD)

```mermaid
erDiagram
    Projects ||--o{ Sprints : "has"
    Projects ||--o{ WorkItems : "has"
    Projects ||--o{ Releases : "has"
    Sprints ||--o{ WorkItems : "contains"
    Developers ||--o{ WorkItems : "assigned"
    Releases ||--o{ WorkItems : "packages"
    WorkItems ||--o{ WorkLogs : "logs"
    Developers ||--o{ WorkLogs : "records"

    Projects {
        int ProjectId PK
        string ProjectCode UK
        string ProjectName
        string ClientName
        decimal TotalBudget
        decimal SpentBudget
        int Status
    }
    Developers {
        int DeveloperId PK
        string EmployeeCode UK
        string FullName
        int RoleTitle
        decimal HourlyRate
        decimal CapacityHours
        bool IsActive
    }
    Sprints {
        int SprintId PK
        int ProjectId FK
        string SprintCode UK
        string SprintName
        datetime StartDate
        datetime EndDate
        int Status
    }
    WorkItems {
        int WorkItemId PK
        int ProjectId FK
        int SprintId FK "nullable"
        int AssigneeId FK "nullable"
        int ReleaseId FK "nullable"
        string ItemKey UK
        string Title
        int ItemType
        int Priority
        decimal EstimatedHours
        decimal ActualHours
        int Status
    }
    WorkLogs {
        int WorkLogId PK
        int WorkItemId FK
        int DeveloperId FK
        datetime WorkDate
        decimal HoursSpent
        decimal CostAmount
        string Note
    }
    Releases {
        int ReleaseId PK
        int ProjectId FK
        string VersionTag UK
        string Title
        string ReleaseNotes
        int Status
        datetime CreatedAt
        datetime DeployedAt "nullable"
    }
```

---

## 2. Unique Indexes & Ràng buộc
- `Projects.ProjectCode` (Unique)
- `Developers.EmployeeCode` (Unique)
- `Sprints.SprintCode` (Unique)
- `WorkItems.ItemKey` (Unique)
- `Releases.(ProjectId, VersionTag)` (Composite Unique)
- Mọi tiền tệ (`TotalBudget`, `SpentBudget`, `HourlyRate`, `CostAmount`) và giờ công (`CapacityHours`, `EstimatedHours`, `ActualHours`, `HoursSpent`) dùng `decimal` — tuyệt đối không dùng `float`/`double`.

---

## 3. Các Enum (`DevFlowALM.Entities/Enums/AlmEnums.cs`)

| Enum | Giá trị |
| :--- | :--- |
| `ProjectStatus` | `Active (0)`, `Completed (1)`, `OnHold (2)` |
| `DevRole` | `TechLead (0)`, `BackendDev (1)`, `FrontendDev (2)`, `QAEngineer (3)`, `DevOps (4)` |
| `WorkItemType` | `Feature (0)`, `Bug (1)` |
| `PriorityLevel` | `Low (0)`, `Medium (1)`, `High (2)`, `Critical (3)` |
| `WorkItemStatus` | `Backlog (0)`, `Todo (1)`, `InProgress (2)`, `Done (3)`, `Released (4)` |
| `SprintStatus` | `Planned (0)`, `Active (1)`, `Closed (2)` |
| `ReleaseStatus` | `Draft (0)`, `Staging (1)`, `Production (2)`, `RolledBack (3)` |

---

## 4. Dữ liệu Mẫu Tự động (`DevFlowDbInitializer`)
Chỉ chạy **1 lần** khi bảng `Projects` còn trống (idempotent):
- **2 dự án:** `PRJ-CLOUD` (`120.000.000đ`, đã chi `7.500.000đ`) và `PRJ-SHOP` (`80.000.000đ`, đã chi `0đ`).
- **4 developer:** `DEV-01` (`300k/h`, `60h`), `DEV-02` (`250k/h`, `40h`), `DEV-03` (`200k/h`, `50h`), `DEV-04` (`200k/h`, `40h`).
- **2 sprint** của `PRJ-CLOUD`: `CLD-SP01` (`Active`), `CLD-SP02` (`Planned`).
- **1 release:** `v1.0.0` (`Production`, chứa `CLD-01`).
- **7 work item:** `CLD-01` (`Released`), `CLD-02` (`Done`), `CLD-03` (`Todo`), `CLD-04` (`InProgress`), `CLD-05`/`CLD-06`/`SHP-01` (`Backlog`).
- **2 worklog:** `15h × 300k = 4.500.000đ` (`CLD-01`) + `12h × 250k = 3.000.000đ` (`CLD-02`) = khớp chính xác `SpentBudget = 7.500.000đ`.
