> **Lưu ý:** Tài liệu này mô tả bản đầy đủ **v1-full (10 bảng)** — xem mã nguồn cũ bằng `git checkout v1-full`. Bản **Lite v2 (6 bảng / 4 tab / 4 thành viên)** hiện tại xem tại [`README.md`](../README.md).

# 03. Đặc tả Giao diện WinForms, Thuộc tính Điều khiển & Cơ chế Xử lý Sự kiện

> Tài liệu này đặc tả chi tiết cấu trúc màn hình, **thuộc tính cốt lõi (Properties)** và **cơ chế sự kiện (Events)** của các điều khiển WinForms trong `DevFlowALM.GUI` — phục vụ đồng bộ thiết kế UI và ôn tập bảo vệ vấn đáp 1-1.

---

## 1. Cấu trúc Bố cục Tổng thể (`MainForm`)

`MainForm` áp dụng mẫu **Shell + Modular UserControls** với kích thước mặc định `1280 × 800`, hiển thị giữa màn hình (`StartPosition = FormStartPosition.CenterScreen`):

- **Top Header Bar (`Panel pnlHeader`, `Dock = Top`, cao `68px`, nền xanh Navy `#0F172A`):**
  - Logo/Tiêu đề: `DevFlow ALM — Agile Project, Dev Capacity & Release Console`
  - `ComboBox cboActiveProject`: Chọn Dự án đang thao tác (thay đổi dự án sẽ tự động tải lại ngữ cảnh cho toàn bộ 4 Tab con).
  - `ComboBox cboOperator`: Chọn Người vận hành hiện tại (PM / Tech Lead / Dev / DevOps) để tự động điền vào `ChangedBy` và `DeployedBy` của Audit Trail.
  - `ProgressBar prgHeaderBudget` & `Label lblHeaderBudget`: Thanh hiển thị tỷ lệ tiêu hao ngân sách của dự án hiện tại.
  - `Label lblProdBadge`: Nhãn badge nổi bật hiển thị phiên bản đang chạy Live trên `PRODUCTION` (ví dụ `PROD: v1.0.0`).
  - `Button btnGlobalRefresh`: Tải lại đồng bộ toàn bộ dữ liệu bất đồng bộ.
- **Main Content Area (`TabControl tabMain`, `Dock = Fill`):**
  - **Tab 1:** `Dashboard KPI (TV3)` → chứa `UcDashboardOverview` *(TV3)*
  - **Tab 2:** `1. Dự án, Nhân sự & Backlog (TV1)` → chứa `UcProjectAndBacklog` *(TV1)*
  - **Tab 3:** `2. Sprint, Capacity & Kanban (TV2)` → chứa `UcSprintAndKanban` *(TV2)*
  - **Tab 4:** `3. Worklog (TV3) & Release (TV4)` → chứa `UcReleaseAndCosting` *(Sub-tab 2: TV3 | Sub-tab 1: TV4)*

---

## 2. Đặc tả Thuộc tính & Sự kiện Điều khiển theo Từng Phân hệ

### 2.1. Shell Chính — `MainForm.cs`

| Điều khiển | Kiểu | Thuộc tính quan trọng (Properties) | Sự kiện (Events) & Hành vi xử lý |
| :--- | :--- | :--- | :--- |
| `MainForm` | `Form` | `StartPosition = CenterScreen`, `MinimumSize = (1180, 720)`, `KeyPreview = true` | `Load` (`async void`): Tải danh sách Dự án + Operator và đồng bộ dữ liệu các UserControl.<br>`FormClosing`: Hiển thị hộp thoại xác nhận thoát duy nhất 1 lần (tránh lặp khi nhấn `X` hoặc `Esc`). |
| `cboActiveProject` | `ComboBox` | `DropDownStyle = DropDownList`, `DisplayMember = "ProjectName"`, `ValueMember = "ProjectId"` | `SelectedIndexChanged` (`async void`): Kiểm tra cờ `_isBinding` để tránh bắn lặp; khi đổi dự án sẽ gọi `RefreshActiveProjectContextAsync()` cập nhật Header KPI và cả 4 UserControl con. |
| `tabMain` | `TabControl` | `Dock = Fill`, `Font = Segoe UI 10pt Bold` | `SelectedIndexChanged` (`async void`): Tự động làm mới dữ liệu của Tab vừa chuyển tới để luôn đồng bộ với các thay đổi từ Tab khác. |

