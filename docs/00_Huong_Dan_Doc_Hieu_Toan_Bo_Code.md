# 00 — Cẩm nang Đọc hiểu Toàn bộ Mã nguồn DevFlow ALM Lite

Tài liệu này giúp **tất cả 4 thành viên (kể cả người mới học C# / WinForms)** đọc hiểu nhanh toàn bộ luồng code của **DevFlow ALM Lite v2** (6 bảng, 4 tab phẳng, 4 Service độc lập) và tra luồng trực tiếp trên Visual Studio bằng **`F12`** / **`Ctrl+F12`**.

> Muốn xem tài liệu & mã nguồn bản đầy đủ 10 bảng cũ: `git checkout v1-full`.

---

## 1. Bản đồ Dự án (4 Tầng + 1 Verifier)

```text
DevFlowALM/
├── DevFlowALM.Entities/   # 6 Entity (Project, Developer, Sprint, WorkItem, WorkLog, Release) + Enums + DTOs
├── DevFlowALM.DAL/        # DevFlowDbContext, Migration InitialLiteSchema, 6 Repos, UnitOfWorkFactory, Seeder
├── DevFlowALM.BUS/        # 4 Service độc lập (1 file/thành viên), Validate & Transaction ACID
├── DevFlowALM.GUI/        # Program.cs (DI), MainForm + 4 UserControl phẳng (*.Designer.cs chuẩn VS)
└── DevFlowALM.Verifier/   # Kiểm thử tự động 7/7 test cases trên MySQL thật
```

**Luật vàng 3 tầng:** `GUI` **chỉ** gọi `BUS` qua interface (`IProjectBacklogService`, `ISprintTeamService`, `ITaskBoardService`, `IReleaseReportService`). `GUI` **không** tham chiếu `DevFlowALM.DAL` hay `EntityFrameworkCore`.

---

## 2. Luồng Khởi động Khi Nhấn F5

1. `DevFlowALM.GUI/Program.cs`:
   - Đọc chuỗi kết nối `DevFlowAlmConnection` (ưu tiên `App.config` nếu đã điền mật khẩu → biến môi trường `DEVFLOW_MYSQL_CONN` → `App.local.config`).
   - Đăng ký Dependency Injection (DI): `services.AddDevFlowApplication(connStr)` + 4 `UserControl` + `MainForm`.
   - Gọi `IProjectBacklogService.InitializeSystemAsync()` → tự chạy `Database.MigrateAsync()` (tạo 6 bảng nếu chưa có) và `DevFlowDbInitializer` (chỉ seed khi `Projects` còn trống).
   - Mở `MainForm`.
2. `MainForm.cs`:
   - Nhận 2 Service + 4 `UserControl` qua **Constructor DI**.
   - Sự kiện `MainForm_Load` gọi `LoadProjectsAsync()` nạp combobox chọn dự án trên header và gọi `RefreshAllAsync()` để tải dữ liệu cả 4 tab.
   - Khi bấm nút, đổi combobox dự án hoặc chuyển tab, `MainForm` chỉ làm nhiệm vụ điều phối tải lại thanh ngân sách header và tab hiện tại.

---

## 3. Cách Tra Luồng Bằng F12 / Ctrl+F12 (Mỗi Thành viên 1 Đường Thẳng)

| Thành viên | Mở `[Design]` → Nháy đúp nút | Nhảy `F12` vào Service (`BUS`) | Nhảy `F12` vào Repo (`DAL`) |
| :--- | :--- | :--- | :--- |
| **TV1** | `UcProjectBacklog.cs` → `BtnPrjSave_Click` | `ProjectBacklogService.CreateProjectAsync` / `UpdateProjectAsync` | `ProjectRepository`, `WorkItemRepository` |
| **TV2** | `UcSprintTeam.cs` → `BtnSprintClose_Click` | `SprintTeamService.CloseSprintAndRolloverAsync` | `SprintRepository`, `WorkItemRepository` |
| **TV3** | `UcTaskBoard.cs` → `BtnAssign_Click` / `BtnLogWork_Click` | `TaskBoardService.AssignTasksToSprintAsync` / `LogWorkAsync` | `WorkItemRepository`, `WorkLogRepository`, `ProjectRepository` |
| **TV4** | `UcReleaseReport.cs` → `BtnPack_Click` / `BtnRollback_Click` | `ReleaseReportService.CreateReleaseAsync` / `RollbackReleaseAsync` | `ReleaseRepository`, `WorkItemRepository` |

Mọi sự kiện (`Click`, `SelectionChanged`, `SelectedIndexChanged`, `ValueChanged`, `Load`, `FormClosing`) đều được gắn thẳng bằng tên hàm trong `*.Designer.cs` — **không có `WireEvents()` hay lambda ẩn**.

---

## 4. Từ khóa C# Cốt lõi Hay Gặp Trong Code

| Ký hiệu | Ý nghĩa ngắn gọn | Ví dụ trong project |
| :--- | :--- | :--- |
| `async Task<T>` + `await` | Gọi MySQL bất đồng bộ để giao diện WinForms không bị đơ | `await _service.GetProjectsAsync()` |
| `await using var uow = _uowFactory.Create();` | Tạo 1 `IServiceScope` + `DbContext` riêng cho thao tác hiện tại rồi tự giải phóng | Mọi method trong 4 Service |
| `BeginTransactionAsync` / `Commit` / `Rollback` | Hoặc ghi hết tất cả bảng cùng lúc, hoặc lỗi 1 bước thì hoàn tác toàn bộ | Tx #1, #2, #3a, #3b, #4a, #4b |
| `?.` / `??` | Kiểm tra null ngắn gọn (`?.`: nếu null thì dừng; `??`: nếu null thì dùng giá trị sau) | `w.Sprint?.SprintCode ?? "(Backlog)"` |
| `is not ProjectDto p` | Kiểm tra đúng kiểu và gán biến `p` ngay trong 1 dòng | `DgvProjects_SelectionChanged` |
| `decimal` (hậu tố `m`) | Kiểu số chính xác cho tiền tệ & giờ công, tránh sai số của `double` | `TotalBudget = 120_000_000m` |
| `track: true` | Cho EF Core theo dõi entity để `SaveChangesAsync()` tự sinh lệnh `UPDATE` | `uow.WorkItems.GetByIdAsync(id, track: true)` |
| `LINQ` (`Where`, `Sum`, `FirstOrDefault`, `Any`) | Truy vấn C#/SQL ngay trên EF Core | `uow.WorkItems.GetFilteredAsync(...)` |

---

## 5. Theo Dấu 1 Cú Click Xuyên Suốt 4 Tầng (Ví dụ TV3: Chấm công Worklog)

1. **GUI (`UcTaskBoard.cs` → `BtnLogWork_Click`):** Lấy dòng công việc đang chọn trên `dgvTasks`, `cboDev`, `dtpWorkDate`, `numHours`, `txtNote`, rồi gọi `_taskService.LogWorkAsync(...)` qua `UiTheme.RunAsync(...)` (tự khóa nút, hiện con trỏ chờ, bắt lỗi hiện `MessageBox`).
2. **BUS (`TaskBoardService.LogWorkAsync`):**
   - Kiểm tra giờ `0.5..16h`, ngày không ở tương lai.
   - Mở `await uow.BeginTransactionAsync()`.
   - **Bảng 1 (`WorkLogs`):** Thêm dòng Worklog với `CostAmount = Math.Round(hours * dev.HourlyRate, 2)`.
   - **Bảng 2 (`WorkItems`):** Cộng `item.ActualHours += hours`; nếu đang `Todo` tự đổi sang `InProgress`.
   - **Bảng 3 (`Projects`):** Cộng `project.SpentBudget += cost`.
   - Gọi `SaveChangesAsync()`. Nếu `SpentBudget > TotalBudget` → ném `InvalidOperationException` → rơi vào `catch` gọi **`RollbackTransactionAsync()`** (cả 3 bảng giữ nguyên như chưa từng bấm!).
   - Hợp lệ → gọi `CommitTransactionAsync()` và trả `WorkLogDto` về GUI.
3. **DAL (`WorkLogRepository` / `WorkItemRepository` / `ProjectRepository`):** Thực thi `AddAsync` & `SaveChangesAsync` qua EF Core xuống MySQL.
4. **GUI:** Hiện `MessageBox` thành công, xóa `txtNote`, tải lại bảng và gọi `OnDataChangedAsync` để cập nhật thanh ngân sách trên Header của `MainForm`.
