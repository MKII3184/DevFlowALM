> **Lưu ý:** Tài liệu này mô tả bản đầy đủ **v1-full (10 bảng)** — xem mã nguồn cũ bằng `git checkout v1-full`. Bản **Lite v2 (6 bảng / 4 tab / 4 thành viên)** hiện tại xem tại [`README.md`](../README.md).

# 04. Đặc tả Kiến trúc Kỹ thuật: Three-Layer, Dependency Injection, Async/Await & Transaction

---

## 1. Kiến trúc Phân lớp Nghiêm ngặt (Strict Three-Layer Architecture)

Solution **DevFlowALM** được chia thành **4 Project sản phẩm** (+ 1 Project kiểm thử tự động `DevFlowALM.Verifier`), đảm bảo quy tắc phụ thuộc một chiều ở ngay cấp độ biên dịch (`.csproj`):

```mermaid
flowchart LR
    subgraph GUI["Tầng Trình diễn (DevFlowALM.GUI)"]
        MainForm["MainForm (Shell)"]
        UC1["UcProjectAndBacklog (TV1)"]
        UC2["UcSprintAndKanban (TV2)"]
        UC3["UcReleaseAndCosting (TV3: Worklog | TV4: Release)"]
        UC0["UcDashboardOverview (TV3)"]
    end

    subgraph BUS["Tầng Nghiệp vụ (DevFlowALM.BUS)"]
        S1["IProjectBacklogService"]
        S2["ISprintExecutionService"]
        S3["IReleaseCostingService"]
    end

    subgraph DAL["Tầng Truy cập Dữ liệu (DevFlowALM.DAL)"]
        UOWF["IUnitOfWorkFactory (IServiceScopeFactory)"]
        UOW["IUnitOfWork (Scoped)"]
        R1["IProjectRepository / IDeveloperRepository"]
        R2["IWorkItemRepository / ISprintRepository"]
        R3["IWorkLogRepository / IReleaseRepository"]
        CTX["DevFlowDbContext (EF Core Code First)"]
    end

    subgraph ENT["Tầng Thực thể & DTO (DevFlowALM.Entities)"]
        MOD["10 Domain Entities + Enums + Display DTOs"]
    end

    DB[("MySQL 8+\nDevFlowAlmDb")]

    GUI --> BUS
    BUS --> DAL
    GUI -.-> ENT
    BUS -.-> ENT
    DAL -.-> ENT
    UOWF --> UOW
    UOW --> R1
    UOW --> R2
    UOW --> R3
    R1 --> CTX
    R2 --> CTX
    R3 --> CTX
    CTX --> DB
```

### Nguyên tắc tách biệt bắt buộc:
- **`DevFlowALM.GUI`** **KHÔNG** tham chiếu `DevFlowALM.DAL` và **KHÔNG** cài đặt `Microsoft.EntityFrameworkCore`. Giao diện hoàn toàn không thể khởi tạo `DbContext` hay gọi `DbSet`/`SaveChanges`.
- **`DevFlowALM.DAL`** **KHÔNG** tham chiếu `System.Windows.Forms`. Chỉ chứa `DevFlowDbContext`, Migrations, Seed Data, các LINQ Async Repository và `UnitOfWork`.
- **`DevFlowALM.BUS`** chỉ tương tác với CSDL thông qua `IUnitOfWorkFactory` / `IUnitOfWork` được tiêm qua Constructor; toàn bộ quy tắc nghiệp vụ (`BR-01`..`BR-12`) và biên giới Transaction được đặt tại đây.

---

## 2. Thiết kế Dependency Injection (DI) & Vòng đời `DbContext` trên WinForms

### 2.1. Bài toán kỹ thuật trong WinForms + EF Core Async
Khác với ASP.NET Core (mỗi HTTP Request tự tạo 1 DI Scope), ứng dụng WinForms có `MainForm` sống suốt hàng giờ. Nếu tiêm trực tiếp một `DbContext` `Singleton` hoặc 1 `Scoped` `DbContext` duy nhất vào `MainForm`:
1. Khi hai thao tác `async` chạy gần nhau → EF Core ném lỗi `InvalidOperationException: A second operation was started on this context instance before a previous operation completed`.
2. Khi một Transaction ném lỗi và `RollbackAsync()` → MySQL đã hoàn tác nhưng `ChangeTracker` của `DbContext` dài hạn vẫn giữ các Entity lỗi ở trạng thái `Added`/`Modified`, gây hỏng các lần lưu sau.

### 2.2. Giải pháp chuẩn Enterprise: `IServiceScopeFactory` + `IUnitOfWorkFactory`
Trong `Program.cs`, chuỗi kết nối đọc từ `App.config` (`ConfigurationManager.ConnectionStrings["DevFlowAlmConnection"]`) và cấu hình DI Container (`Microsoft.Extensions.DependencyInjection`):