---

### 2.2. Phân hệ Thành viên 1 — `UcProjectAndBacklog.cs`

Gồm `TabControl` phụ gồm 2 khu vực: **(a) Product Backlog & Bộ lọc LINQ** và **(b) Quản trị Dự án & Hồ sơ Developer**.

| Điều khiển | Kiểu | Thuộc tính quan trọng (Properties) | Sự kiện (Events) & Hành vi xử lý |
| :--- | :--- | :--- | :--- |
| `dgvBacklog` | `DataGridView` | `AutoGenerateColumns = false`, `ReadOnly = true`, `SelectionMode = FullRowSelect`, `MultiSelect = false`, `AllowUserToAddRows = false`; các cột map qua `DataPropertyName` (`ItemKey`, `Title`, `TypeText`, `PriorityText`, `StoryPoints`, `EstimatedHours`, `ActualHours`, `StatusText`, `SprintName`, `AssigneeName`). | `SelectionChanged`: Lấy `CurrentRow.DataBoundItem as WorkItemDto` để đổ dữ liệu ngược lên form nhập liệu (khi chọn dòng thì khóa sửa `txtItemKey`, bật nút Sửa/Xóa).<br>`CellFormatting`: Tự động tô màu chữ/nền theo cột `PriorityText` (`Critical` đỏ đậm, `High` cam) và `StatusText` (`Done`/`Released` xanh lá). |
| `cboFilterType`, `cboFilterStatus`, `chkBacklogOnly` | `ComboBox`, `CheckBox` | `DropDownStyle = DropDownList` (có tùy chọn `"-- Tất cả --"`). | `SelectedIndexChanged` / `CheckedChanged` (`async void`): Gọi ngay `LoadBacklogAsync()` thực thi truy vấn LINQ động từ MySQL mà không khóa giao diện. |
| `txtSearchKeyword` | `TextBox` | `PlaceholderText = "Tìm theo mã hoặc tiêu đề..."` | `KeyDown`: Nhấn `Enter` gọi ngay `LoadBacklogAsync()`. |
| `numStoryPoints`, `numEstHours` | `NumericUpDown` | `numStoryPoints`: `Minimum = 1`, `Maximum = 21`, `DecimalPlaces = 0`.<br>`numEstHours`: `Minimum = 0.5`, `Maximum = 200`, `DecimalPlaces = 1`, `Increment = 0.5`. | Ràng buộc đầu vào trực quan ngay tại UI, kết hợp kiểm tra nghiệp vụ chặt chẽ ở tầng BUS. |
| `btnCreateProjectBootstrap` | `Button` | `BackColor = #0D9488`, `ForeColor = White`, `FlatStyle = Flat` | `Click` (`async void`): Khóa nút trong khối `try...finally`, gọi `CreateProjectBootstrapAsync` chạy Transaction tạo Dự án + 3 môi trường Server + Backlog khởi tạo, sau đó kích hoạt callback `OnGlobalDataChanged` để `MainForm` thêm ngay dự án mới vào `cboActiveProject`. |
| `dgvDevelopers` | `DataGridView` | `AutoGenerateColumns = false`, `SelectionMode = FullRowSelect`, cột `HourlyRate` định dạng `DefaultCellStyle.Format = "N0"`. | `SelectionChanged`: Đổ thông tin Developer sang các ô `txtEmpCode`, `txtDevName`, `cboDevRole`, `numHourlyRate`, `numDefaultCap`. |

---

### 2.3. Phân hệ Thành viên 2 — `UcSprintAndKanban.cs`

