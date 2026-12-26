> **Lưu ý:** Tài liệu này mô tả bản đầy đủ **v1-full (10 bảng)** — xem mã nguồn cũ bằng `git checkout v1-full`. Bản **Lite v2 (6 bảng / 4 tab / 4 thành viên)** hiện tại xem tại [`README.md`](../README.md).

# 01. Tài liệu Yêu cầu Nghiệp vụ (BRD) & Đặc tả Quy trình — DevFlow ALM

> **Tên hệ thống:** **DevFlow ALM** — *Agile/Scrum Software Project, Developer Capacity & Release Deployment Manager*  
> **Đối tượng triển khai:** Nhóm 4 thành viên — Đồ án Lập trình Nâng cao C# (.NET 10 WinForms + EF Core + MySQL + DI + Async + Transaction)  
> **Phiên bản tài liệu:** 1.0  

---

## 1. Bối cảnh Bài toán & Mục tiêu Kinh doanh

### 1.1. Bối cảnh thực tế (Problem Statement)
Trong các doanh nghiệp phần mềm (Software Outsource / Product Engineering) và các nhóm nghiên cứu/phát triển hệ thống CNTT, quy trình sản xuất phần mềm không dừng ở việc liệt kê đầu việc đơn giản. Thực tế vận hành thường gặp 4 điểm nghẽn nghiêm trọng:
1. **Phân bổ công việc gây quá tải Developer (Over-allocation):** Quản lý giao thêm nhiều Task/Bug vào Sprint mà không kiểm soát quỹ giờ làm việc thực tế (`Capacity`) của từng lập trình viên, dẫn đến trễ hạn hàng loạt cuối Sprint.
2. **Mất kiểm soát Ngân sách Dự án (Budget Overrun):** Lập trình viên làm thêm giờ hoặc xử lý lỗi kéo dài nhưng không có cơ chế quy đổi giờ công (`WorkLog × HourlyRate`) trực tiếp trừ vào ngân sách dự án theo thời gian thực.
3. **Đóng gói & Triển khai thiếu kiểm soát chất lượng (Uncontrolled Production Deploy):** Mã nguồn/gói phát hành được đưa thẳng lên môi trường `Production` khi chưa vượt qua kiểm định trên `Staging`, gây sự cố diện rộng.
4. **Khó truy vết khi sự cố xảy ra (No Audit Trail & Slow Rollback):** Khi bản phát hành gặp lỗi nghiêm trọng trên Server, đội DevOps không có quy trình Rollback tức thời về phiên bản ổn định trước đó kèm việc mở lại các hạng mục công việc bị ảnh hưởng cho QA/Dev xử lý.

### 1.2. Mục tiêu Hệ thống (Business Objectives)
Xây dựng ứng dụng desktop quản trị tập trung **DevFlow ALM** nhằm số hóa toàn bộ vòng đời phát triển phần mềm khép kín (**Application Lifecycle Management**):
- **Chuẩn hóa khởi tạo dự án:** Tự động sinh đồng bộ cấu trúc hạ tầng 3 môi trường (`DEV`, `STAGING`, `PRODUCTION`) và các hạng mục khởi tạo khi tạo dự án mới.
- **Bảo vệ năng lực đội ngũ (Capacity Guard):** Tự động chặn và hủy toàn bộ giao dịch phân bổ nếu tổng giờ ước lượng vượt 100% quỹ giờ của Developer trong Sprint.
- **Minh bạch tài chính dự án (Budget Costing):** Tự động quy đổi mỗi lần ghi nhận Worklog thành chi phí thực tế, cập nhật đồng thời vào Task, Sprint và Ngân sách Dự án.
- **Kiểm soát phát hành an toàn (Release Quality Gate & Instant Rollback):** Bắt buộc bản phát hành phải qua `Staging` trước khi lên `Production` (trừ trường hợp Hotfix khẩn cấp có xác nhận), và hỗ trợ Rollback tức thì về phiên bản ổn định gần nhất.

### 1.3. Phạm vi Hệ thống (Scope)

