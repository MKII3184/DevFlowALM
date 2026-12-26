> **Lưu ý:** Tài liệu này mô tả bản đầy đủ **v1-full (10 bảng)** — xem mã nguồn cũ bằng `git checkout v1-full`. Bản **Lite v2 (6 bảng / 4 tab / 4 thành viên)** hiện tại xem tại [`README.md`](../README.md).

# 02. Đặc tả Yêu cầu Phần mềm (SRS), Ma trận Phân công 4 Thành viên & Use Cases

---

## 1. Ma trận Phân công Tính năng cho Nhóm 4 Thành viên (WBS & Ownership)

Hệ thống được chia thành **4 Phân hệ nghiệp vụ khép kín** nối tiếp nhau theo chuỗi giá trị Agile/DevOps. Mỗi thành viên chịu trách nhiệm trọn gói từ tầng **DAL (Repository)** → **BUS (Service + Multi-Table Transaction)** → **GUI (UserControl / Sub-tab độc lập)**, đảm bảo **mỗi người ≥ 3 tính năng và ≥ 1 Transaction đa bảng**:

| Thành viên | Phân hệ phụ trách | Service (BUS) & UserControl (GUI) | Danh sách Tính năng Chi tiết (Mỗi người ≥ 3 tính năng) | Transaction Đa bảng phụ trách |
| :---: | :--- | :--- | :--- | :--- |
| **Thành viên 1 (TV1)** | **Phân hệ 1:** Quản trị Dự án, Nhân sự Developer & Product Backlog | `ProjectBacklogService.cs`<br>`UcProjectAndBacklog.cs` | **1.1.** Quản lý Dự án & Khởi tạo Hạ tầng Chuẩn (Bootstrap) + Sửa thông tin Dự án.<br>**1.2.** Quản lý Hồ sơ Nhân sự Developer (Vai trò, Kỹ năng, Đơn giá giờ, Định mức Sprint, Bật/Tắt Active).<br>**1.3.** Quản lý Product Backlog (CRUD WorkItem, `BR-04`) & Tìm kiếm/Lọc đa tiêu chí bằng LINQ Async. | **Transaction #1 (4 bảng):** `CreateProjectBootstrapAsync` (`Projects`, `ServerEnvironments`, `WorkItems`, `WorkItemHistories`). |
| **Thành viên 2 (TV2)** | **Phân hệ 2:** Lập kế hoạch Sprint, Kiểm soát Capacity & Điều phối Kanban | `SprintExecutionService.cs`<br>`UcSprintAndKanban.cs` | **2.1.** Quản lý Chu kỳ Sprint, Kích hoạt Sprint (`BR-06`) & Cấu hình quỹ giờ (`SprintAllocation`) từng Dev.<br>**2.2.** Phân bổ hàng loạt Backlog vào Sprint kèm Chốt chặn Chống quá tải Capacity Guard (`BR-05`).<br>**2.3.** Điều phối trạng thái Kanban (`BR-07` + Audit Trail) & Đóng Sprint tự động Rollover Task tồn đọng. | **Transaction #2 (3 bảng):** `AssignBacklogItemsToSprintAsync` (`SprintAllocations`, `WorkItems`, `WorkItemHistories`, tự Rollback khi vượt 100% Capacity).<br>**Transaction #3 (4 bảng):** `CloseSprintWithRolloverAsync` (`Sprints`, `WorkItems`, `SprintAllocations`, `WorkItemHistories`). |
| **Thành viên 3 (TV3)** | **Phân hệ 3:** Chấm công Worklog, Kiểm soát Ngân sách & Dashboard KPI | `ReleaseCostingService.cs` *(nhóm Costing & Dashboard)*<br>`UcReleaseAndCosting.cs` *(Sub-tab 2: Worklog)*<br>`UcDashboardOverview.cs` | **3.1.** Ghi nhận Worklog Timesheet & tính nhẩm chi phí realtime theo đơn giá `HourlyRate`.<br>**3.2.** Khấu trừ Ngân sách Dự án (`BR-08` chặn vượt trần) & tự động chuyển `Todo → InProgress` (`BR-09`).<br>**3.3.** Dashboard KPI tổng hợp bằng LINQ (4 thẻ KPI, trạng thái 3 Server, bảng tải Team & Deploy gần đây). | **Transaction #4 (5 bảng):** `LogWorkAndBurnBudgetAsync` (`WorkLogs`, `WorkItems`, `WorkItemHistories`, `SprintAllocations`, `Projects`). |
| **Thành viên 4 (TV4)** | **Phân hệ 4:** Đóng gói Release, Triển khai Server Quality Gate & Rollback | `ReleaseCostingService.cs` *(nhóm Release & DevOps)*<br>`UcReleaseAndCosting.cs` *(Sub-tab 1: Release & Deploy)* | **4.1.** Đóng gói Bản phát hành (Release Package) từ các Task `Done` & Tự sinh Release Notes (`BR-10`).<br>**4.2.** Triển khai Server động (`DEV`/`STAGING`/`PROD`) kèm Cổng Chất lượng Quality Gate (`BR-11`) & Hotfix Bypass.<br>**4.3.** Hoàn tác khẩn cấp Emergency Rollback (`BR-12`) & Nhật ký lịch sử `DeploymentRecords`. | **Transaction #5a (3 bảng):** `CreateReleasePackageAsync` (`ReleasePackages`, `WorkItems`, `WorkItemHistories`).<br>**Transaction #5b (3 bảng):** `DeployReleaseAsync` (`ReleasePackages`, `ServerEnvironments`, `DeploymentRecords`).<br>**Transaction #5c (5 bảng):** `RollbackEnvironmentAsync` (`ServerEnvironments`, `ReleasePackages`, `WorkItems`, `WorkItemHistories`, `DeploymentRecords`). |

