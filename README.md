# DevFlow ALM — Agile/Scrum Software Project, Developer Capacity & Release Deployment Manager

![.NET 10](https://img.shields.io/badge/.NET-10.0%20WinForms-512BD4?logo=dotnet)
![EF Core](https://img.shields.io/badge/EF%20Core-Code%20First%20%2B%20LINQ-0078D4)
![MySQL](https://img.shields.io/badge/Database-MySQL%208.0%2B-4479A1?logo=mysql&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-3--Layer%20%2B%20DI%20%2B%20Async%20%2B%20ACID-059669)

**DevFlow ALM** là hệ thống phần mềm quản trị vòng đời phát triển ứng dụng (**Application Lifecycle Management — ALM**) dành cho đội ngũ kỹ thuật phần mềm (**IT / CSE**), xây dựng bằng **C# (.NET 10 Windows Forms)** kết hợp **Entity Framework Core (Code First)**, truy vấn **LINQ** và cơ sở dữ liệu **MySQL**.

Hệ thống giải quyết trọn vẹn luồng nghiệp vụ phần mềm thực tế từ lúc khởi tạo dự án chuẩn DevOps, quản lý Product Backlog, kiểm soát tải giờ công của từng Developer khi lập Sprint (**Capacity Guard 100%**), điều phối Kanban kèm nhật ký truy vết (**Audit Trail**), ghi nhận Worklog khấu trừ ngân sách thực tế, cho đến đóng gói phiên bản (**Semantic Versioning**), kiểm duyệt cổng chất lượng (**Quality Gate Staging → Production**) và hoàn tác khẩn cấp (**Emergency Rollback**).

> **Cần đọc hiểu toàn bộ mã nguồn (kể cả khi chưa rành code C#)?** Xem ngay **[00 — Cẩm nang Giải phẫu & Đọc hiểu Toàn bộ Code DevFlow ALM từ A–Z](docs/00_Huong_Dan_Doc_Hieu_Toan_Bo_Code.md)** — giải thích từng ký hiệu C#, bản đồ 45+ file `.cs`, từng dòng LINQ / DI / 5 Transaction ACID, thuộc tính & sự kiện WinForms, và theo dấu 1 cú click xuyên suốt 4 tầng!

---

## 1. Điểm nhấn Kiến trúc Kỹ thuật

- **Kiến trúc 3 Tầng nghiêm ngặt (Three-Layer Architecture) + Shared Entities:**
  - `DevFlowALM.GUI` → chỉ tham chiếu `DevFlowALM.BUS` và `DevFlowALM.Entities` (**tuyệt đối không tham chiếu `DevFlowALM.DAL` hay `EntityFrameworkCore`**).
  - `DevFlowALM.BUS` → xử lý 12 luật nghiệp vụ (`BR-01..BR-12`), điều phối Transaction và gọi `DAL` qua `IUnitOfWorkFactory`.
  - `DevFlowALM.DAL` → `DevFlowDbContext` (Fluent API, 10 bảng), Code First Migrations, 6 Repositories (LINQ Async), Unit of Work và Idempotent Seeder.
- **Dependency Injection (DI):** Sử dụng `Microsoft.Extensions.DependencyInjection` với **Constructor Injection** xuyên suốt từ `Program.cs` (Composition Root) đến `MainForm`, 4 `UserControl`, 3 Services, `UnitOfWorkFactory` và các Repository.
- **Bất đồng bộ toàn trình (`async` / `await`):** Mọi thao tác đọc/ghi MySQL đều bất đồng bộ, kết hợp `IUnitOfWorkFactory` tạo `IServiceScope` + `DbContext` cô lập cho từng thao tác để tránh xung đột đa luồng trên WinForms.
- **ACID Multi-Table Transactions:** 5 nhóm giao dịch đa bảng đều có chốt chặn kiểm tra nghiệp vụ và hoàn tác (`RollbackTransactionAsync`) nguyên vẹn khi vi phạm.
- **Tài liệu đặc tả BA → Tech đầy đủ:** Gồm trọn bộ 6 tài liệu chuyên sâu trong thư mục [`docs/`](docs/) cùng mã nguồn chú thích tiếng Việt chi tiết ở cả 4 tầng.

```mermaid
flowchart LR
    GUI["DevFlowALM.GUI\n(WinForms MainForm + 4 UserControls)\nCHỈ gọi BUS qua Interface"]
    BUS["DevFlowALM.BUS\n(3 Services chia cho 4 TV: TV1, TV2, TV3, TV4)\nBusiness Rules BR-01..BR-12 + ACID Transactions"]
    DAL["DevFlowALM.DAL\n(UnitOfWorkFactory + 6 LINQ Repositories\n+ DevFlowDbContext + Migrations)"]
    ENT["DevFlowALM.Entities\n(10 Entities + Enums + DTOs)"]
    DB[("MySQL 8.0+\nDevFlowAlmDb\n(10 Tables)")]

    GUI -->|"Constructor DI\n(IService Interfaces)"| BUS
    BUS -->|"IUnitOfWorkFactory\n(Isolated IServiceScope)"| DAL
    DAL -->|"EF Core Code First\n+ LINQ Async"| DB
    GUI -.-> ENT
    BUS -.-> ENT
    DAL -.-> ENT
```

---

## 2. Phân công Nhóm 4 Thành viên & Danh mục Transaction Đa bảng

| Thành viên | Màn hình WinForms (`GUI`) | Service (`BUS`) | Tính năng & Nghiệp vụ chính | Giao dịch ACID Đa bảng phụ trách |
| :--- | :--- | :--- | :--- | :--- |
| **Thành viên 1 (TV1)** | `UcProjectAndBacklog` | `ProjectBacklogService` | • Quản trị Dự án & Khởi tạo chuẩn DevOps + Sửa Dự án<br>• CRUD Hồ sơ Developer & Bật/Tắt Active<br>• CRUD Product Backlog, Lọc LINQ 4 tiêu chí & Luật xóa `BR-04` | **Transaction #1 (4 bảng):** Khởi tạo đồng bộ `Projects` + 3 `ServerEnvironments` (`DEV/STAGING/PROD`) + 2 Starter `WorkItems` + `WorkItemHistories` |
| **Thành viên 2 (TV2)** | `UcSprintAndKanban` | `SprintExecutionService` | • Tạo Sprint + Khởi tạo sẵn Capacity Team & Kích hoạt Sprint (`BR-06`)<br>• Phân bổ lô Backlog vào Sprint kèm Capacity Guard (`BR-05`)<br>• Điều phối Kanban State Machine (`BR-07`) + Audit Trail<br>• Đóng Sprint & Rollover hạng mục tồn | **Transaction #2 (3 bảng):** Capacity Guard 100% — vượt 1 giờ lập tức `Rollback` cả lô<br>**Transaction #3 (4 bảng):** Đóng Sprint + Tự động Rollover Task chưa `Done` sang Sprint kế hoặc Product Backlog |
| **Thành viên 3 (TV3)** | `UcReleaseAndCosting` *(Sub-tab 2: Worklog)*<br>`UcDashboardOverview` | `ReleaseCostingService` *(Costing & Dashboard)* | • Ghi nhận Worklog & tính nhẩm chi phí realtime (`HourlyRate`)<br>• Khấu trừ Ngân sách dự án (`BR-08`) & tự động `Todo → InProgress` (`BR-09`)<br>• Dashboard KPI tổng hợp LINQ (4 thẻ KPI, trạng thái 3 Server, tải Team) | **Transaction #4 (5 bảng):** Ghi `WorkLogs` + cộng `ActualHours` + trừ `SpentBudget` (chặn vượt ngân sách) + tự động `Todo → InProgress` + Audit Trail |
| **Thành viên 4 (TV4)** | `UcReleaseAndCosting` *(Sub-tab 1: Release & Deploy)* | `ReleaseCostingService` *(Release & DevOps)* | • Đóng gói Release Package từ Task `Done` & tự sinh Release Notes (`BR-10`)<br>• Triển khai Server động (`DEV`/`STAGING`/`PROD`) kèm Quality Gate (`BR-11`) & Hotfix Bypass<br>• Rollback khẩn cấp (`BR-12`) & Nhật ký triển khai | **Transactions #5a / #5b (3 bảng):** Đóng gói Release & Deploy có Quality Gate<br>**Transaction #5c (5 bảng):** Emergency Rollback khôi phục Server, đánh dấu bản lỗi `RolledBack` & mở lại Task về `QAVerify` |

---

## 3. Hình ảnh Giao diện Thực tế (WinForms .NET 10)

| TV3: Dashboard Tổng quan KPI & Hạ tầng Server | TV1: Product Backlog & Lọc LINQ Đa tiêu chí |
| :---: | :---: |
| ![Dashboard KPI](docs/screenshots/01_dashboard.png) | ![Product Backlog](docs/screenshots/02_backlog.png) |
| **TV1: Quản trị Dự án (Bootstrap Tx #1) & Nhân sự Developer** | **TV2: Lập Sprint, Capacity Guard (Tx #2) & Kanban (Tx #3)** |
| ![Projects and Developers](docs/screenshots/03_projects_devs.png) | ![Sprint and Kanban](docs/screenshots/04_sprint_kanban.png) |
| **TV4: Đóng gói Release, Quality Gate & Emergency Rollback** | **TV3: Ghi nhận Worklog Timesheet & Khấu trừ Ngân sách (Tx #4)** |
| ![Release and Servers](docs/screenshots/05_release_servers.png) | ![Worklog Costing](docs/screenshots/06_worklog_costing.png) |

---

## 4. Hướng dẫn Cài đặt & Khởi chạy Đầy đủ

### Yêu cầu môi trường (Prerequisites)
1. **Hệ điều hành:** Windows 10 / Windows 11 (x64) — bắt buộc vì ứng dụng giao diện dùng `net10.0-windows` (Windows Forms).
2. **.NET 10 SDK:** Tải và cài đặt tại [dotnet.microsoft.com/download/dotnet/10.0](https://dotnet.microsoft.com/download/dotnet/10.0). Kiểm tra bằng lệnh:
   ```powershell
   dotnet --version
   ```
3. **MySQL Server 8.0+:** Đang chạy tại `localhost:3306` (có thể dùng MySQL Installer, XAMPP/Laragon hoặc Docker).
   - *Không cần tự tạo database hay bảng thủ công* — ứng dụng sẽ tự động chạy EF Core Code First Migration để tạo cơ sở dữ liệu `DevFlowAlmDb` (10 bảng) và nạp sẵn dữ liệu mẫu (2 dự án, 5 Developer, 4 Sprint, 12 WorkItem, 6 môi trường Server, 1 bản phát hành `v1.0.0`).
4. **IDE (tùy chọn):** Visual Studio 2022 / 2026 (có workload *.NET desktop development*) hoặc chạy trực tiếp qua PowerShell / Terminal.

---

### Bước 1: Clone mã nguồn về máy

```powershell
git clone https://github.com/MKII3184/DevFlowALM.git
cd DevFlowALM
```

---

### Bước 2: Cấu hình chuỗi kết nối MySQL

Bạn có **2 cách** cấu hình (chọn 1 trong 2):

#### Cách A — Sửa trực tiếp `App.config` (Đơn giản nhất cho chạy thử / chấm bài)
Mở 2 tệp sau và thay `YOUR_MYSQL_PASSWORD` bằng mật khẩu MySQL trên máy bạn (sửa `port` / `user` nếu khác mặc định `3306` / `root`):
- [`DevFlowALM.GUI/App.config`](DevFlowALM.GUI/App.config)
- [`DevFlowALM.Verifier/App.config`](DevFlowALM.Verifier/App.config) *(nếu bạn muốn chạy thêm bộ kiểm thử tự động)*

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

#### Cách B — Dùng `App.local.config` hoặc biến môi trường (Khuyên dùng khi làm việc nhóm để không đẩy mật khẩu lên Git)
- Tạo tệp `DevFlowALM.GUI/App.local.config` (và `DevFlowALM.Verifier/App.local.config`) với nội dung XML giống hệt trên kèm mật khẩu thật. Tệp `**/App.local.config` đã được đưa vào `.gitignore` và tự động sao chép khi build.
- Hoặc đặt biến môi trường trong phiên PowerShell hiện tại:
  ```powershell
  $env:DEVFLOW_MYSQL_CONN = "server=localhost;port=3306;database=DevFlowAlmDb;user=root;password=MAT_KHAU_MYSQL_CUA_BAN;"
  ```

---

### Bước 3: Khôi phục gói NuGet, Build & Chạy ứng dụng WinForms

#### Cách 1: Chạy bằng dòng lệnh (PowerShell / Terminal)
```powershell
# 1. Tải toàn bộ gói NuGet
dotnet restore DevFlowALM.sln

# 2. Biên dịch kiểm tra (kỳ vọng: 0 Warning, 0 Error)
dotnet build DevFlowALM.sln -c Release

# 3. Khởi chạy ứng dụng Windows Forms (tự động Migrate + Seed dữ liệu mẫu)
dotnet run --project DevFlowALM.GUI/DevFlowALM.GUI.csproj
```

#### Cách 2: Chạy bằng Visual Studio
1. Mở tệp giải pháp [`DevFlowALM.sln`](DevFlowALM.sln).
2. Trong **Solution Explorer**, chuột phải vào project **`DevFlowALM.GUI`** → chọn **Set as Startup Project**.
3. Nhấn **F5** (hoặc **Ctrl + F5**) để biên dịch và mở ứng dụng.

---

### Bước 4: Chạy bộ Kiểm thử Tích hợp Tự động (9/9 Test Cases trên MySQL thật)

Project `DevFlowALM.Verifier` kiểm chứng tự động toàn bộ Migration, Seed bất biến, lọc LINQ và cả 5 nhóm Transaction đa bảng (`Commit` & `Rollback`), sau đó tự động dọn sạch dữ liệu test tạm `PRJ-TEST-AUTO`:

```powershell
dotnet run --project DevFlowALM.Verifier/DevFlowALM.Verifier.csproj
```

Kết quả mong đợi:
```text
[PASS #01] TC-01: Migration & Seed bất biến (Chạy 2 lần có 2 dự án, 5 Developers).
[PASS #02] TC-02 (TV1 Transaction #1): Bootstrap tạo nguyên tử 1 Project + 3 ServerEnvironments + 2 Starter WorkItems.
[PASS #03] TC-03 (TV1 LINQ & BR-04): Lọc đa tiêu chí Backlog chính xác & xóa Backlog hợp lệ thành công.
[PASS #04] TC-04 (TV2 Transaction #2 Rollback): Capacity Guard chặn 27h > 20h & Rollback toàn bộ 2 Task nguyên vẹn!
[PASS #05] TC-05 (TV2 Transaction #2 Commit): Phân bổ hợp lệ cập nhật đúng AllocatedHours = 27h/30h.
[PASS #06] TC-06/08/09 (TV3 Transaction #4 + BR-08/09): Worklog trừ đúng 4,000,000đ, tự chuyển Todo->InProgress & Rollback khi vượt ngân sách 5,000,000đ!
[PASS #07] TC-07 (TV2 Transaction #3 Rollover): Đóng Sprint 01 & tự động chuyển 1 Task tồn (TST-102, 12h) sang Sprint 02!
[PASS #08] TC-10 (TV4 Quality Gate BR-11): Đã chặn triển khai thẳng v1.0.0 lên PRODUCTION khi chưa qua STAGING!
[PASS #09] TC-11 (TV4 Transaction #5c Rollback): PRODUCTION hoàn tác tức thì v2.0.0 -> v1.0.0 & mở lại TST-101 về QAVerify!

  TỔNG KẾT: 9/9 TEST CASES ĐẠT 100% TRÊN MYSQL THẬT!
```

---

### Tham khảo lệnh EF Core Code First Migration CLI (Tùy chọn)

Ứng dụng đã tự động chạy `Database.MigrateAsync()` khi khởi động. Tuy nhiên, nếu bạn chỉnh sửa Entity và muốn sinh Migration mới bằng dòng lệnh (nhờ `DevFlowDesignTimeDbContextFactory` nằm trực tiếp trong `DAL`):

```powershell
# Cài công cụ dotnet-ef (chỉ cần chạy 1 lần nếu máy chưa có)
dotnet tool install --global dotnet-ef

# Sinh Migration mới trong project DevFlowALM.DAL
dotnet ef migrations add <TenMigrationMoi> --project DevFlowALM.DAL --startup-project DevFlowALM.DAL

# Cập nhật schema lên MySQL thủ công
dotnet ef database update --project DevFlowALM.DAL --startup-project DevFlowALM.DAL
```

---

### Xử lý lỗi thường gặp (Troubleshooting)

| Triệu chứng | Nguyên nhân | Cách khắc phục |
| :--- | :--- | :--- |
| Báo *"Chưa cấu hình mật khẩu MySQL"* | Chuỗi kết nối vẫn còn chữ `YOUR_MYSQL_PASSWORD` | Cập nhật mật khẩu thật trong `DevFlowALM.GUI/App.config` (hoặc tạo `App.local.config`). |
| `Unable to connect to any of the specified MySQL hosts` | Dịch vụ MySQL chưa khởi động hoặc chạy khác cổng `3306` | Mở `services.msc` khởi động `MySQL80` (hoặc XAMPP/Docker) và kiểm tra đúng `port=` trong `App.config`. |
| `Access denied for user 'root'@'localhost'` | Sai tài khoản hoặc mật khẩu MySQL | Kiểm tra lại `user=` và `password=` trong `App.config` bằng MySQL Workbench / CLI. |
| Lỗi không mở được ứng dụng trên máy khác | Máy chưa cài `.NET 10 Windows Desktop Runtime` | Cài đặt [.NET 10 SDK hoặc Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0). |

---

## 5. Cấu trúc Thư mục & Bộ Tài liệu Đặc tả (BA → Tech)

```text
DevFlowALM/
├── DevFlowALM.sln                 # Solution chính gom toàn bộ 5 project
├── DevFlowALM.Entities/           # Tầng 1: 10 Domain Entities, Enums & DTOs
├── DevFlowALM.DAL/                # Tầng 2: DbContext (Fluent API), Migrations, 6 Repositories, UnitOfWorkFactory, Seeder
├── DevFlowALM.BUS/                # Tầng 3: 3 Business Services (TV1/TV2/TV3/TV4), Validation & ACID Transactions
├── DevFlowALM.GUI/                # Tầng 4: WinForms Composition Root (DI), MainForm & 4 UserControls
├── DevFlowALM.Verifier/           # Bộ kiểm thử tích hợp tự động 9/9 test cases trên MySQL thật
└── docs/                          # Cẩm nang đọc hiểu code (00) + 6 tài liệu đặc tả BA -> Tech & ảnh giao diện
    ├── 00_Huong_Dan_Doc_Hieu_Toan_Bo_Code.md
    ├── 01_BRD_Business_Requirements.md
    ├── 02_SRS_UseCase_And_Team_Allocation.md
    ├── 03_UI_UX_Controls_And_Events_Spec.md
    ├── 04_Technical_Architecture_DI_Async_Transaction.md
    ├── 05_Database_ERD_And_Data_Dictionary.md
    ├── 06_Testing_And_Oral_Defense_Guide.md
    └── screenshots/
```

### Đọc nhanh Bộ Tài liệu Giải phẫu Code & Đặc tả
0. **[00 — Cẩm nang Giải phẫu & Đọc hiểu Toàn bộ Code từ A–Z](docs/00_Huong_Dan_Doc_Hieu_Toan_Bo_Code.md):** Giải mã ký hiệu C# cơ bản, bản đồ toàn bộ file `.cs`, luồng khởi động `F5`, giải phẫu code từng tầng (`Entities`, `DAL`, `BUS`, `GUI`), 5 giao dịch ACID, thuộc tính/sự kiện WinForms và theo dấu 1 cú click chuột xuyên suốt 4 tầng.
1. **[01 — Business Requirements Document (BRD)](docs/01_BRD_Business_Requirements.md):** Bài toán nghiệp vụ, phạm vi hệ thống và 12 quy tắc nghiệp vụ (`BR-01..BR-12`).
2. **[02 — SRS, Use Cases & Phân công 4 Thành viên](docs/02_SRS_UseCase_And_Team_Allocation.md):** Đặc tả Use Case, luồng chính/luồng ngoại lệ và bảng chia công việc minh bạch.
3. **[03 — Đặc tả Giao diện WinForms, Thuộc tính & Sự kiện](docs/03_UI_UX_Controls_And_Events_Spec.md):** Giải thích chi tiết từng Control WinForms, thuộc tính cốt lõi và luồng xử lý sự kiện.
4. **[04 — Kiến trúc Kỹ thuật: 3-Layer, DI, Async & ACID Transactions](docs/04_Technical_Architecture_DI_Async_Transaction.md):** Thiết kế tầng, cơ chế `UnitOfWorkFactory` cô lập `DbContext` và sơ đồ 5 giao dịch đa bảng.
5. **[05 — Sơ đồ ERD & Từ điển Cơ sở dữ liệu MySQL](docs/05_Database_ERD_And_Data_Dictionary.md):** Sơ đồ quan hệ 10 bảng, khóa ngoại `Restrict`, Unique Index và kiểu dữ liệu `decimal(18,2)`.
6. **[06 — Kiểm thử & Cẩm nang Vấn đáp 1-1](docs/06_Testing_And_Oral_Defense_Guide.md):** Kịch bản kiểm thử, câu hỏi trọng tâm theo từng thành viên và checklist demo.