| Thành phần | Service Lifetime | Vai trò & Lý do |
| :--- | :---: | :--- |
| `DevFlowDbContext` | `Scoped` | Mỗi phiên làm việc (`IUnitOfWork`) sở hữu 1 kết nối và 1 `ChangeTracker` sạch độc lập. |
| `IProjectRepository` .. `IReleaseRepository` | `Scoped` | Nhận chung 1 `DevFlowDbContext` trong cùng 1 Scope để chia sẻ chung `IDbContextTransaction`. |
| `IUnitOfWork` (`UnitOfWork`) | `Scoped` | Gom 6 Repository + cung cấp `BeginTransactionAsync()`, `CommitTransactionAsync()`, `RollbackTransactionAsync()`, `SaveChangesAsync()`. |
| `IUnitOfWorkFactory` (`UnitOfWorkFactory`) | `Singleton` | Bọc `IServiceScopeFactory`; mỗi lần gọi `_uowFactory.Create()` sẽ mở 1 DI Scope mới và trả về `IUnitOfWork` kèm cơ chế tự hủy (`IAsyncDisposable`). |
| `IProjectBacklogService`, `ISprintExecutionService`, `IReleaseCostingService` | `Transient` | Nhận `IUnitOfWorkFactory` qua Constructor Injection; không lưu trạng thái DB giữa các lần gọi. |
| `UcDashboardOverview`, `UcProjectAndBacklog`, `UcSprintAndKanban`, `UcReleaseAndCosting`, `MainForm` | `Transient` | Toàn bộ màn hình được khởi tạo bởi DI Container, tiêm các Interface `I...Service` qua Constructor (không `new` cứng!). |

---

## 3. Chuẩn Lập trình Bất đồng bộ (`async`/`await`)

1. **DAL:** Mọi truy vấn LINQ sử dụng phương thức bất đồng bộ của EF Core: `ToListAsync()`, `FirstOrDefaultAsync()`, `AnyAsync()`, `AddAsync()`, `SaveChangesAsync()`, `BeginTransactionAsync()`. Các truy vấn đọc danh sách gắn `.AsNoTracking()` để tối ưu bộ nhớ.
2. **BUS:** Mọi phương thức trả về `Task` hoặc `Task<T>`, kết hợp `await using var uow = _uowFactory.Create();` đảm bảo giải phóng kết nối MySQL ngay khi hoàn thành hoặc phát sinh ngoại lệ.
3. **GUI:** Các sự kiện WinForms (`Load`, `Click`, `SelectedIndexChanged`) dùng `async void` bọc trong `try / catch / finally` kèm vô hiệu hóa tạm thời nút thao tác và hiển thị `Cursors.WaitCursor`.

---

## 4. Đặc tả Luồng Sequence cho Các Transaction Đa bảng Cốt lõi

### 4.1. Transaction #2: Phân bổ Backlog vào Sprint & Chốt chặn Capacity Guard (TV2)

```mermaid
sequenceDiagram
    actor SM as Scrum Master
    participant UI as UcSprintAndKanban (GUI)
    participant BUS as SprintExecutionService (BUS)
    participant UOW as UnitOfWork (DAL)
    participant DB as MySQL (DevFlowAlmDb)

    SM->>UI: Chọn Sprint, Dev, tick nhiều Backlog & bấm Phân bổ
    UI->>BUS: await AssignBacklogItemsToSprintAsync(sprintId, devId, itemIds, actor)
    BUS->>UOW: await using var uow = _uowFactory.Create()
    BUS->>UOW: await uow.BeginTransactionAsync()
    UOW->>DB: START TRANSACTION

    BUS->>UOW: Lấy Sprint, Developer, SprintAllocation & danh sách WorkItem
    UOW->>DB: SELECT (LINQ Async)
    DB-->>UOW: Dữ liệu hiện tại

    BUS->>BUS: Tính newAllocated = AllocatedHours + Sum(EstimatedHours)
    alt newAllocated > MaxCapacityHours (Vi phạm BR-05)
        BUS->>UOW: await uow.RollbackTransactionAsync()
        UOW->>DB: ROLLBACK
        BUS-->>UI: throw InvalidOperationException("Vượt quá tải Capacity!")
        UI-->>SM: MessageBox Cảnh báo (Dữ liệu MySQL nguyên vẹn 100%)
    else Hợp lệ (<= 100% Capacity)
        BUS->>UOW: Cập nhật SprintAllocation.AllocatedHours
        BUS->>UOW: Cập nhật WorkItems (SprintId, AssigneeId, Status = Todo)
        BUS->>UOW: Thêm WorkItemHistories (Backlog -> Todo)
        BUS->>UOW: await uow.SaveChangesAsync()
        UOW->>DB: UPDATE SprintAllocations, UPDATE WorkItems, INSERT WorkItemHistories
        BUS->>UOW: await uow.CommitTransactionAsync()
        UOW->>DB: COMMIT
        BUS-->>UI: Hoàn tất
        UI-->>SM: Cập nhật ProgressBar Capacity & Thông báo thành công
    end
```

