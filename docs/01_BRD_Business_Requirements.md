# 01 — Tài liệu Yêu cầu Nghiệp vụ (BRD) — DevFlow ALM Lite v2

## 1. Mục tiêu & Phạm vi
**DevFlow ALM Lite** quản lý vòng đời phát triển phần mềm ở mức gọn nhẹ, tập trung đúng vào 4 khâu cốt lõi của một nhóm IT/CSE:
1. Khởi tạo dự án và quản lý danh sách công việc (`Product Backlog`).
2. Quản lý nhân sự Developer (đơn giá giờ công, quỹ giờ `Capacity`) và chu kỳ `Sprint`.
3. Giao việc vào Sprint (có chốt chặn quá tải), cập nhật trạng thái Kanban và chấm công trừ ngân sách.
4. Đóng gói bản phát hành (`Release`), kiểm duyệt `Staging → Production`, hoàn tác bản lỗi (`Rollback`) và xem KPI dự án.

**Điểm giản lược so với bản `v1-full` (git tag `v1-full`):**
- Gộp từ 10 bảng → **6 bảng** (môi trường `Staging`/`Production` nằm trực tiếp ở `Release.Status`, bỏ các bảng phụ `SprintAllocations`, `WorkItemHistories`, `ServerEnvironments`, `DeploymentRecords`).
- Rút từ 6 màn hình lồng nhau → **4 tab phẳng**, mỗi thành viên phụ trách đúng 1 tab và 1 Service.

---

## 2. Danh sách Quy tắc Nghiệp vụ (Business Rules)

| Mã | Quy tắc | Tầng kiểm tra |
| :--- | :--- | :--- |
| **BR-01** | Mã dự án (`ProjectCode`), mã nhân viên (`EmployeeCode`), mã Sprint (`SprintCode`), mã công việc (`ItemKey`) là duy nhất (viết hoa tự động). | BUS + Unique Index MySQL |
| **BR-02** | `TotalBudget > 0` và khi sửa dự án không được đặt thấp hơn `SpentBudget` hiện tại. | `ProjectBacklogService` |
| **BR-03** | Chỉ xóa dự án khi chưa có công việc, Sprint hoặc bản phát hành phụ thuộc (`DeleteBehavior.Restrict`). | `ProjectBacklogService` + MySQL |
| **BR-04** | Chỉ sửa công việc chưa `Released`; chỉ xóa công việc còn ở `Backlog` (`SprintId == null`) và chưa có `WorkLog`. `EstimatedHours` nằm trong `0.5..200`. | `ProjectBacklogService` |
| **BR-05** | `HourlyRate > 0`, `CapacityHours` trong khoảng `1..160h`. Nhân sự tạm ngưng (`IsActive == false`) không được giao việc mới. | `SprintTeamService` / `TaskBoardService` |
| **BR-06** | Sprint mới luôn ở `Planned`, `EndDate > StartDate`. Mỗi dự án **chỉ có tối đa 1 Sprint `Active`**. Chỉ đóng được Sprint đang `Active`. | `SprintTeamService` |
| **BR-07** | **Capacity Guard (Tx #3a):** Khi giao lô việc Backlog vào Sprint cho 1 Developer, nếu `Giờ đã giao + Giờ thêm > CapacityHours` → **Rollback toàn bộ lô**. | `TaskBoardService` |
| **BR-08** | **Luồng trạng thái Kanban:** Không đổi trạng thái việc `Backlog`/`Released`; không nhảy cóc trực tiếp từ `Todo` lên `Done` (phải qua `InProgress`). | `TaskBoardService` |
| **BR-09** | **Chấm công trừ ngân sách (Tx #3b):** `HoursSpent` trong `0.5..16h`, ngày không ở tương lai, chỉ chấm việc đang chạy trong Sprint. Tự cộng `ActualHours`, tự chuyển `Todo → InProgress`, trừ `SpentBudget`; vượt `TotalBudget` → **Rollback cả 3 bảng**. | `TaskBoardService` |
| **BR-10** | **Quality Gate & Release (Tx #4a / #4b):** `(ProjectId, VersionTag)` duy nhất. Chỉ đóng gói việc `Done` chưa gắn Release (tự sinh `ReleaseNotes` và chuyển việc sang `Released`). Triển khai bắt buộc đi theo thứ tự `Draft → Staging → Production`. Chỉ `Rollback` được bản đang `Production` (mở lại việc về `InProgress`). | `ReleaseReportService` |

---

## 3. Luồng Nghiệp vụ Tổng thể

```mermaid
flowchart LR
    A["TV1: Tạo Dự án\n& Backlog (Tx #1)"] --> B["TV2: Tạo Dev\n& Kích hoạt Sprint"]
    B --> C["TV3: Giao việc\nCapacity Guard (Tx #3a)"]
    C --> D["TV3: Kanban &\nWorklog 3 bảng (Tx #3b)"]
    D --> E["TV4: Đóng gói Release\nDone → Draft (Tx #4a)"]
    E --> F["TV4: Staging →\nProduction (Quality Gate)"]
    F -.->|"Lỗi PROD"| G["TV4: Rollback →\nMở lại InProgress (Tx #4b)"]
    B -.->|"Hết Sprint"| H["TV2: Đóng & Rollover\nvề Backlog (Tx #2)"]
```