---

## 2. Sơ đồ Phân rã Chức năng (Use Case Overview)

```mermaid
flowchart LR
    PM["Project Manager"] --> UC01["UC-01: Khởi tạo Dự án Bootstrap"]
    PM --> UC02["UC-02: Quản lý Hồ sơ Developer"]
    PM --> UC03["UC-03: Quản lý & Lọc Product Backlog"]

    SM["Scrum Master / Tech Lead"] --> UC04["UC-04: Tạo Sprint & Cấu hình Capacity"]
    SM --> UC05["UC-05: Phân bổ Sprint kèm Capacity Guard"]
    SM --> UC06["UC-06: Điều phối Kanban & Đóng Sprint Rollover"]

    DEV["Developer / QA"] --> UC06
    DEV --> UC07["UC-07: Ghi nhận Worklog & Trừ Ngân sách"]

    OPS["DevOps / Release Engineer"] --> UC08["UC-08: Đóng gói Release Package"]
    OPS --> UC09["UC-09: Deploy Server Quality Gate & Rollback"]
    PM --> UC10["UC-10: Giám sát Dashboard KPI"]
```

---

## 3. Đặc tả Chi tiết Các Use Cases

### UC-01: Khởi tạo Dự án Chuẩn DevOps (Bootstrap Project Transaction) — *TV1*
- **Actor:** Project Manager
- **Tiền điều kiện (Pre-conditions):** Kết nối MySQL hoạt động; Người dùng đang ở tab *Dự án & Backlog*.
- **Luồng chính (Main Flow):**
  1. Người dùng nhập `ProjectCode`, `ProjectName`, `ClientName`, `TotalBudget`, `PlannedHours`, `StartDate`, `TargetEndDate` và tích chọn *"Tự động khởi tạo 3 môi trường Server & Backlog nền tảng"*.
  2. Người dùng nhấn nút **Tạo Dự án (Bootstrap)**.
  3. GUI gọi bất đồng bộ `IProjectBacklogService.CreateProjectBootstrapAsync(...)`.
  4. BUS kiểm tra quy tắc **BR-01, BR-02** (mã chưa tồn tại, ngân sách > 0, ngày kết thúc > ngày bắt đầu).
  5. BUS mở Transaction qua `IUnitOfWorkFactory`:
     - Lưu bản ghi `Project`.
     - Sinh 3 bản ghi `ServerEnvironment` (`{Code}-DEV`, `{Code}-STAGING`, `{Code}-PROD`).
     - Nếu có chọn seed starter backlog: sinh 2 `WorkItem` khởi tạo (`{Code}-001: Thiết lập CI/CD Pipeline`, `{Code}-002: Thiết kế Kiến trúc & CSDL`) kèm `WorkItemHistory`.
  6. Thực hiện `CommitTransactionAsync()`, tải lại danh sách dự án ở thanh Header `MainForm` và thông báo thành công.
- **Luồng ngoại lệ (Exception / Rollback Flow):**
  - Mã dự án trùng hoặc lỗi CSDL ở bước tạo môi trường → Gọi `RollbackTransactionAsync()`, không có bản ghi mồ côi nào được lưu.