| Trong phạm vi (In-Scope) | Ngoài phạm vi (Out-of-Scope) |
| :--- | :--- |
| Quản lý Dự án, Ngân sách, Hạ tầng Server (`DEV`/`STAGING`/`PROD`) | Kết nối SSH thực tế chạy script bash trên máy chủ vật lý |
| Quản lý Hồ sơ Nhân sự Developer (Vai trò, Kỹ năng, Đơn giá giờ, Định mức Sprint) | Tính bảng lương, bảo hiểm xã hội và thuế TNCN |
| Quản lý Product Backlog (Feature, Bug, TechDebt, Hotfix) & Lọc đa tiêu chí | Tích hợp Webhook thời gian thực với GitHub/GitLab Cloud |
| Lập kế hoạch Sprint, Chốt chặn Capacity Guard, Điều phối Kanban & Sprint Rollover | Ứng dụng Mobile / Web Portal cho khách hàng bên ngoài |
| Ghi nhận Worklog, Tính chi phí ngân sách, Đóng gói Release, Deploy & Rollback | Hệ thống thanh toán hóa đơn điện tử với khách hàng |

---

## 2. Danh sách Tác nhân & Ma trận Phân quyền (Stakeholders & Actors)

| Tác nhân (Actor) | Vai trò nghiệp vụ | Phân hệ thao tác chính |
| :--- | :--- | :--- |
| **Project Manager (PM)** | Khởi tạo dự án, phê duyệt ngân sách, quản lý nhân sự Developer, tạo và ưu tiên hóa Product Backlog, theo dõi KPI ngân sách. | Phân hệ 1 (Project & Backlog), Dashboard KPI |
| **Scrum Master / Tech Lead** | Lập kế hoạch Sprint, cấu hình quỹ giờ (`MaxCapacityHours`) cho từng Dev, gán Backlog vào Sprint (chống quá tải), đóng Sprint và thực hiện Rollover. | Phân hệ 2 (Sprint Planning, Capacity & Kanban) |
| **Developer / QA Engineer** | Cập nhật tiến độ công việc theo quy trình Kanban (`Todo → InProgress → CodeReview → QAVerify → Done`), ghi nhận nhật ký giờ công (`WorkLog`). | Phân hệ 2 (Kanban), Phân hệ 3 (Worklog Costing) |
| **DevOps / Release Engineer** | Đóng gói các hạng mục đã `Done` thành `ReleasePackage`, triển khai lên `DEV`/`STAGING`/`PRODUCTION`, kích hoạt Rollback khẩn cấp khi có sự cố. | Phân hệ 4 (Release & Server Deployment) |

---

## 3. Lưu đồ Quy trình Nghiệp vụ Tổng thể (End-to-End Business Process)

```mermaid
flowchart TD
    A["1. Khởi tạo Dự án & Bootstrap Hạ tầng\n(Project + DEV/STAGING/PROD + Starter Backlog)"] --> B["2. Quản lý Hồ sơ Developer & Product Backlog\n(Feature / Bug / TechDebt / Hotfix)"]
    B --> C["3. Lập Kế hoạch Sprint & Cấu hình Capacity\n(MaxCapacityHours cho từng Dev)"]
    C --> D{"4. Phân bổ Backlog vào Sprint\nKiểm tra Capacity Guard\n(Allocated + Est <= Max?)"}
    D -- "Vượt 100% tải" --> D1["ROLLBACK Transaction\nBáo cảnh báo quá tải Dev"]
    D1 --> C
    D -- "Hợp lệ" --> E["5. Thực thi Kanban & Audit Trail\n(Todo -> InProgress -> CodeReview -> QAVerify -> Done)"]
    E --> F{"6. Ghi nhận Worklog\nKiểm tra Ngân sách Dự án\n(Spent + Cost <= Budget?)"}
    F -- "Vượt ngân sách" --> F1["ROLLBACK Transaction\nTừ chối ghi nhận"]
    F -- "Hợp lệ" --> F2["COMMIT: Lưu WorkLog\nCộng giờ Task/Sprint & Trừ Ngân sách"]
    E --> G{"Kết thúc chu kỳ Sprint?"}
    G -- "Còn Task chưa Done" --> G1["7. Đóng Sprint & Rollover Transaction\nChuyển Task tồn sang Sprint kế hoặc Backlog"]
    G -- "Có Task đạt Done" --> H["8. Đóng gói Release Package\n(Tự sinh Release Notes & chuyển Released)"]
    H --> I{"9. Triển khai lên Server\nCó phải Production?"}
    I -- "DEV / STAGING" --> J["COMMIT Deploy\nLưu PreviousReleaseId & Log"]
    I -- "PRODUCTION" --> I1{"Đã pass STAGING\nhoặc Hotfix Bypass?"}
    I1 -- "Chưa đạt Gate" --> I2["Chặn triển khai\nYêu cầu Deploy Staging trước"]
    I1 -- "Đạt Quality Gate" --> J
    J --> K{"Phát hiện sự cố Live?"}
    K -- "Bình thường" --> L["Vận hành ổn định & Báo cáo KPI"]
    K -- "Sự cố khẩn cấp" --> M["10. Emergency Rollback Transaction\nKhôi phục bản trước + Mở lại Task về QAVerify"]
    M --> E
```

