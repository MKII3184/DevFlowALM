# DevFlow ALM Lite — Quản lý Dự án Phần mềm (6 Bảng • 4 Màn hình • 4 Thành viên)

![.NET 10](https://img.shields.io/badge/.NET-10.0%20WinForms-512BD4?logo=dotnet)
![EF Core](https://img.shields.io/badge/EF%20Core-Code%20First%20%2B%20LINQ-0078D4)
![MySQL](https://img.shields.io/badge/Database-MySQL%208.0%2B-4479A1?logo=mysql&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-3--Layer%20%2B%20DI%20%2B%20Async%20%2B%20ACID-059669)

**DevFlow ALM Lite** là phiên bản tinh gọn của hệ thống quản lý vòng đời phát triển phần mềm (**Application Lifecycle Management — ALM**), xây dựng bằng **C# (.NET 10 WinForms)**, **EF Core Code First + LINQ** và **MySQL (`DevFlowAlmDb`)**.

Phiên bản này được tối giản mạnh từ bản đầy đủ **10 bảng / 6 màn hình lồng nhau** xuống còn **6 bảng / 4 tab phẳng**, tuân thủ nguyên tắc **1 thành viên = 1 màn hình (`UserControl`) + 1 `Service` + ít nhất 1 `Transaction` đa bảng**, dễ kéo thả trong Visual Studio Designer và tra luồng cực nhanh bằng `F12` / `Ctrl+F12`.

> **Muốn xem lại bản cũ 10 bảng (v1)?** Toàn bộ mã nguồn & đặc tả cũ đã được lưu tại git tag `v1-full` (`git checkout v1-full`).

---

## 1. Kiến trúc 3 Tầng + DI + Async + ACID

- **`DevFlowALM.GUI`** → Chỉ tham chiếu `DevFlowALM.BUS` và `DevFlowALM.Entities` (**không** tham chiếu `DevFlowALM.DAL` hay `EntityFrameworkCore`). Toàn bộ control & sự kiện có tên (`btn.Click += Btn..._Click;`) nằm trực tiếp trong `*.Designer.cs` để nháy đúp trong VS Designer nhảy thẳng vào hàm xử lý thật.
- **`DevFlowALM.BUS`** → 4 Service độc lập (`ProjectBacklogService`, `SprintTeamService`, `TaskBoardService`, `ReleaseReportService`), mỗi người sở hữu trọn vẹn 1 file Service.
- **`DevFlowALM.DAL`** → `DevFlowDbContext` (**6 bảng**), migration `InitialLiteSchema`, 6 Repository ngắn gọn (LINQ async), `UnitOfWorkFactory` tạo `IServiceScope` cô lập cho từng thao tác.
- **`DevFlowALM.Entities`** → 6 Entity (`Project`, `Developer`, `Sprint`, `WorkItem`, `WorkLog`, `Release`), Enums và DTOs.

```mermaid
flowchart LR
    GUI["DevFlowALM.GUI\nMainForm + 4 UserControl phẳng\n(Mỗi TV 1 Tab)"]
    BUS["DevFlowALM.BUS\n4 Service độc lập\n(Mỗi TV 1 Service)"]
    DAL["DevFlowALM.DAL\nUnitOfWorkFactory + 6 Repo\nDevFlowDbContext"]
    ENT["DevFlowALM.Entities\n6 Entities + Enums + DTOs"]
    DB[("MySQL 8.0+\nDevFlowAlmDb\n(6 Bảng)")]

    GUI -->|"Constructor DI\n(IService)"| BUS
    BUS -->|"IUnitOfWorkFactory"| DAL
    DAL -->|"EF Core Code First\nLINQ Async"| DB
    GUI -.-> ENT
    BUS -.-> ENT
    DAL -.-> ENT
```

---

## 2. Phân công Nhóm 4 Thành viên (1 TV = 1 Tab + 1 Service)

| Thành viên | Tab WinForms (`GUI/Controls`) | Service (`BUS/Services`) | Tính năng chính | Transaction ACID đa bảng |
| :--- | :--- | :--- | :--- | :--- |
| **TV1** | `UcProjectBacklog` | `ProjectBacklogService` | CRUD Dự án (`Mới`/`Lưu`/`Xóa`), CRUD Product Backlog, lọc LINQ theo trạng thái & từ khóa | **Tx #1 (2 bảng):** Tạo `Projects` + tùy chọn 1 `WorkItem` mẫu |
| **TV2** | `UcSprintTeam` | `SprintTeamService` | CRUD Developer (`Mới`/`Lưu`/`Bật/Tắt`), tạo/kích hoạt Sprint (tối đa 1 Active/dự án) | **Tx #2 (2 bảng):** Đóng `Sprints` + tự trả `WorkItems` chưa `Done` về Backlog (Rollover) |
| **TV3** | `UcTaskBoard` | `TaskBoardService` | Giao việc Backlog vào Sprint, đổi trạng thái Kanban, chấm công Worklog | **Tx #3a:** Capacity Guard (chặn quá tải giờ công theo LINQ)<br>**Tx #3b (3 bảng):** Ghi `WorkLogs` + cộng `WorkItems.ActualHours` + trừ `Projects.SpentBudget` (tự `Todo → InProgress`, Rollback khi vượt ngân sách) |
| **TV4** | `UcReleaseReport` | `ReleaseReportService` | Đóng gói Release từ Task `Done`, Quality Gate `Staging → Production`, Dashboard 3 thẻ KPI | **Tx #4a (2 bảng):** Tạo `Releases` + gắn `WorkItems`<br>**Tx #4b (2 bảng):** Rollback `Releases` + mở lại `WorkItems` về `InProgress` |

---

## 3. Giao diện Thực tế (4 Tab phẳng)

| TV1: Dự án & Backlog | TV2: Nhân sự & Sprint |
| :---: | :---: |
| ![TV1 Project Backlog](docs/screenshots/01_tv1_project_backlog.png) | ![TV2 Team Sprint](docs/screenshots/02_tv2_team_sprint.png) |
| **TV3: Giao việc & Worklog** | **TV4: Phát hành & KPI** |
| ![TV3 Task Worklog](docs/screenshots/03_tv3_task_worklog.png) | ![TV4 Release KPI](docs/screenshots/04_tv4_release_kpi.png) |

---

## 4. Hướng dẫn Cài đặt & Chạy nhanh

### Yêu cầu
- Windows 10/11 (x64)
- **.NET 10 SDK** (`dotnet --version`)
- **MySQL 8.0+** đang chạy tại `localhost:3306`

### Bước 1: Clone repo
```powershell
git clone https://github.com/MKII3184/DevFlowALM.git
cd DevFlowALM
```

### Bước 2: Cấu hình MySQL
Chọn 1 trong 2 cách:
- **Cách 1 (Khuyên dùng khi làm nhóm):** Tạo `DevFlowALM.GUI/App.local.config` (và `DevFlowALM.Verifier/App.local.config` nếu chạy test). File `**/App.local.config` đã có trong `.gitignore` nên không bao giờ bị đẩy mật khẩu lên Git.
- **Cách 2:** Sửa trực tiếp `YOUR_MYSQL_PASSWORD` trong [`DevFlowALM.GUI/App.config`](DevFlowALM.GUI/App.config) và [`DevFlowALM.Verifier/App.config`](DevFlowALM.Verifier/App.config).

```xml
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
  <connectionStrings>
    <add name="DevFlowAlmConnection"
         connectionString="server=localhost;port=3306;database=DevFlowAlmDb;user=root;password=MAT_KHAU_MYSQL_CUA_BAN;"
         providerName="MySql.Data.MySqlClient" />
  </connectionStrings>
</configuration>
```

Hoặc đặt biến môi trường trong PowerShell hiện tại:
```powershell
$env:DEVFLOW_MYSQL_CONN = "server=localhost;port=3306;database=DevFlowAlmDb;user=root;password=MAT_KHAU_MYSQL_CUA_BAN;"
```

### Bước 3: Build & Chạy ứng dụng
```powershell
dotnet restore DevFlowALM.sln
dotnet build DevFlowALM.sln -c Release
dotnet run --project DevFlowALM.GUI/DevFlowALM.GUI.csproj
```
*(Khi chạy lần đầu, app tự chạy migration `InitialLiteSchema` tạo **6 bảng** và seed dữ liệu mẫu: 2 dự án `PRJ-CLOUD`/`PRJ-SHOP`, 4 developer `DEV-01..04`, 2 sprint, 1 release `v1.0.0`, 7 work item, 2 worklog.)*

Hoặc mở [`DevFlowALM.sln`](DevFlowALM.sln) bằng Visual Studio → đặt **`DevFlowALM.GUI`** làm *Startup Project* → nhấn **F5**.

### Bước 4: Chạy kiểm thử tự động (7/7 trên MySQL thật)
```powershell
dotnet run --project DevFlowALM.Verifier/DevFlowALM.Verifier.csproj
```

Kết quả mong đợi:
```text
[PASS #1] Seed bất biến: 2 dự án, 4 nhân sự.
[PASS #2] TV1 Transaction #1: Tạo Dự án + 1 công việc mẫu.
[PASS #3] TV1 LINQ lọc chính xác từ khóa & trạng thái.
[PASS #4] TV3 Transaction #3a (Rollback): Chặn quá tải 27h > 20h và hoàn tác cả 2 task.
[PASS #5] TV3 Transaction #3b: Trừ đúng 4.000.000đ & Rollback khi vượt ngân sách 5.000.000đ.
[PASS #6] TV4 Quality Gate & Rollback Transaction #4b: Chặn nhảy cóc lên Prod và mở lại task về InProgress.
[PASS #7] TV2 Transaction #2: Đóng Sprint & tự trả 1 task chưa Done về Backlog.

  TỔNG KẾT: 7/7 TEST CASES ĐẠT 100%!
```

---

## 5. Cấu trúc thư mục

```text
DevFlowALM/
├── DevFlowALM.sln
├── DevFlowALM.Entities/   # 6 Entities: Project, Developer, Sprint, WorkItem, WorkLog, Release
├── DevFlowALM.DAL/        # DbContext, InitialLiteSchema migration, 6 Repos, UnitOfWorkFactory, Seed
├── DevFlowALM.BUS/        # 4 Services độc lập (TV1..TV4)
├── DevFlowALM.GUI/        # MainForm + 4 UserControl phẳng (*.Designer.cs chuẩn VS)
├── DevFlowALM.Verifier/   # Bộ kiểm thử tự động 7/7 trên MySQL thật
└── docs/
    ├── 00_Huong_Dan_Doc_Hieu_Toan_Bo_Code.md
    ├── 01_BRD_Business_Requirements.md
    ├── 02_SRS_UseCase_And_Team_Allocation.md
    ├── 03_UI_UX_Controls_And_Events_Spec.md
    ├── 04_Technical_Architecture_DI_Async_Transaction.md
    ├── 05_Database_ERD_And_Data_Dictionary.md
    ├── 06_Testing_And_Oral_Defense_Guide.md
    └── screenshots/       # 4 ảnh chụp giao diện Lite v2
```

### Đọc nhanh Bộ Tài liệu Lite v2
0. [00 — Cẩm nang Đọc hiểu Toàn bộ Code](docs/00_Huong_Dan_Doc_Hieu_Toan_Bo_Code.md)
1. [01 — Business Requirements Document (BRD)](docs/01_BRD_Business_Requirements.md)
2. [02 — SRS, Use Cases & Phân công 4 Thành viên](docs/02_SRS_UseCase_And_Team_Allocation.md)
3. [03 — Đặc tả Giao diện WinForms, Thuộc tính & Sự kiện](docs/03_UI_UX_Controls_And_Events_Spec.md)
4. [04 — Kiến trúc Kỹ thuật: 3-Layer, DI, Async & ACID Transactions](docs/04_Technical_Architecture_DI_Async_Transaction.md)
5. [05 — Sơ đồ ERD & Từ điển CSDL MySQL (6 Bảng)](docs/05_Database_ERD_And_Data_Dictionary.md)
6. [06 — Kiểm thử Tự động & Cẩm nang Vấn đáp 1-1](docs/06_Testing_And_Oral_Defense_Guide.md)

---

## 6. Xử lý lỗi nhanh

| Triệu chứng | Cách khắc phục |
| :--- | :--- |
| *"Chưa cấu hình mật khẩu MySQL"* | Điền mật khẩu thật vào `App.local.config` hoặc `App.config`. |
| `Unable to connect to any of the specified MySQL hosts` | Bật dịch vụ MySQL (`MySQL80` / XAMPP / Laragon) và kiểm tra đúng `port=3306`. |
| `Access denied for user 'root'@'localhost'` | Kiểm tra lại `user` / `password` trong chuỗi kết nối. |
| Đang dùng DB cũ 10 bảng từ `v1-full` | Chạy `dotnet ef database drop --force --project DevFlowALM.DAL --startup-project DevFlowALM.DAL` rồi mở app lại để tự tạo schema 6 bảng mới. |