Sử dụng `SplitContainer` chia trên/dưới rõ ràng:
- **Nửa trên:** Chọn Sprint, Tạo Sprint mới, Đóng Sprint & Rollover + Bảng **Tải Capacity Developer (`dgvCapacity`)** đi kèm `ProgressBar` và danh sách **Backlog chưa gán (`clbUnassignedBacklog` / `dgvBacklogPick`)** để phân bổ hàng loạt.
- **Nửa dưới:** Bảng **Công việc trong Sprint (`dgvSprintItems`)** với thanh chuyển trạng thái Kanban nhanh + Lưới **Audit Trail (`dgvItemHistory`)** nằm ngay cạnh.

| Điều khiển | Kiểu | Thuộc tính quan trọng (Properties) | Sự kiện (Events) & Hành vi xử lý |
| :--- | :--- | :--- | :--- |
| `cboSprint` | `ComboBox` | `DropDownStyle = DropDownList`, `DisplayMember = "SprintName"`, `ValueMember = "SprintId"` | `SelectedIndexChanged` (`async void`): Tải song song/tuần tự bảng `dgvCapacity`, danh sách Backlog chờ gán và `dgvSprintItems` của Sprint được chọn. |
| `dgvCapacity` | `DataGridView` | `AutoGenerateColumns = false`, `SelectionMode = FullRowSelect`, hiển thị `DeveloperName`, `MaxCapacityHours`, `AllocatedHours`, `RemainingHours`, `LoggedHours`, `LoadPercentage`. | `CellFormatting`: Nếu `LoadPercentage >= 95%` tô nền đỏ nhạt chữ đỏ đậm cảnh báo chạm trần; `>= 75%` tô vàng cam; `< 75%` tô xanh lá.<br>`SelectionChanged`: Cập nhật `prgSelectedDevLoad.Value` (kẹp trong `0..100`) và nhãn tóm tắt quỹ giờ còn lại của Developer đang chọn. |
| `clbUnassignedBacklog` | `CheckedListBox` | `CheckOnClick = true`, chứa các đối tượng wrapper `WorkItemPickOption` hiển thị `"[FIN-108] Tối ưu Redis Cache (16h)"`. | `ItemCheck` (`BeginInvoke`): Tính toán tổng giờ `EstimatedHours` của tất cả item đang được tick theo thời gian thực và đối chiếu với `RemainingHours` của Dev đang chọn (chuyển màu chữ sang Đỏ nếu sắp vượt tải để người dùng dễ thấy trước khi thử nghiệm Capacity Guard!). |
| `btnAssignToSprint` | `Button` | `BackColor = #2563EB`, `ForeColor = White` | `Click` (`async void`): Thu thập `List<int> selectedIds`, gọi `AssignBacklogItemsToSprintAsync`. Nếu vượt Capacity, tầng BUS ném lỗi và Rollback Transaction — GUI hiển thị `MessageBox` cảnh báo chi tiết và giữ nguyên trạng thái dữ liệu chưa thay đổi. |
| `dgvSprintItems` | `DataGridView` | `AutoGenerateColumns = false`, `SelectionMode = FullRowSelect` | `SelectionChanged` (`async void`): Tải ngay danh sách `WorkItemHistory` tương ứng vào `dgvItemHistory` và chọn sẵn trạng thái kế tiếp gợi ý trên `cboNextStatus`. |
| `btnTransitionStatus` | `Button` | `BackColor = #4F46E5`, `ForeColor = White` | `Click` (`async void`): Gọi `TransitionWorkItemStatusAsync`, kiểm tra State Machine hợp lệ và cập nhật cả lưới Task lẫn lưới `WorkItemHistory`. |
| `btnCloseSprintRollover` | `Button` | `BackColor = #D97706`, `ForeColor = White` | `Click` (`async void`): Xác nhận người dùng, gọi `CloseSprintWithRolloverAsync` đóng Sprint hiện tại và chuyển toàn bộ Task chưa `Done` sang Sprint kế tiếp đã chọn hoặc trả về Backlog. |

---