---

## 4. Đặc tả Máy Trạng thái (State Machines)

### 4.1. Vòng đời Hạng mục Công việc (`WorkItemStatus`)
Mọi bước chuyển trạng thái đều được kiểm tra hợp lệ tại tầng `BUS` và tự động ghi vết vào bảng `WorkItemHistories`.

```mermaid
stateDiagram-v2
    [*] --> Backlog : Tạo mới từ Product Backlog
    Backlog --> Todo : Gán vào Sprint (Capacity Guard OK)
    Todo --> InProgress : Bắt đầu làm / Tự động khi Log Work
    InProgress --> CodeReview : Developer gửi Pull Request
    CodeReview --> InProgress : Review không đạt (Request Changes)
    CodeReview --> QAVerify : Code Review đạt yêu cầu
    QAVerify --> InProgress : QA phát hiện Bug (Reopen)
    QAVerify --> Done : QA nghiệm thu đạt chuẩn
    Done --> Released : Đóng gói vào ReleasePackage
    Released --> QAVerify : Sự cố Production -> Rollback Release
    Todo --> Backlog : Đóng Sprint Rollover về Backlog
    InProgress --> Backlog : Đóng Sprint Rollover về Backlog
```

### 4.2. Vòng đời Chu kỳ Phát triển (`SprintStatus`)

```mermaid
stateDiagram-v2
    [*] --> Planned : Khởi tạo Sprint & Quỹ giờ Team
    Planned --> Active : Kích hoạt Sprint (Tối đa 1 Active/Dự án)
    Active --> Closed : Đóng Sprint & Rollover Task chưa Done
    Closed --> [*]
```

### 4.3. Vòng đời Gói Phát hành (`ReleaseStatus`)

```mermaid
stateDiagram-v2
    [*] --> Draft : Đóng gói các WorkItem ở trạng thái Done
    Draft --> StagingDeployed : Deploy thành công lên môi trường STAGING
    StagingDeployed --> ProductionLive : Vượt Quality Gate & Deploy lên PRODUCTION
    Draft --> ProductionLive : Hotfix khẩn cấp (Emergency Bypass)
    ProductionLive --> Deprecated : Phiên bản mới hơn được triển khai thay thế
    ProductionLive --> RolledBack : Kích hoạt Rollback khẩn cấp khi sự cố
    StagingDeployed --> RolledBack : Rollback trên Staging
```

---

## 5. Danh mục Quy tắc Nghiệp vụ Cốt lõi (Business Rules)

