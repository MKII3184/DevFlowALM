# 04 — Kiến trúc Kỹ thuật: 3-Layer, DI, Async & ACID Transactions (Lite v2)

## 1. Kiến trúc 3 Tầng Nghiêm ngặt

```mermaid
flowchart LR
    GUI["DevFlowALM.GUI\nMainForm + 4 UserControls\n(KHÔNG ref DAL / EF Core)"]
    BUS["DevFlowALM.BUS\n4 Services độc lập\n(TV1..TV4)"]
    DAL["DevFlowALM.DAL\nUnitOfWorkFactory + 6 Repos\nDevFlowDbContext"]
    ENT["DevFlowALM.Entities\n6 Entities + Enums + DTOs"]
    DB[("MySQL 8.0+\nDevFlowAlmDb\n(6 Bảng)")]

    GUI -->|"Constructor DI\n(IService Interfaces)"| BUS
    BUS -->|"IUnitOfWorkFactory"| DAL
    DAL -->|"EF Core Code First\nLINQ Async"| DB
    GUI -.-> ENT
    BUS -.-> ENT
    DAL -.-> ENT
```

- `DevFlowALM.GUI.csproj` chỉ tham chiếu `DevFlowALM.BUS` và `DevFlowALM.Entities`.
- `DevFlowALM.BUS.csproj` chỉ tham chiếu `DevFlowALM.DAL` và `DevFlowALM.Entities`.
- `DevFlowALM.DAL.csproj` chỉ tham chiếu `DevFlowALM.Entities`.

---

## 2. Dependency Injection (DI)
- **Composition Root:** `DevFlowALM.GUI/Program.cs` (và `DevFlowALM.Verifier/Program.cs`).
- Gọi `services.AddDevFlowApplication(connStr)` trong `BusServiceCollectionExtensions` (tự gọi tiếp `AddDevFlowDal(connStr)`):
  - `DbContext` (`DevFlowDbContext`) đăng ký theo scope.
  - 6 Repository + `IUnitOfWork` đăng ký theo scope.
  - `IUnitOfWorkFactory` đăng ký `Singleton` để sinh `IServiceScope` mới cho từng tác vụ.
  - 4 Service (`IProjectBacklogService`, `ISprintTeamService`, `ITaskBoardService`, `IReleaseReportService`) đăng ký `Transient`.
- `MainForm` và cả 4 `UserControl` đều dùng `[ActivatorUtilitiesConstructor]` để nhận Service qua **Constructor Injection**, đồng thời giữ constructor không tham số để **Visual Studio WinForms Designer** mở kéo thả bình thường.

---

## 3. Bất đồng bộ Toàn trình (`async` / `await`) & Cô lập `DbContext`
Trên WinForms, dùng chung 1 `DbContext` dễ gây lỗi *concurrent operation* khi chuyển tab hoặc gọi async liên tiếp. Vì vậy mọi method trong `BUS` đều mở scope riêng:

```csharp
await using var uow = _uowFactory.Create();
```

Khi kết thúc khối `await using`, cả `DbContext` lẫn `IServiceScope` được giải phóng gọn gàng. Ở tầng `GUI`, `UiTheme.RunAsync(...)` đảm bảo khóa nút đang bấm, hiển thị `Cursors.WaitCursor`, bắt lỗi nghiệp vụ bằng `MessageBox` và khôi phục nút trong `finally`.

---

## 4. Tổng hợp 6 Giao dịch ACID Đa bảng

| Mã Tx | Phụ trách | Method (`BUS`) | Bảng tác động | Điều kiện Rollback |
| :--- | :--- | :--- | :--- | :--- |
| **Tx #1** | TV1 | `ProjectBacklogService.CreateProjectAsync` | `Projects` + `WorkItems` (tùy chọn) | Trùng `ProjectCode` hoặc lỗi ghi việc mẫu |
| **Tx #2** | TV2 | `SprintTeamService.CloseSprintAndRolloverAsync` | `Sprints` + `WorkItems` | Sprint không ở `Active` hoặc lỗi khi trả việc về `Backlog` |
| **Tx #3a** | TV3 | `TaskBoardService.AssignTasksToSprintAsync` | `WorkItems` (nhiều dòng) | Vượt `CapacityHours` → hoàn tác **toàn bộ lô** về `Backlog` |
| **Tx #3b** | TV3 | `TaskBoardService.LogWorkAsync` | `WorkLogs` + `WorkItems` + `Projects` | Vượt `TotalBudget` → hoàn tác cả 3 bảng |
| **Tx #4a** | TV4 | `ReleaseReportService.CreateReleaseAsync` | `Releases` + `WorkItems` | Trùng `VersionTag`, việc chưa `Done` hoặc đã đóng gói |
| **Tx #4b** | TV4 | `ReleaseReportService.RollbackReleaseAsync` | `Releases` + `WorkItems` | Bản không ở `Production` hoặc lỗi mở lại việc về `InProgress` |

**Cấu trúc chuẩn:**
```csharp
await using var uow = _uowFactory.Create();
await uow.BeginTransactionAsync();
try
{
    // ... kiểm tra & SaveChangesAsync() ...
    await uow.CommitTransactionAsync();
}
catch
{
    await uow.RollbackTransactionAsync();
    throw;
}
```