### UC-02: Quản lý Hồ sơ Nhân sự Developer — *TV1*
- **Actor:** Project Manager
- **Luồng chính:** Xem danh sách toàn bộ Developer (kèm số Task đang đảm nhận tính bằng LINQ), Thêm mới Developer (`EmployeeCode`, `FullName`, `Email`, `RoleTitle`, `SkillStack`, `HourlyRate`, `DefaultSprintCapacityHours`), Cập nhật thông tin hoặc Bật/Tắt trạng thái hoạt động (`IsActive`).
- **Kiểm tra hợp lệ:** `EmployeeCode` không rỗng & không trùng; `HourlyRate > 0`; `DefaultSprintCapacityHours` trong khoảng `1..160`.

### UC-03: Quản lý Product Backlog & Lọc Đa tiêu chí Async — *TV1*
- **Actor:** Project Manager / Tech Lead
- **Luồng chính:**
  1. Người dùng chọn bộ lọc kết hợp: Loại (`Feature`, `Bug`, `TechDebt`, `Hotfix`), Trạng thái (`Backlog`..`Released`), Checkbox *"Chỉ hiện Backlog chưa vào Sprint"*, và từ khóa tìm kiếm theo `ItemKey`/`Title`.
  2. Hệ thống truy vấn LINQ bất đồng bộ và hiển thị kết quả trên `dgvBacklog` có tô màu ưu tiên (`Critical` đỏ đậm, `High` cam).
  3. Hỗ trợ Thêm mới WorkItem (mặc định trạng thái `Backlog` + ghi `WorkItemHistory`), Sửa nội dung/ước lượng giờ, Xóa WorkItem (chỉ cho phép khi thỏa **BR-04**).

### UC-04: Khởi tạo Chu kỳ Sprint & Cấu hình Capacity Nhân sự — *TV2*
- **Actor:** Scrum Master / Tech Lead
- **Luồng chính:**
  1. Nhập `SprintCode`, `SprintName`, `SprintGoal`, `StartDate`, `EndDate`, chọn trạng thái khởi tạo (`Planned` hoặc `Active`).
  2. BUS kiểm tra `EndDate > StartDate`, không trùng `SprintCode`, và kiểm tra **BR-06** (nếu kích hoạt `Active` khi dự án đã có Sprint `Active` khác → báo lỗi).
  3. Trong 1 Transaction, tạo bản ghi `Sprint` và khởi tạo tự động danh sách `SprintAllocation` cho các Developer đang hoạt động với `MaxCapacityHours = Developer.DefaultSprintCapacityHours`.
  4. Cho phép điều chỉnh riêng `MaxCapacityHours` của từng Developer trong Sprint (ví dụ Dev nghỉ phép 2 ngày → giảm quỹ giờ từ 80h xuống 64h).

### UC-05: Phân bổ Backlog vào Sprint kèm Chốt chặn Capacity Guard — *TV2*
- **Actor:** Scrum Master / Tech Lead
- **Tiền điều kiện:** Có ít nhất 1 Sprint ở trạng thái `Planned` hoặc `Active` và các `WorkItem` ở trạng thái `Backlog`.
- **Luồng chính:**
  1. Người dùng chọn Sprint đích và chọn Developer trong bảng `dgvCapacity`.
  2. Người dùng tick chọn một hoặc nhiều `WorkItem` trong danh sách Backlog chưa gán; giao diện cộng dồn hiển thị tức thời *Tổng giờ ước lượng đang chọn* so với *Quỹ giờ còn trống của Dev*.
  3. Nhấn nút **Phân bổ vào Sprint (Transaction)**.
  4. BUS mở Transaction:
     - Tải hoặc tạo `SprintAllocation` của `(SprintId, DeveloperId)`.
     - Cộng dồn `EstimatedHours` của tất cả item được chọn.
     - Kiểm tra **BR-05 (`AllocatedHours + TotalEstimated <= MaxCapacityHours`)**.
     - Cập nhật từng `WorkItem`: `SprintId`, `AssigneeId`, `Status = Todo`.
     - Ghi `WorkItemHistory` (`Backlog → Todo`) cho từng item.
  5. `CommitTransactionAsync()`, làm mới bảng Capacity (cập nhật % tải và `ProgressBar`).
