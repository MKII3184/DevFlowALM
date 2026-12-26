> **Lưu ý:** Tài liệu này mô tả bản đầy đủ **v1-full (10 bảng)** — xem mã nguồn cũ bằng `git checkout v1-full`. Bản **Lite v2 (6 bảng / 4 tab / 4 thành viên)** hiện tại xem tại [`README.md`](../README.md).

# 06. Kịch bản Kiểm thử (Test Plan) & Cẩm nang Bảo vệ Vấn đáp 1-1 cho 4 Thành viên

---

## 1. Danh mục Test Cases Nghiệp vụ & Kiểm thử Transaction (Tự động hóa trong `DevFlowALM.Verifier`)

| Mã TC | Phân hệ | Kịch bản kiểm thử | Kết quả kỳ vọng |
| :---: | :---: | :--- | :--- |
| **TC-01** | Hệ thống | Chạy `InitializeSystemAsync()` 2 lần liên tiếp | Migration áp dụng thành công, đúng 2 Project mẫu & 5 Developer, **không nhân đôi** dữ liệu. |
| **TC-02** | TV1 | Tạo dự án mới `PRJ-TEST-AUTO` với tùy chọn Bootstrap | 1 Transaction sinh đồng bộ: 1 `Project` + 3 `ServerEnvironments` (`DEV/STAGING/PROD`) + 2 `WorkItem` khởi tạo + 2 `WorkItemHistory`. |
| **TC-03** | TV1 | Lọc Product Backlog bằng LINQ (theo `ItemType = Bug`, `BacklogOnly = true`, từ khóa) | Trả về chính xác tập bản ghi khớp mọi điều kiện lọc. |
| **TC-04** | TV2 | **Negative Transaction (Capacity Guard Rollback):** Gán 2 Task (tổng `30h`) cho Dev đang còn trống `20h` | Ném `InvalidOperationException` báo vượt Capacity; kiểm tra trực tiếp MySQL thấy `AllocatedHours` **không đổi** và **0/2 Task** bị gán vào Sprint. |
| **TC-05** | TV2 | **Positive Transaction:** Gán 1 Task (`16h`) cho Dev còn trống `20h` | `Commit` thành công: `AllocatedHours` tăng thêm `16h`, `WorkItem.Status = Todo`, sinh bản ghi `WorkItemHistory`. |
| **TC-06** | TV2 | Chuyển trạng thái Kanban sai quy trình (VD: nhảy cóc `Todo → Done` trực tiếp) | BUS từ chối theo State Machine, không cập nhật CSDL. |
| **TC-07** | TV2 | **Sprint Close & Rollover Transaction:** Đóng Sprint `Active` có 1 Task `Done` và 1 Task `InProgress`, chọn Rollover sang Sprint kế tiếp | Sprint cũ sang `Closed`; Task `Done` ở lại Sprint cũ; Task `InProgress` tự động chuyển `SprintId` sang Sprint mới và cộng `AllocatedHours` tại Sprint mới + ghi `WorkItemHistory`. |
| **TC-08** | TV3 | **Negative Transaction (Budget Ceiling):** Ghi Worklog có `Hours × HourlyRate` vượt `TotalBudget` còn lại | Ném `InvalidOperationException` vượt ngân sách & `Rollback`; `SpentBudget` và bảng `WorkLogs` không bị thay đổi. |
| **TC-09** | TV3 | **Positive Transaction (Worklog 5 bảng):** Ghi `5h` cho Dev giá `250.000/h` trên Task đang `Todo` | Lưu `WorkLog` (`1.250.000` VNĐ), `WorkItem.ActualHours += 5`, tự chuyển Task `Todo → InProgress`, `SprintAllocation.LoggedHours += 5`, `Project.SpentBudget += 1.250.000`. |
| **TC-10** | TV4 | **Release Packaging + Quality Gate Block:** Đóng gói Task `Done` thành `v2.0.0`, thử Deploy thẳng lên `PRODUCTION` khi chưa qua `STAGING` | Đóng gói thành công (`Status = Released`, tự sinh `ReleaseNotes`). Lệnh Deploy thẳng `PRODUCTION` bị **chặn bởi Quality Gate BR-11**. |
| **TC-11** | TV4 | **Deploy Staging → Deploy Production → Emergency Rollback:** Deploy `v2.0.0` lên `STAGING` (OK) → `PRODUCTION` (OK) → Bấm Rollback trên `PRODUCTION` | `PRODUCTION` khôi phục `CurrentReleaseId` về bản trước (`v1.0.0`), `v2.0.0` chuyển thành `RolledBack`, các `WorkItem` của `v2.0.0` tự động mở lại trạng thái `QAVerify` kèm `WorkItemHistory`, ghi `DeploymentRecord (Rollback)`. |