### 4.2. Transaction #4: Ghi nhận Worklog & Khấu trừ Ngân sách Dự án 5 bảng (TV3)

```mermaid
sequenceDiagram
    actor DEV as Developer
    participant UI as UcReleaseAndCosting (GUI)
    participant BUS as ReleaseCostingService (BUS)
    participant UOW as UnitOfWork (DAL)
    participant DB as MySQL (DevFlowAlmDb)

    DEV->>UI: Nhập giờ công (HoursSpent) & bấm Lưu Worklog
    UI->>BUS: await LogWorkAndBurnBudgetAsync(workItemId, devId, date, hours, note)
    BUS->>UOW: BeginTransactionAsync()
    UOW->>DB: START TRANSACTION
    BUS->>UOW: Truy vấn WorkItem, Developer, Project, SprintAllocation
    BUS->>BUS: Tính CostAmount = HoursSpent * Developer.HourlyRate
    alt Project.SpentBudget + CostAmount > Project.TotalBudget (Vi phạm BR-08)
        BUS->>UOW: RollbackTransactionAsync()
        UOW->>DB: ROLLBACK
        BUS-->>UI: throw InvalidOperationException("Vượt ngân sách dự án!")
    else Trong hạn mức ngân sách
        BUS->>UOW: INSERT WorkLogs
        BUS->>UOW: UPDATE WorkItems (ActualHours += hours, Todo -> InProgress nếu cần)
        BUS->>UOW: INSERT WorkItemHistories (nếu có đổi trạng thái)
        BUS->>UOW: UPDATE SprintAllocations (LoggedHours += hours)
        BUS->>UOW: UPDATE Projects (LoggedHours += hours, SpentBudget += CostAmount)
        BUS->>UOW: SaveChangesAsync() & CommitTransactionAsync()
        UOW->>DB: COMMIT
        BUS-->>UI: Trả về WorkLogDto
        UI-->>DEV: Cập nhật lưới Worklog & Thanh Ngân sách trên Header
    end
```

### 4.3. Transaction #5b & #5c: Deploy Quality Gate & Rollback Khẩn cấp (TV4)

```mermaid
sequenceDiagram
    actor OPS as DevOps Engineer
    participant UI as UcReleaseAndCosting (GUI)
    participant BUS as ReleaseCostingService (BUS)
    participant UOW as UnitOfWork (DAL)
    participant DB as MySQL (DevFlowAlmDb)

    Note over OPS,DB: Luồng 1: Deploy Release lên PRODUCTION (Quality Gate BR-11)
    OPS->>UI: Chọn Release v1.1.0 -> Bấm nút Deploy trên thẻ Server PRODUCTION
    UI->>BUS: await DeployReleaseAsync(releaseId, prodEnvId, operator, hotfixBypass)
    BUS->>UOW: BeginTransactionAsync()
    BUS->>UOW: Kiểm tra lịch sử Deploy thành công trên STAGING
    alt Chưa deploy STAGING và không phải Hotfix Bypass
        BUS->>UOW: RollbackTransactionAsync()
        BUS-->>UI: throw InvalidOperationException("Bắt buộc kiểm thử trên STAGING trước!")
    else Đạt Quality Gate
        BUS->>UOW: INSERT DeploymentRecords (PreviousReleaseId = env.CurrentReleaseId)
        BUS->>UOW: UPDATE ServerEnvironments (CurrentReleaseId = releaseId, Health = Healthy)
        BUS->>UOW: UPDATE ReleasePackages (Status = ProductionLive, bản cũ = Deprecated)
        BUS->>UOW: SaveChangesAsync() & CommitTransactionAsync()
        BUS-->>UI: Thành công
    end

    Note over OPS,DB: Luồng 2: Rollback Khẩn cấp khi Production gặp sự cố (BR-12)
    OPS->>UI: Bấm nút Rollback trên thẻ Server PRODUCTION
    UI->>BUS: await RollbackEnvironmentAsync(prodEnvId, operator, reason)
    BUS->>UOW: BeginTransactionAsync()
    BUS->>UOW: Tìm PreviousReleaseId gần nhất của Environment
    BUS->>UOW: UPDATE ServerEnvironments (CurrentReleaseId = PreviousReleaseId, Health = RolledBack)
    BUS->>UOW: UPDATE ReleasePackages (Bản lỗi -> RolledBack, Bản cũ -> ProductionLive)
    BUS->>UOW: UPDATE WorkItems của bản lỗi (Released -> QAVerify) + INSERT WorkItemHistories
    BUS->>UOW: INSERT DeploymentRecords (ActionType = Rollback)
    BUS->>UOW: SaveChangesAsync() & CommitTransactionAsync()
    BUS-->>UI: Rollback hoàn tất -> Cập nhật thẻ Server & Badge PROD
```