- **Luồng ngoại lệ (Capacity Guard Rollback):**
  - Nếu tổng giờ sau khi cộng vượt `MaxCapacityHours` → Ném `InvalidOperationException` nêu rõ số giờ vượt tải (ví dụ: *`Vượt quá Capacity: hiện có 60h + thêm 25h = 85h > 80h tối đa`*), gọi `RollbackTransactionAsync()`. Không một Task nào trong lô bị gán nửa vời.

### UC-06: Điều phối Kanban Workflow & Đóng Sprint Rollover — *TV2*
- **Actor:** Developer / QA / Scrum Master
- **Luồng chính (Chuyển trạng thái Kanban):**
  1. Chọn 1 `WorkItem` trong Sprint → Chọn trạng thái kế tiếp hợp lệ theo State Machine (ví dụ `Todo → InProgress`, `CodeReview → QAVerify`, `QAVerify → Done`, hoặc `QAVerify → InProgress` khi có lỗi) và nhập ghi chú.
  2. BUS kiểm tra tính hợp lệ của bước chuyển, cập nhật `WorkItem.Status`, lưu `WorkItemHistory` và hiển thị bảng lịch sử thay đổi ngay bên dưới.
- **Luồng chính (Đóng Sprint & Rollover Transaction):**
  1. Người dùng chọn Sprint `Active` cần đóng và chọn điểm đến cho các Task chưa xong (*Trả về Backlog* hoặc *Chuyển sang Sprint Planned kế tiếp*).
  2. BUS mở Transaction:
     - Chuyển `Sprint.Status = Closed`.
     - Tìm toàn bộ `WorkItem` thuộc Sprint có `Status < Done`.
     - Nếu chuyển sang Sprint kế tiếp: kiểm tra/cập nhật `SprintAllocation.AllocatedHours` tại Sprint mới, chuyển `WorkItem.SprintId = TargetSprintId`, giữ trạng thái hiện hành và ghi `WorkItemHistory`.
     - Nếu trả về Backlog: đặt `WorkItem.SprintId = null`, `Status = Backlog`, ghi `WorkItemHistory`.
  3. `CommitTransactionAsync()`.

### UC-07: Ghi nhận Giờ công Worklog & Khấu trừ Ngân sách Dự án — *TV3*
- **Actor:** Developer / QA
- **Luồng chính:**
  1. Chọn Task cần ghi giờ, chọn Developer thực hiện, chọn Ngày làm việc (`DateTimePicker`), nhập Số giờ (`NumericUpDown` từ `0.5` đến `16`) và mô tả công việc.
  2. Giao diện tự động tính trước hiển thị: `Chi phí phát sinh dự kiến = HoursSpent × Developer.HourlyRate`.
  3. Nhấn **Lưu Worklog & Cập nhật Ngân sách**.
  4. BUS mở Transaction trên 5 bảng:
     - Tính chính xác `CostAmount = HoursSpent * Developer.HourlyRate`.
     - Kiểm tra **BR-08**: `Project.SpentBudget + CostAmount <= Project.TotalBudget` và Project ở trạng thái `Active`/`Planning`.
     - Thêm `WorkLog` (`IsApproved = true`).
     - Tăng `WorkItem.ActualHours += HoursSpent`.
     - Nếu Task đang ở `Todo`, tự động chuyển sang `InProgress` và lưu `WorkItemHistory` (**BR-09**).
     - Nếu Task thuộc Sprint có `SprintAllocation`, tăng `SprintAllocation.LoggedHours += HoursSpent`.
     - Cập nhật `Project.LoggedHours += HoursSpent` và `Project.SpentBudget += CostAmount`.
  5. `CommitTransactionAsync()`, làm mới thanh tiến độ ngân sách dự án trên Header.
- **Luồng ngoại lệ:** Vượt ngân sách dự án hoặc số giờ không hợp lệ → `RollbackTransactionAsync()` và cảnh báo rõ số tiền vượt mức.