---

## 2. Cẩm nang Hỏi – Đáp Vấn đáp 1-1 với Giảng viên (22/12 – 24/12)

### Câu hỏi chung cho CẢ 4 Thành viên
1. **Hỏi: Mô hình Three-Layer và Dependency Injection trong bài em triển khai thế nào?**
   - **Đáp:** Nhóm em tách 4 project: `GUI`, `BUS`, `DAL`, `Entities`. Thậm chí `GUI` không hề tham chiếu `DAL` hay `EF Core` nên không thể gọi `DbContext`. Trong `Program.cs`, em dùng `ServiceCollection` đăng ký `AddDevFlowApplication(connStr)` và các `UserControl`/`MainForm`. Khi `MainForm` khởi tạo, DI Container tự động tiêm các Interface `IProjectBacklogService`, `ISprintExecutionService`, `IReleaseCostingService` vào Constructor.
2. **Hỏi: Tại sao ở DAL lại dùng `IUnitOfWorkFactory` với `IServiceScopeFactory` mà không tiêm thẳng `DbContext` vào `MainForm`?**
   - **Đáp:** Vì WinForms chạy lâu dài và có nhiều sự kiện `async/await`. Nếu dùng chung 1 `DbContext` suốt phiên làm việc thì khi 2 thao tác async chồng nhau sẽ lỗi concurrency, và nếu 1 Transaction bị Rollback thì `ChangeTracker` vẫn bị bẩn dữ liệu cũ. Dùng `IUnitOfWorkFactory.Create()` tạo ra 1 DI Scope mới + 1 `DbContext` sạch cho từng nghiệp vụ và tự `DisposeAsync()` ngay sau khi xong.
3. **Hỏi: Code `async`/`await` giúp ích gì cho WinForms?**
   - **Đáp:** Khi người dùng bấm nút gọi MySQL qua `await _service...Async()`, UI Thread của WinForms được giải phóng trong lúc chờ I/O mạng/CSDL, giao diện không bị đơ (*Not Responding*). Kết hợp khóa nút `btn.Enabled = false` trong `try...finally` để chống bấm đúp.

### Câu hỏi chuyên sâu theo Từng Thành viên
- **Thành viên 1 (`UcProjectAndBacklog` + `ProjectBacklogService`):**
  - *Thuộc tính/Sự kiện cần nắm:* `DataGridView.AutoGenerateColumns = false`, `DataPropertyName`, `CellFormatting` (tô màu Priority/Status), `SelectionChanged`, `ComboBox.SelectedIndexChanged` kết hợp cờ `_isLoading` tránh gọi lặp khi đang bind `DataSource`.
  - *Giải thích Transaction:* `CreateProjectBootstrapAsync` ghi đồng bộ trên 4 bảng (`Projects`, `ServerEnvironments`, `WorkItems`, `WorkItemHistories`) để đảm bảo không bao giờ tồn tại dự án bị thiếu môi trường `DEV/STAGING/PROD`.