### 2.4. Phân hệ Thành viên 3 (Worklog & Dashboard) & Thành viên 4 (Release & Deploy) — `UcReleaseAndCosting.cs` & `UcDashboardOverview.cs`

Gồm 2 khu vực chính: **(a) Nhật ký Giờ công Worklog & Tính phí Ngân sách + Dashboard KPI** *(TV3)* và **(b) Đóng gói Release, Thẻ Server Động & Rollback** *(TV4)*.

| Điều khiển | Kiểu | Thuộc tính quan trọng (Properties) | Sự kiện (Events) & Hành vi xử lý |
| :--- | :--- | :--- | :--- |
| `cboWorklogDev`, `numWorkHours` | `ComboBox`, `NumericUpDown` | `numWorkHours`: `Minimum = 0.5`, `Maximum = 16`, `DecimalPlaces = 1`, `Increment = 0.5`. | `SelectedIndexChanged` & `ValueChanged`: Gọi hàm `UpdateCostPreview()` tính và hiển thị tức thời `lblEstimatedCost.Text = $"{hours * dev.HourlyRate:N0} VNĐ"`. |
| `btnLogWork` | `Button` | `BackColor = #059669`, `ForeColor = White` | `Click` (`async void`): Gọi `LogWorkAndBurnBudgetAsync` (Transaction 5 bảng), cập nhật bảng `dgvWorkLogs` và gọi callback làm mới thanh ngân sách ở Header `MainForm`. |
| `clbDoneItems` | `CheckedListBox` | `CheckOnClick = true`, nạp các `WorkItem` đã `Done` và chưa có `ReleaseId`. | Chọn danh sách hạng mục đưa vào gói phát hành mới. |
| `flpEnvironmentCards` | `FlowLayoutPanel` | `AutoScroll = true`, `WrapContents = true`, `FlowDirection = LeftToRight` | Chứa các **Thẻ Server động (`Panel`)** được khởi tạo bằng mã C# theo danh sách `ServerEnvironment` của dự án (`DEV`, `STAGING`, `PRODUCTION`). |
| `btnCardDeploy` *(Dynamic)* | `Button` | `Tag = envDto` (lưu trực tiếp đối tượng `EnvironmentStatusDto` vào thuộc tính `Tag` của nút). | `Click` (`async void`): Đọc `((Button)sender).Tag`, lấy `ReleasePackageDto` đang chọn trên `dgvReleases`, gọi `DeployReleaseAsync` (kiểm tra Quality Gate Staging trước Production) và vẽ lại thẻ Server + `dgvDeployHistory`. |
| `btnCardRollback` *(Dynamic)* | `Button` | `Tag = envDto`, `Enabled = envDto.CanRollback`, `BackColor = #DC2626` | `Click` (`async void`): Yêu cầu xác nhận Rollback khẩn cấp, gọi `RollbackEnvironmentAsync` (Transaction khôi phục phiên bản cũ + mở lại Task lỗi về `QAVerify`) và cập nhật toàn bộ UI. |

---

## 3. Chiến lược Chống Treo Giao diện & Chống Double-Click (`Async Guard`)

Mọi nút thực hiện giao dịch cơ sở dữ liệu trong `DevFlowALM.GUI` đều tuân thủ khuôn mẫu an toàn sau:

```csharp
private async void btnAssignToSprint_Click(object? sender, EventArgs e)
{
    if (sender is Button btn) btn.Enabled = false;
    Cursor = Cursors.WaitCursor;
    try
    {
        await _sprintService.AssignBacklogItemsToSprintAsync(...);
        MessageBox.Show("Phân bổ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        await LoadSprintDetailsAsync();
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message, "Cảnh báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    finally
    {
        Cursor = Cursors.Default;
        if (sender is Button btn2) btn2.Enabled = true;
    }
}
```
- `await` giải phóng **UI Thread** trong thời gian truy vấn MySQL → Cửa sổ vẫn kéo thả mượt mà, không bị *Not Responding*.
- Khóa nút trong `try...finally` → Ngăn người dùng bấm đúp gây gửi 2 Transaction song song.