### UC-08: Đóng gói Bản phát hành (Release Packaging Transaction) — *TV4*
- **Actor:** Release / DevOps Engineer
- **Luồng chính:**
  1. Hệ thống liệt kê danh sách các `WorkItem` đã đạt trạng thái `Done` và chưa thuộc bản phát hành nào.
  2. Kỹ sư tick chọn các `WorkItem` cần đóng gói, nhập `VersionTag` (ví dụ `v1.1.0`), `ReleaseTitle`, `BuildNumber`.
  3. Nhấn **Đóng gói Release**.
  4. BUS mở Transaction:
     - Kiểm tra **BR-01** (`VersionTag` chưa tồn tại trong dự án) và **BR-10** (mọi item được chọn đều ở trạng thái `Done`).
     - Tự động tổng hợp `ReleaseNotes` liệt kê từng `[ItemType] ItemKey - Title (StoryPoints SP)`.
     - Tạo `ReleasePackage` ở trạng thái `Draft`.
     - Cập nhật tất cả `WorkItem` được chọn: `ReleaseId = newRelease.ReleaseId`, `Status = Released`, kèm `WorkItemHistory`.
  5. `CommitTransactionAsync()`.

### UC-09: Triển khai Server theo Quality Gate & Rollback Khẩn cấp — *TV4*
- **Actor:** DevOps / Release Engineer
- **Luồng chính (Deploy):**
  1. Chọn một `ReleasePackage` từ lưới danh sách bản phát hành.
  2. Trên khu vực thẻ Server động (`DEV`, `STAGING`, `PRODUCTION`), nhấn nút **Deploy bản đang chọn** trên thẻ Server tương ứng.
  3. BUS kiểm tra **BR-11 (Quality Gate)**: Nếu Server là `Production`, kiểm tra trong bảng `DeploymentRecords` xem `ReleaseId` đã từng `Deploy` thành công lên môi trường `Staging` của dự án chưa. Nếu chưa (và không có cờ `EmergencyHotfixBypass` hợp lệ cho gói chứa `Hotfix`) → Chặn và thông báo yêu cầu triển khai qua `Staging` trước!
  4. Mở Transaction:
     - Lưu `DeploymentRecord` ghi nhận `PreviousReleaseId = env.CurrentReleaseId`, `ActionType = Deploy`, `ResultStatus = Success`.
     - Cập nhật `ServerEnvironment`: `CurrentReleaseId = releaseId`, `HealthStatus = Healthy`, `LastDeployedAt = DateTime.Now`.
     - Cập nhật `ReleasePackage.Status` (`StagingDeployed` nếu là Staging; `ProductionLive` nếu là Production, đồng thời chuyển bản Production cũ sang `Deprecated`).
  5. `CommitTransactionAsync()`.
- **Luồng chính (Emergency Rollback):**
  1. Khi bản mới triển khai trên Server gặp sự cố, nhấn nút **Rollback khẩn cấp** trên thẻ Server đó và xác nhận lý do.
  2. BUS mở Transaction kiểm tra **BR-12**:
     - Xác định `PreviousReleaseId` từ lịch sử triển khai gần nhất của Server.
     - Chuyển bản phát hành lỗi hiện tại sang `ReleaseStatus.RolledBack`.
     - Khôi phục `ServerEnvironment.CurrentReleaseId = PreviousReleaseId` và `HealthStatus = RolledBack`.
     - Khôi phục bản cũ về `ProductionLive` (hoặc `StagingDeployed`).
     - Mở lại toàn bộ `WorkItem` thuộc bản lỗi từ `Released → QAVerify` kèm `WorkItemHistory` ghi rõ lý do Rollback.
     - Ghi `DeploymentRecord` loại `ActionType = Rollback`.
  3. `CommitTransactionAsync()`.

---

## 4. Yêu cầu Phi chức năng (Non-Functional Requirements)

1. **Tính phản hồi giao diện (Asynchronous UI Responsiveness):** Toàn bộ truy vấn CSDL sử dụng `async`/`await` từ Event Handler xuống EF Core, kết hợp khóa tạm nút thao tác khi đang xử lý nhằm tránh double-click và không gây treo giao diện WinForms.
2. **Toàn vẹn dữ liệu (ACID Transactions):** Mọi nghiệp vụ tác động từ 2 bảng trở lên đều được bọc trong `BeginTransactionAsync()` / `CommitTransactionAsync()` / `RollbackTransactionAsync()`.
3. **Kiến trúc tách lớp nghiêm ngặt & Dependency Injection:** `DevFlowALM.GUI` không tham chiếu tới `DevFlowALM.DAL` hay `Microsoft.EntityFrameworkCore`. Mọi phụ thuộc được tiêm qua Constructor bằng `Microsoft.Extensions.DependencyInjection`.
4. **Cấu hình ngoài mã nguồn:** Chuỗi kết nối MySQL lưu trong `App.config` (`DevFlowAlmConnection`), đọc qua `ConfigurationManager`.