- **Thành viên 2 (`UcSprintAndKanban` + `SprintExecutionService`):**
  - *Thuộc tính/Sự kiện cần nắm:* `CheckedListBox.ItemCheck` kết hợp `BeginInvoke` (giải thích: sự kiện `ItemCheck` xảy ra *trước* khi trạng thái tick thay đổi nên dùng `BeginInvoke` hoặc tự cộng/trừ `e.NewValue` để tính tổng giờ chính xác tức thì), `ProgressBar.Value` (kẹp trong `0..100`), `CellFormatting` tô màu cảnh báo quá tải Capacity.
  - *Giải thích Transaction:* `AssignBacklogItemsToSprintAsync` khóa chặt tính nguyên tử: hoặc cả lô Task thỏa Capacity đều vào Sprint, hoặc vượt 1 giờ cũng `RollbackAsync()` toàn bộ. `CloseSprintWithRolloverAsync` đảm bảo không mất task chưa xong khi đóng Sprint.
- **Thành viên 3 (`UcReleaseAndCosting` [Sub-tab 2: Worklog] + `UcDashboardOverview` + `ReleaseCostingService` [Costing & Dashboard]):**
  - *Thuộc tính/Sự kiện cần nắm:* `NumericUpDown.ValueChanged` + `ComboBox.SelectedIndexChanged` tính trước chi phí realtime, `DataGridView.DefaultCellStyle.Format = "N0"`, `ProgressBar.Value` kẹp `Math.Clamp(0, 100)` trên Dashboard KPI và hàm LINQ tổng hợp `GetDashboardOverviewAsync`.
  - *Giải thích Transaction:* `LogWorkAndBurnBudgetAsync` đồng bộ **5 bảng** (`WorkLogs`, `WorkItems`, `WorkItemHistories`, `SprintAllocations`, `Projects`), khóa đơn giá giờ công tại thời điểm chấm công, tự động chuyển `Todo → InProgress` (`BR-09`) và `Rollback` toàn bộ nếu vượt trần ngân sách (`BR-08`).
- **Thành viên 4 (`UcReleaseAndCosting` [Sub-tab 1: Release & Deploy] + `ReleaseCostingService` [Release & DevOps]):**
  - *Thuộc tính/Sự kiện cần nắm:* `CheckedListBox` (`CheckOnClick = true`) đóng gói các Task `Done`, `FlowLayoutPanel` sinh thẻ Server động bằng mã C# (nhớ gọi `Dispose()` thẻ cũ chống rò GDI Handle), thuộc tính `Button.Tag = env` giúp 1 hàm `BtnCardDeploy_Click` / `BtnCardRollback_Click` biết chính xác người dùng bấm vào Server nào!
  - *Giải thích Transaction:* `CreateReleasePackageAsync` (3 bảng, `BR-10`), `DeployReleaseAsync` (3 bảng, kiểm tra cổng chất lượng Staging-trước-Production `BR-11` & Hotfix Bypass), và `RollbackEnvironmentAsync` (**5 bảng**, `BR-12`: khôi phục Server về bản cũ, đánh dấu bản lỗi `RolledBack`, mở lại Task lỗi về `QAVerify` kèm Audit Trail).

---

## 3. Hướng dẫn Cài đặt & Khởi chạy Nhanh

1. Đảm bảo dịch vụ **MySQL** đang chạy tại `localhost:3306` và cập nhật mật khẩu thật (`<YOUR_MYSQL_PASSWORD>`) trong `DevFlowALM.GUI/App.config` & `DevFlowALM.Verifier/App.config` (hoặc tạo `App.local.config`).
2. Mở Terminal tại thư mục `DevFlowALM`:
   ```powershell
   # Chạy bộ kiểm thử tự động toàn bộ Transaction & LINQ trên MySQL thật
   dotnet run --project DevFlowALM.Verifier/DevFlowALM.Verifier.csproj

   # Chạy ứng dụng Windows Forms DevFlow ALM
   dotnet run --project DevFlowALM.GUI/DevFlowALM.GUI.csproj
   ```
3. Hoặc mở [DevFlowALM.sln](../DevFlowALM.sln) bằng Visual Studio, đặt **DevFlowALM.GUI** làm *Startup Project* và nhấn **F5**.
