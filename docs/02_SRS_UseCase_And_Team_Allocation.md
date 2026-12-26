# 02 — SRS, Use Cases & Phân công Nhóm 4 Thành viên (Lite v2)

## 1. Bảng Phân công Minh bạch (1 Thành viên = 1 Tab + 1 Service + ≥ 1 Transaction)

| Thành viên | Tab WinForms (`GUI/Controls`) | Service (`BUS/Services`) | Số tính năng chính | Transaction ACID đa bảng |
| :--- | :--- | :--- | :--- | :--- |
| **TV1** | `UcProjectBacklog` | `ProjectBacklogService` | 1. CRUD Dự án (nút `Mới`/`Lưu`/`Xóa`)<br>2. CRUD Product Backlog + lọc LINQ theo trạng thái & từ khóa | **Tx #1 (2 bảng):** Tạo `Projects` + tùy chọn 1 `WorkItem` mẫu |
| **TV2** | `UcSprintTeam` | `SprintTeamService` | 1. CRUD Developer & bật/tắt `IsActive`<br>2. Tạo, kích hoạt Sprint (tối đa 1 `Active`) & đóng Sprint | **Tx #2 (2 bảng):** Đóng `Sprints` + tự trả `WorkItems` chưa `Done`/`Released` về `Backlog` |
| **TV3** | `UcTaskBoard` | `TaskBoardService` | 1. Giao lô việc Backlog vào Sprint (chặn quá tải)<br>2. Đổi trạng thái Kanban<br>3. Chấm công `WorkLog` & tính nhẩm chi phí realtime | **Tx #3a:** Capacity Guard (Rollback cả lô nếu vượt `CapacityHours`)<br>**Tx #3b (3 bảng):** Ghi `WorkLogs` + cộng `WorkItems.ActualHours` + cộng `Projects.SpentBudget` (Rollback khi vượt ngân sách) |
| **TV4** | `UcReleaseReport` | `ReleaseReportService` | 1. Đóng gói Release từ việc `Done` & tự sinh Release Notes<br>2. Deploy `Staging → Production` (Quality Gate) & Rollback<br>3. 3 thẻ KPI tổng hợp dự án | **Tx #4a (2 bảng):** Tạo `Releases` + gắn `WorkItems` & chuyển `Released`<br>**Tx #4b (2 bảng):** `RolledBack` `Releases` + mở lại `WorkItems` về `InProgress` |

---

## 2. Đặc tả Use Case Rút gọn

### TV1 — Dự án & Backlog (`UcProjectBacklog`)
- **UC-01: Tạo / Sửa / Xóa Dự án**
  - Nút **`Lưu`** tự phân biệt: chưa chọn dòng → gọi `CreateProjectAsync(project, chkSampleTask.Checked)` (**Tx #1**); đang chọn dòng → gọi `UpdateProjectAsync`.
  - Ngoại lệ: trùng `ProjectCode`, `TotalBudget < SpentBudget`, hoặc xóa dự án đã có dữ liệu con.
- **UC-02: CRUD Product Backlog & Lọc LINQ**
  - Lọc theo `cboFilterStatus` (`-- Tất cả --` hoặc enum `WorkItemStatus`) + từ khóa `txtSearch` (`ItemKey` / `Title`).
  - Ngoại lệ: trùng `ItemKey`, sửa việc `Released`, xóa việc không ở `Backlog` hoặc đã có `WorkLog`.

### TV2 — Nhân sự & Sprint (`UcSprintTeam`)
- **UC-03: Quản lý Developer**
  - Nút **`Lưu`** tạo mới / cập nhật hồ sơ (`HourlyRate`, `CapacityHours`, `RoleTitle`); nút **`Bật/Tắt`** đảo trạng thái `IsActive`.
  - Hiển thị thêm cột `AssignedHoursInActiveSprint` tính bằng LINQ theo Sprint đang `Active` của dự án hiện tại.
- **UC-04: Quản lý Chu kỳ Sprint & Rollover**
  - Tạo Sprint (`Planned`), kích hoạt (`Active`, tối đa 1/dự án).
  - Nút **`Đóng`** (**Tx #2**): chuyển Sprint sang `Closed`, mọi việc chưa `Done`/`Released` tự đặt lại `SprintId = null`, `AssigneeId = null`, `Status = Backlog`.

### TV3 — Giao việc, Kanban & Worklog (`UcTaskBoard`)
- **UC-05: Giao việc vào Sprint (Capacity Guard — Tx #3a)**
  - Chọn Sprint, chọn Developer (`activeOnly: true`), tick các việc `Backlog` trên `clbBacklog`, bấm **`Giao việc`**.
  - Nếu tổng giờ mới vượt `CapacityHours` → `RollbackTransactionAsync()`, không task nào rời khỏi Backlog.
- **UC-06: Đổi trạng thái Kanban**
  - Chọn 1 dòng trên `dgvTasks`, chọn `Todo` / `InProgress` / `Done` trên `cboStatus`, bấm **`Cập nhật`**.
  - Chặn nhảy cóc `Todo → Done`.
- **UC-07: Chấm công Worklog & Trừ ngân sách (Tx #3b)**
  - Chọn task trên `dgvTasks`, chọn ngày/giờ/ghi chú (hiển thị chi phí dự kiến `numHours * dev.HourlyRate` realtime), bấm **`Lưu Worklog`**.
  - Ghi đồng thời `WorkLogs`, `WorkItems` (tự `Todo → InProgress`), và `Projects.SpentBudget`; vượt ngân sách → **Rollback 3 bảng**.

### TV4 — Phát hành & KPI (`UcReleaseReport`)
- **UC-08: Đóng gói Release (Tx #4a)**
  - Tick các việc `Done` chưa đóng gói trên `clbDone`, nhập `Version` + `Tiêu đề`, bấm **`Đóng gói`**.
  - Tự sinh `ReleaseNotes` dạng `- [KEY] Title`, gắn `ReleaseId` và chuyển các việc sang `Released`.
- **UC-09: Triển khai Quality Gate & Rollback (Tx #4b)**
  - **`Lên Staging`**: chỉ hợp lệ khi `Draft`.
  - **`Lên Production`**: bắt buộc đang ở `Staging` (chặn nhảy cóc từ `Draft`).
  - **`Rollback`**: chỉ hợp lệ khi `Production` → đổi thành `RolledBack`, gỡ `ReleaseId` và mở lại các việc về `InProgress`.
- **UC-10: Báo cáo 3 thẻ KPI**
  - Ngân sách đã chi / tổng (% tiêu thụ), Tiến độ công việc (`Done+Released / Total`), và phiên bản `Production` đang chạy.
