# 06 — Kiểm thử Tự động & Cẩm nang Vấn đáp 1-1 (Lite v2)

## 1. Bộ Kiểm thử Tự động (`DevFlowALM.Verifier`)
Chạy trực tiếp trên MySQL thật (tạo dự án test tạm `PRJ-TEST-LITE`, khôi phục nguyên trạng `DEV-04` và tự dọn sạch sau khi chạy):

```powershell
dotnet run --project DevFlowALM.Verifier/DevFlowALM.Verifier.csproj
```

| # | Kịch bản kiểm chứng | Thành viên | Kết quả kỳ vọng |
| :--- | :--- | :--- | :--- |
| **#1** | Migration & Seed bất biến (gọi `InitializeSystemAsync` 2 lần) | Chung | `2 dự án, 4 nhân sự` (không nhân đôi) |
| **#2** | **Tx #1:** Tạo Dự án + 1 công việc mẫu | TV1 | Có đúng 1 `WorkItem` khởi đầu |
| **#3** | Lọc LINQ theo `WorkItemStatus` & từ khóa | TV1 | Trả đúng `TL-01` |
| **#4** | **Tx #3a (Rollback):** Giao `12h + 15h = 27h > 20h` | TV3 | Chặn quá tải & trả cả 2 task nguyên vẹn về Backlog |
| **#5** | **Tx #3b (Commit + Rollback):** Chấm `8h × 500k = 4tr`, sau đó chấm `4h × 500k = 2tr` (tổng `6tr > 5tr`) | TV3 | Trừ đúng `4.000.000đ` và Rollback lần vượt ngân sách |
| **#6** | **Quality Gate & Tx #4b:** Deploy thẳng `Draft → Prod` bị chặn; đi qua `Staging → Prod` rồi `Rollback` | TV4 | Chặn nhảy cóc & mở lại `TL-01` về `InProgress` |
| **#7** | **Tx #2 (Rollover):** Đóng Sprint đang `Active` | TV2 | Tự trả `1` việc chưa `Done` về `Backlog` |

---

## 2. Câu hỏi Trọng tâm Vấn đáp 1-1 Theo Từng Thành viên

- **Câu chung cho cả nhóm:**
  1. *Chứng minh mô hình 3 tầng?* → Mở `DevFlowALM.GUI.csproj`, chỉ rõ không có tham chiếu `DAL` hay `EntityFrameworkCore`.
  2. *DI triển khai ở đâu?* → Mở `Program.cs` → `AddDevFlowApplication()` → constructor `[ActivatorUtilitiesConstructor]` của 4 `UserControl` & `MainForm`.
  3. *Vì sao dùng `IUnitOfWorkFactory` thay vì inject trực tiếp `DbContext`?* → Tránh lỗi *concurrent operation* khi chạy `async`/`await` trên WinForms; mỗi thao tác có `IServiceScope` + `DbContext` riêng và tự giải phóng bằng `await using`.
- **TV1:** Trình bày `ProjectBacklogService.CreateProjectAsync` (**Tx #1** 2 bảng), cách nút `Lưu` tự phân biệt thêm/sửa, và hàm lọc LINQ `GetFilteredAsync`.
- **TV2:** Giải thích ràng buộc tối đa 1 Sprint `Active`/dự án, cách tính cột `Đã giao` bằng LINQ, và `CloseSprintAndRolloverAsync` (**Tx #2** 2 bảng).
- **TV3:** Demo trực tiếp **Tx #3a** (chọn 2 task vượt `CapacityHours` → Rollback cả lô), quy tắc Kanban chặn `Todo → Done`, và **Tx #3b** (3 bảng `WorkLogs` + `WorkItems` + `Projects` kèm Rollback khi vượt ngân sách).
- **TV4:** Demo **Tx #4a** đóng gói task `Done` (tự sinh `ReleaseNotes`), Quality Gate chặn nhảy cóc `Draft → Production`, **Tx #4b** Rollback bản lỗi về `InProgress`, và truy vấn LINQ tổng hợp 3 thẻ KPI.

---

## 3. Checklist Demo Nhanh (3 Phút)
1. Mở `PRJ-CLOUD`: kiểm tra Header hiện ngân sách `7.500.000 / 120.000.000 đ (6,2%)`.
2. **Tab 1 (TV1):** Lọc `Backlog` / tìm `"Circuit"` → thử bấm `Mới` + nhập dự án kèm checkbox việc mẫu → `Lưu`.
3. **Tab 2 (TV2):** Xem `CLD-SP01` (`Active`) và quỹ giờ từng Dev (`DEV-02`: 28/40h).
4. **Tab 3 (TV3):** Thử giao `CLD-05` (18h) + `CLD-06` (14h) cho `DEV-02` (chỉ còn 12h) → chứng minh **Rollback Capacity Guard**! Sau đó chọn `CLD-04`, chấm công `1h` → Header tự tăng chi phí.
5. **Tab 4 (TV4):** Tick `CLD-02` (`Done`) → `Đóng gói` → thử bấm `Lên Production` ngay (bị chặn Quality Gate) → bấm `Lên Staging` → `Lên Production` → thử `Rollback`.
6. Thu nhỏ cửa sổ xuống nhỏ nhất: kéo thanh cuộn ngang & dọc để cho thấy giao diện không mất nút hay cột.