| Mã BR | Tên Quy tắc | Mô tả chi tiết & Cơ chế thực thi |
| :---: | :--- | :--- |
| **BR-01** | Tính duy nhất mã định danh | `ProjectCode`, `EmployeeCode`, `ItemKey`, `SprintCode` phải duy nhất toàn hệ thống; `(ProjectId, VersionTag)` và `(ProjectId, EnvCode)` phải duy nhất trong phạm vi từng Dự án. |
| **BR-02** | Ràng buộc thời gian & số dương | `TargetEndDate > StartDate` (Project), `EndDate > StartDate` (Sprint); `TotalBudget > 0`, `HourlyRate > 0`, `EstimatedHours > 0`, `1 <= StoryPoints <= 21`. |
| **BR-03** | Khởi tạo dự án chuẩn DevOps | Khi tạo Dự án với tùy chọn Bootstrap, hệ thống phải tạo nguyên tử (atomic) 1 `Project` + 3 `ServerEnvironment` (`DEV`, `STAGING`, `PRODUCTION`) + bộ WorkItem nền tảng trong cùng 1 Transaction. |
| **BR-04** | Ràng buộc xóa Product Backlog | Chỉ được phép xóa `WorkItem` khi đang ở trạng thái `Backlog` (chưa vào Sprint) và chưa phát sinh bất kỳ bản ghi `WorkLog` nào. |
| **BR-05** | **Chốt chặn Chống quá tải (Capacity Guard)** | Khi gán danh sách `WorkItem` vào `Sprint` cho một `Developer`, hệ thống kiểm tra `AllocatedHours + Sum(EstimatedHours) <= MaxCapacityHours`. Nếu vượt quá 100%, lập tức ném lỗi và **Rollback** toàn bộ lô giao việc. |
| **BR-06** | Giới hạn 1 Sprint Active / Dự án | Tại một thời điểm, mỗi `Project` chỉ được có tối đa **1 Sprint** ở trạng thái `Active` để đảm bảo đội ngũ tập trung vào mục tiêu Sprint duy nhất. |
| **BR-07** | Quy tắc chuyển trạng thái & Rollover | Chuyển trạng thái `WorkItem` phải tuân theo đồ thị State Machine mục 4.1. Khi đóng Sprint, toàn bộ task có trạng thái nhỏ hơn `Done` bắt buộc được chuyển sang `TargetNextSprint` (có cập nhật lại Capacity) hoặc trả về `Backlog`. |
| **BR-08** | **Kiểm soát Ngân sách (Budget Ceiling)** | Mỗi lần ghi nhận `WorkLog` (`0 < HoursSpent <= 16`), chi phí được tính bằng `HoursSpent × Developer.HourlyRate`. Nếu `Project.SpentBudget + CostAmount > Project.TotalBudget` hoặc dự án đã `Completed`/`OnHold` → Chặn và **Rollback**. |
| **BR-09** | Tự động chuyển trạng thái khi Log Work | Nếu Developer ghi nhận WorkLog vào một Task đang ở trạng thái `Todo`, hệ thống tự động chuyển Task sang `InProgress` và ghi lịch sử `WorkItemHistory` trong cùng Transaction. |
| **BR-10** | Điều kiện Đóng gói Release | Chỉ các `WorkItem` thuộc cùng dự án, đang ở trạng thái `Done` và chưa thuộc bản phát hành nào (`ReleaseId == null`) mới được đóng gói vào `ReleasePackage`. Sau khi đóng gói, toàn bộ chuyển sang `Released`. |
| **BR-11** | **Cổng Chất lượng (Staging-before-Production Gate)** | Không cho phép triển khai `ReleasePackage` lên môi trường `Production` nếu bản phát hành đó chưa có ít nhất 1 bản ghi triển khai thành công (`ResultStatus = Success`) trên môi trường `Staging` của dự án, **ngoại trừ** khi bản phát hành có chứa hạng mục loại `Hotfix` và kỹ sư kích hoạt cờ `EmergencyHotfixBypass`. |
| **BR-12** | **Khôi phục Khẩn cấp (Instant Rollback)** | Chỉ được phép Rollback trên `ServerEnvironment` đang chạy phiên bản có `PreviousReleaseId` hợp lệ trong lịch sử triển khai. Khi Rollback: (1) khôi phục server về `PreviousReleaseId`, (2) đánh dấu bản lỗi là `RolledBack`, (3) mở lại toàn bộ `WorkItem` thuộc bản lỗi về trạng thái `QAVerify` kèm nhật ký `WorkItemHistory`, (4) ghi `DeploymentRecord` loại `Rollback`. |
