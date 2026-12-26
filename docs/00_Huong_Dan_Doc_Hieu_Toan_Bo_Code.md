> **Lưu ý:** Tài liệu này mô tả bản đầy đủ **v1-full (10 bảng)** — xem mã nguồn cũ bằng `git checkout v1-full`. Bản **Lite v2 (6 bảng / 4 tab / 4 thành viên)** hiện tại xem tại [`README.md`](../README.md).

# Cẩm nang Giải phẫu & Đọc hiểu Toàn bộ Code DevFlow ALM (Từ A–Z cho Người Chưa Biết Code)

> **Mục tiêu của tài liệu này:**
> Giúp bạn — **kể cả khi bạn chưa biết viết code C#** — có thể mở bất kỳ tệp `.cs` nào trong thư mục `DevFlowALM` lên và hiểu ngay:
> 1. Từng ký hiệu lạ (`?`, `=>`, `??`, `async/await`, `await using`, `[Key]`, `interface`) nghĩa là gì.
> 2. Dự án có hơn 45 tệp code — **mỗi tệp làm nhiệm vụ gì**, và khi bấm `F5` thì **dòng code nào chạy đầu tiên**.
> 3. Giải phẫu từng dòng code thật ở cả **4 tầng** (`Entities` → `DAL` → `BUS` → `GUI`): Entity/DTO, EF Core/LINQ, UnitOfWork/DI, 5 Giao dịch ACID đa bảng, và Thuộc tính/Sự kiện WinForms.
> 4. Theo dấu trọn vẹn **1 cú bấm chuột** đi xuyên từ màn hình WinForms xuống MySQL rồi quay ngược lại cập nhật giao diện.

---

## Mục lục 7 Chương
- [Chương 1 — "Bảng Chữ Cái" Đọc Code C# Trong 5 Phút](#chương-1--bảng-chữ-cái-đọc-code-c-trong-5-phút)
- [Chương 2 — Bản Đồ Toàn Bộ Mã Nguồn & Luồng Khởi Động Khi Nhấn `F5`](#chương-2--bản-đồ-toàn-bộ-mã-nguồn--luồng-khởi-động-khi-nhấn-f5)
- [Chương 3 — Giải Phẫu Code Tầng 1 (`DevFlowALM.Entities`): Khuôn Bảng & Hộp DTO](#chương-3--giải-phẫu-code-tầng-1-devflowalmentities-khuôn-bảng--hộp-dto)
- [Chương 4 — Giải Phẫu Code Tầng 2 (`DevFlowALM.DAL`): EF Core, LINQ & Unit of Work](#chương-4--giải-phẫu-code-tầng-2-devflowalmdal-ef-core-linq--unit-of-work)
- [Chương 5 — Giải Phẫu Code Tầng 3 (`DevFlowALM.BUS`): Từng Dòng 5 Giao Dịch ACID (TV1 / TV2 / TV3 / TV4)](#chương-5--giải-phẫu-code-tầng-3-devflowalmbus-từng-dòng-5-giao-dịch-acid-tv1--tv2--tv3--tv4)
- [Chương 6 — Giải Phẫu Code Tầng 4 (`DevFlowALM.GUI`): Thuộc Tính Control, Sự Kiện & 5 Kỹ Thuật WinForms](#chương-6--giải-phẫu-code-tầng-4-devflowalmgui-thuộc-tính-control-sự-kiện--5-kỹ-thuật-winforms)
- [Chương 7 — Theo Dấu 1 Cú Click Chuột Xuyên Suốt 4 Tầng (Từ Đầu Đến Cuối)](#chương-7--theo-dấu-1-cú-click-chuột-xuyên-suốt-4-tầng-từ-đầu-đến-cuối)

---

## Chương 1 — "Bảng Chữ Cái" Đọc Code C# Trong 5 Phút

Trước khi mở bất kỳ file `.cs` nào, bạn chỉ cần thuộc bảng "dịch ký hiệu" dưới đây — **95% ký hiệu xuất hiện trong toàn dự án đều nằm gọn trong bảng này**:

| Ký hiệu / Từ khóa trong code | Đọc ra tiếng Việt đời thường | Ví dụ có thật trong dự án `DevFlowALM` |
| :--- | :--- | :--- |
| `using ...;` | *"Cho tôi mượn bộ đồ nghề ở ngăn tủ kia"* | `using DevFlowALM.BUS.Interfaces;` = mượn các bản hợp đồng của tầng BUS |
| `namespace ...;` | *"Địa chỉ nhà của file code này"* (để không trùng tên lớp) | `namespace DevFlowALM.GUI.Controls;` |
| `public class A : UserControl` | Định nghĩa khuôn `A` **kế thừa** (`:`) mọi khả năng của `UserControl` (màn hình con WinForms) | `public partial class UcSprintAndKanban : UserControl` |
| `partial class` | **1 lớp nhưng tách thành 2 file** để dễ quản lý: 1 file vẽ khung nền (`*.Designer.cs`) và 1 file viết logic (`*.cs`) | `MainForm.Designer.cs` + `MainForm.cs` ghép lại thành 1 `MainForm` |
| `interface I...` | **Bản hợp đồng** chỉ liệt kê *tên hàm phải có*, không viết ruột bên trong (tên luôn bắt đầu bằng chữ `I`) | `IProjectBacklogService` (hợp đồng) ← `ProjectBacklogService` (người làm thật) |
| `private readonly ... _service;` | Biến nội bộ (`private`), tên bắt đầu bằng gạch dưới `_`, chỉ được gán 1 lần trong Constructor (`readonly`) rồi khóa cứng không cho sửa nhầm | `private readonly IUnitOfWorkFactory _uowFactory;` |
| `public int ProjectId { get; set; }` | **Thuộc tính (Property)**: cho phép bên ngoài đọc (`get`) và gán giá trị (`set`) | `item.Title = "Sửa lỗi";` |
| Dấu hỏi `?` sau kiểu dữ liệu | **Cho phép để trống (`null`)** | `int? SprintId` = lúc mới tạo ở Backlog chưa vào Sprint nào nên `SprintId` bằng `null` |
| `null!` | *"Trình biên dịch cứ yên tâm, lát nữa vào hàm `BuildLayout()` tôi chắc chắn sẽ tạo mới biến này, không để trống đâu!"* | `private DataGridView _dgvBacklog = null!;` |
| `?.` (chấm hỏi) | **Gọi an toàn**: nếu phía trước bị rỗng (`null`) thì dừng êm, không làm sập phần mềm | `a.Developer?.FullName` = nếu có `Developer` thì lấy `FullName`, không thì thôi |
| `??` (hai dấu hỏi) | **Giá trị dự phòng**: nếu vế trái bị `null` thì lấy vế phải thay thế | `a.Sprint?.SprintName ?? "(Product Backlog)"` |
| `=>` (mũi tên) | **Viết tắt hàm 1 dòng** hoặc **điều kiện lọc LINQ** (*"với mỗi phần tử `w`, xét điều kiện..."*) | `where w => w.ProjectId == projectId` / `TotalBudget > 0 ? ... : 0m` |
| `$"Chào {name}"` | **Ghép chữ thông minh**: tự điền giá trị biến vào chỗ `{...}` (`:N0` = thêm dấu chấm hàng nghìn; `:0.#` = tối đa 1 số lẻ) | ``$"Đã chi {cost:N0} VNĐ"`` → `"Đã chi 1.400.000 VNĐ"` |
| `[Key]`, `[Required]`, `[StringLength(30)]` | **Nhãn dán (Attribute)** gắn trên thuộc tính để ra lệnh cho EF Core / WinForms | `[Key]` = cột này là khóa chính; `[ActivatorUtilitiesConstructor]` = bảo DI dùng Constructor này |
| `async Task` / `async Task<T>` | **Hàm chạy bất đồng bộ**: không trả gì (`Task`) hoặc trả kết quả kiểu `T` (`Task<List<WorkItemDto>>`), cho phép chờ DB mà không làm đơ giao diện | `public async Task<List<WorkItemDto>> GetWorkItemsAsync(...)` |
| `async void` | **CHỈ dùng riêng cho hàm xử lý sự kiện nút bấm WinForms** (vì chuẩn `EventHandler` của Windows bắt buộc trả `void`) | `private async void BtnLogWork_Click(object? sender, EventArgs e)` |
| `await` | *"Đợi việc kết nối MySQL xong rồi hãy chạy tiếp dòng dưới, trong lúc đợi cứ để màn hình mượt mà!"* | `var items = await _service.GetWorkItemsAsync(...);` |
| `await using var uow = ...;` | **Mượn rồi tự động trả sạch**: hễ chạy đến dấu đóng ngoặc `}` cuối hàm (kể cả khi gặp lỗi), C# tự gọi `DisposeAsync()` đóng kết nối MySQL | `await using var uow = _uowFactory.Create();` |
| `try { ... } catch { ... } finally { ... }` | • `try`: chạy đoạn code chính<br>• `catch`: hễ có `throw` lỗi thì nhảy vào đây xử lý (ví dụ `Rollback` hoặc hiện `MessageBox`)<br>• `finally`: thành công hay lỗi đều **luôn luôn** chạy để dọn dẹp (ví dụ tắt con trỏ xoay chờ) | Dùng ở mọi hàm Transaction tầng BUS và hàm `RunGuardedAsync` tầng GUI |

---

## Chương 2 — Bản Đồ Toàn Bộ Mã Nguồn & Luồng Khởi Động Khi Nhấn `F5`

### 2.1. Bản đồ 5 Project & Nhiệm vụ của Từng File `.cs`

Khi mở `DevFlowALM.sln` trong Visual Studio, bạn thấy **5 Project** được chia tầng rõ ràng:

```text
DevFlowALM.sln
│
├── 1. DevFlowALM.Entities          (TẦNG 1: Khuôn dữ liệu dùng chung — KHÔNG phụ thuộc ai)
│   ├── Enums/AlmEnums.cs           -> 10 bộ trạng thái cố định (WorkItemStatus, SprintStatus, EnvironmentTier...)
│   ├── Project.cs ... WorkLog.cs   -> 10 lớp Entity tương ứng đúng 10 bảng trong MySQL
│   └── DTOs/AlmDtos.cs             -> 9 lớp DTO làm phẳng dữ liệu để hiển thị lên DataGridView / ComboBox
│
├── 2. DevFlowALM.DAL               (TẦNG 2: Kho dữ liệu MySQL — CHỈ phụ thuộc Entities)
│   ├── Context/
│   │   ├── DevFlowDbContext.cs                 -> Ánh xạ 10 DbSet<T>, Unique Index & khóa ngoại Restrict
│   │   └── DevFlowDesignTimeDbContextFactory.cs -> Giúp chạy lệnh dòng lệnh "dotnet ef migrations" ngay trên DAL
│   ├── Migrations/                             -> Bản thiết kế SQL tự sinh bởi EF Core Code First (tạo 10 bảng)
│   ├── Interfaces/
│   │   ├── IRepositories.cs                    -> Bản hợp đồng 6 kho dữ liệu (Project, Dev, WorkItem, Sprint, WorkLog, Release)
│   │   └── IUnitOfWork.cs                      -> Bản hợp đồng điều phối Transaction + IUnitOfWorkFactory
│   ├── Repositories/                           -> 6 file viết truy vấn LINQ (ProjectRepository..ReleaseRepository)
│   ├── UnitOfWork/
│   │   ├── UnitOfWork.cs                       -> Gom 6 Repository dùng chung 1 DbContext + Begin/Commit/Rollback
│   │   └── UnitOfWorkFactory.cs                -> Mở DI Scope + DbContext sạch tinh riêng cho từng thao tác async
│   ├── Seed/DevFlowDbInitializer.cs            -> Tự chạy MigrateAsync() + nạp sẵn 2 dự án, 5 dev, 12 task mẫu
│   └── DependencyInjection/DalServiceCollectionExtensions.cs -> Hàm AddDevFlowDal() đăng ký DAL vào DI
│
├── 3. DevFlowALM.BUS               (TẦNG 3: Bộ não nghiệp vụ — phụ thuộc DAL + Entities)
│   ├── Interfaces/IServices.cs                 -> Bản hợp đồng 3 dịch vụ mà tầng GUI được phép gọi
│   ├── Services/
│   │   ├── ProjectBacklogService.cs            -> Nghiệp vụ TV1 (Tx #1 Bootstrap, Dev CRUD, Backlog LINQ & BR-04)
│   │   ├── SprintExecutionService.cs           -> Nghiệp vụ TV2 (Tx #2 Capacity Guard, Kanban BR-07, Tx #3 Rollover)
│   │   └── ReleaseCostingService.cs            -> TV3 (Tx #4 Worklog & Dashboard) + TV4 (Tx #5a/b/c Release & Rollback)
│   └── DependencyInjection/BusServiceCollectionExtensions.cs -> Hàm AddDevFlowApplication() nối DAL + BUS cho GUI
│
├── 4. DevFlowALM.GUI               (TẦNG 4: Giao diện WinForms — CHỈ phụ thuộc BUS + Entities!)
│   ├── App.config / App.local.config           -> Lưu chuỗi kết nối MySQL (không hardcode trong code C#)
│   ├── Program.cs                              -> ĐIỂM BẮT ĐẦU (Main): đọc cấu hình, lắp DI Container, chạy MainForm
│   ├── Helpers/UiTheme.cs                      -> Màu sắc, hàm StyleGrid(), CreateSafeSplit(), CreateColumn()
│   ├── MainForm.cs (+ .Designer.cs)            -> Cửa sổ chính: Thanh Header + 4 Tab chứa 4 UserControl
│   └── Controls/
│       ├── UcDashboardOverview.cs (+ .Designer.cs) -> Tab 0: Dashboard KPI tổng quan (TV3)
│       ├── UcProjectAndBacklog.cs (+ .Designer.cs) -> Tab 1: Dự án, Nhân sự & Backlog (TV1)
│       ├── UcSprintAndKanban.cs (+ .Designer.cs)   -> Tab 2: Sprint, Capacity Guard & Kanban (TV2)
│       └── UcReleaseAndCosting.cs (+ .Designer.cs) -> Tab 3: Worklog (TV3) & Release/Server Deploy (TV4)
│
└── 5. DevFlowALM.Verifier          (Project kiểm thử tự động 9/9 kịch bản ACID & LINQ trên MySQL thật)
    └── Program.cs
```

### 2.2. Bằng chứng "Kiến trúc 3 Tầng nghiêm ngặt" ngay trong 3 file `.csproj`

Nếu giảng viên hỏi *"Em chứng minh GUI không gọi thẳng DAL hay EF Core xem nào?"*, bạn chỉ cần mở file **`DevFlowALM.GUI/DevFlowALM.GUI.csproj`**:

```xml
<ItemGroup>
  <ProjectReference Include="..\DevFlowALM.Entities\DevFlowALM.Entities.csproj" />
  <ProjectReference Include="..\DevFlowALM.BUS\DevFlowALM.BUS.csproj" />
</ItemGroup>
```

Nhìn vào 4 dòng XML này là thấy ngay: `GUI` **không hề có dòng `<ProjectReference>` tới `DevFlowALM.DAL`** và **không hề cài gói `Microsoft.EntityFrameworkCore`**! Nếu ai đó cố tình gõ `new DevFlowDbContext(...)` trong tầng GUI, trình biên dịch sẽ báo lỗi đỏ ngay lập tức.

### 2.3. Khi nhấn `F5`, dòng code nào chạy đầu tiên? (Giải phẫu `DevFlowALM.GUI/Program.cs`)

Mọi chương trình C# đều bắt đầu chạy từ hàm **`Main()`** trong `DevFlowALM.GUI/Program.cs`. Nó làm đúng **4 bước theo thứ tự**:

```csharp
// BƯỚC 1: Đọc chuỗi kết nối MySQL từ tệp App.config (hoặc App.local.config nếu chưa sửa App.config)
string? connStr = ResolveConnectionString();

// BƯỚC 2: Lắp "Tổng đài Dependency Injection" (ServiceCollection)
var services = new ServiceCollection();
services.AddDevFlowApplication(connStr);        // Gọi 1 hàm của BUS -> BUS tự đăng ký luôn tầng DAL + 3 Service!
services.AddTransient<UcDashboardOverview>();   // Đăng ký 4 màn hình con UserControl
services.AddTransient<UcProjectAndBacklog>();
services.AddTransient<UcSprintAndKanban>();
services.AddTransient<UcReleaseAndCosting>();
services.AddTransient<MainForm>();              // Đăng ký cửa sổ chính
using ServiceProvider serviceProvider = services.BuildServiceProvider();

// BƯỚC 3: Tự động chạy EF Core Migration tạo 10 bảng MySQL + Seed dữ liệu mẫu (đi qua BUS!)
var projectService = serviceProvider.GetRequiredService<IProjectBacklogService>();
projectService.InitializeSystemAsync().GetAwaiter().GetResult();

// BƯỚC 4: Nhờ Tổng đài DI tự tạo MainForm (và tự tiêm sẵn 4 UserControl + Services vào Constructor) rồi hiển thị
var mainForm = serviceProvider.GetRequiredService<MainForm>();
Application.Run(mainForm);
```

**Vì sao trong `DalServiceCollectionExtensions.cs` và `BusServiceCollectionExtensions.cs` lại dùng 3 vòng đời DI khác nhau?**
- **`AddSingleton<IUnitOfWorkFactory, UnitOfWorkFactory>()`** (*Sống suốt đời ứng dụng*): Cả ứng dụng chỉ cần 1 "nhà máy" duy nhất đứng sẵn để sản xuất `UnitOfWork` mỗi khi được gọi.
- **`AddScoped<DevFlowDbContext>` & `AddScoped<IUnitOfWork>` & 6 Repositories** (*Sống trong 1 phiên Scope*): Mỗi khi nhà máy tạo ra 1 `Scope` mới, cả `DbContext` và 6 Repository trong `Scope` đó **dùng chung đúng 1 kết nối MySQL** để chạy chung 1 Transaction. Hết hàm `await using` là hủy sạch!
- **`AddTransient<IProjectBacklogService, ...>` & 4 UserControls & `MainForm`** (*Tạo mới mỗi lần yêu cầu*): Không giữ trạng thái kết nối DB nên cực nhẹ và an toàn.

---

## Chương 3 — Giải Phẫu Code Tầng 1 (`DevFlowALM.Entities`): Khuôn Bảng & Hộp DTO

### 3.1. `Enums/AlmEnums.cs` — Vì sao dùng `enum` thay vì lưu chữ `"InProgress"`?
Trong `AlmEnums.cs`:
```csharp
public enum WorkItemStatus
{
    Backlog = 0,
    Todo = 1,
    InProgress = 2,
    CodeReview = 3,
    QAVerify = 4,
    Done = 5,
    Released = 6
}
```
- **Ý nghĩa:** Nếu dùng chuỗi `string` tự gõ tay, rất dễ gõ sai chính tả (`"InProgres"` thiếu chữ `s`). Dùng `enum` giúp trình biên dịch kiểm tra chính xác 100%, còn xuống MySQL lưu thành số nguyên `0..6` vừa gọn vừa lọc cực nhanh!

### 3.2. Giải phẫu 1 file Entity điển hình (`DevFlowALM.Entities/WorkItem.cs`)

Mỗi lớp trong `DevFlowALM.Entities` là **bản vẽ của 1 bảng trong MySQL**, mỗi thuộc tính là **1 cột**:

```csharp
[Table("WorkItems")]                        // Tên bảng vật lý trong MySQL là "WorkItems"
public class WorkItem
{
    [Key]                                   // Khóa chính tự tăng (AUTO_INCREMENT)
    public int WorkItemId { get; set; }

    [Required]                              // Cột NOT NULL trong MySQL (bắt buộc có dữ liệu)
    [StringLength(30)]                      // VARCHAR(30)
    public string ItemKey { get; set; } = string.Empty;

    public int ProjectId { get; set; }      // Khóa ngoại BẮT BUỘC (int không dấu ?) -> việc nào cũng thuộc 1 dự án
    public int? SprintId { get; set; }      // Khóa ngoại TÙY CHỌN (int? có dấu ?) -> NULL = đang nằm kho Backlog!
    public int? AssigneeId { get; set; }    // NULL = chưa giao cho Developer nào
    public int? ReleaseId { get; set; }     // NULL = chưa đóng gói vào bản Release nào

    [Column(TypeName = "decimal(8,2)")]     // Kiểu số thực chính xác tuyệt đối (8 chữ số, 2 số thập phân)
    public decimal EstimatedHours { get; set; }

    // --- NAVIGATION PROPERTIES (Cầu nối giữa các bảng để LINQ dùng .Include() nối bảng tự động) ---
    [ForeignKey(nameof(SprintId))]
    public virtual Sprint? Sprint { get; set; }             // Quan hệ Nhiều-1: từ 1 WorkItem lấy thông tin Sprint cha

    public virtual ICollection<WorkItemHistory> Histories { get; set; } = new List<WorkItemHistory>(); // Quan hệ 1-Nhiều
}
```

### 3.3. `DTOs/AlmDtos.cs` — Tại sao có Entity rồi còn tạo thêm DTO?

Đây là câu hỏi **rất hay bị hỏi khi vấn đáp**. Hãy nhìn trực tiếp vào lớp `WorkItemDto` trong `AlmDtos.cs`:

```csharp
public class WorkItemDto
{
    public int WorkItemId { get; set; }
    public string ItemKey { get; set; } = string.Empty;
    public string SprintName { get; set; } = "(Product Backlog)"; // Đã "làm phẳng" từ bảng Sprints
    public string AssigneeName { get; set; } = "(Chưa gán)";      // Đã "làm phẳng" từ bảng Developers
    public decimal EstimatedHours { get; set; }
    public WorkItemStatus Status { get; set; }
    public string StatusText => Status.ToString();                // Thuộc tính tính sẵn bằng =>
    public string DisplayPickLabel => $"[{ItemKey}] [{ItemType}] {Title} ({EstimatedHours:0.#}h | {StoryPoints}SP)";
}
```

Nếu bạn gán trực tiếp danh sách `List<WorkItem>` (Entity) lên `DataGridView`:
1. `DataGridView` **không đọc được** `DataPropertyName = "Assignee.FullName"` (nó sẽ in ra chữ `DevFlowALM.Entities.Developer` thay vì tên người!).
2. Entity chứa các danh sách con `Histories`, `WorkLogs` dễ gây rò rỉ dữ liệu hoặc vòng lặp.
3. **DTO giải quyết gọn cả 3:** "Làm phẳng" 5 bảng thành các thuộc tính đơn (`AssigneeName`, `SprintName`, `ReleaseVersion`) khớp từng chữ với cột trên bảng WinForms, và tính sẵn các số liệu hiển thị (`BudgetUsagePercent`, `LoadPercentage`, `RemainingHours`, `DisplayLabel`).

---

## Chương 4 — Giải Phẫu Code Tầng 2 (`DevFlowALM.DAL`): EF Core, LINQ & Unit of Work

### 4.1. `DevFlowDbContext.cs` — Cầu nối giữa C# và MySQL

```csharp
public class DevFlowDbContext : DbContext
{
    public DbSet<Project> Projects { get; set; } = null!;       // Mỗi DbSet<T> = 1 bảng trong MySQL
    public DbSet<WorkItem> WorkItems { get; set; } = null!;
    // ... tổng cộng 10 DbSet tương ứng 10 bảng

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1. Tạo Unique Index (cấm trùng mã ngay tại MySQL theo BR-01)
        modelBuilder.Entity<WorkItem>().HasIndex(w => w.ItemKey).IsUnique();

        // 2. Tạo Unique Index KÉP: 1 Developer trong 1 Sprint chỉ có tối đa 1 dòng quỹ giờ
        modelBuilder.Entity<SprintAllocation>()
            .HasIndex(sa => new { sa.SprintId, sa.DeveloperId })
            .IsUnique();

        // 3. Khóa ngoại dùng DeleteBehavior.Restrict:
        //    Cấm MySQL tự xóa dây chuyền (Cascade) làm bay màu lịch sử WorkLog & Audit Trail!
        modelBuilder.Entity<WorkItem>()
            .HasOne(w => w.Project)
            .WithMany(p => p.WorkItems)
            .HasForeignKey(w => w.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
```

### 4.2. Giải phẫu từng dòng truy vấn LINQ động (`WorkItemRepository.cs`)

Hãy đọc hàm `GetFilteredAsync` (dòng 27–89 của `WorkItemRepository.cs`) — đây là đoạn code LINQ cực đẹp thường được giảng viên mở ra hỏi:

```csharp
public async Task<List<WorkItem>> GetFilteredAsync(
    int projectId, int? sprintId = null, WorkItemType? itemType = null,
    WorkItemStatus? status = null, bool backlogOnly = false, string? keyword = null)
{
    // BƯỚC 1: Chuẩn bị khung truy vấn (CHƯA chạy xuống MySQL vì kiểu là IQueryable!)
    // Các lệnh .Include(...) bảo EF Core nối sẵn 4 bảng liên quan (dịch sang LEFT JOIN trong SQL)
    IQueryable<WorkItem> query = from w in _context.WorkItems
                                     .Include(x => x.Project)
                                     .Include(x => x.Sprint)
                                     .Include(x => x.Assignee)
                                     .Include(x => x.Release)
                                 where w.ProjectId == projectId
                                 select w;

    // BƯỚC 2: Ghép động các điều kiện lọc tùy theo người dùng có chọn trên màn hình hay không
    if (backlogOnly)
        query = from w in query where w.SprintId == null && w.Status == WorkItemStatus.Backlog select w;
    else if (sprintId.HasValue)
        query = from w in query where w.SprintId == sprintId.Value select w;

    if (itemType.HasValue)
        query = from w in query where w.ItemType == itemType.Value select w;

    if (status.HasValue)
        query = from w in query where w.Status == status.Value select w;

    if (!string.IsNullOrWhiteSpace(keyword))
    {
        string kw = keyword.Trim();
        query = from w in query where w.ItemKey.Contains(kw) || w.Title.Contains(kw) select w;
        // EF Core tự dịch .Contains(kw) thành SQL: WHERE ItemKey LIKE '%kw%' OR Title LIKE '%kw%'
    }

    // BƯỚC 3: Sắp xếp Critical lên đầu, sau đó MỚI THỰC SỰ bắn ĐÚNG 1 câu SQL xuống MySQL!
    var ordered = from w in query orderby w.Priority descending, w.WorkItemId ascending select w;
    return await ordered.AsNoTracking().ToListAsync();
}
```

**Hai khái niệm "ăn điểm" bạn cần chỉ ra ngay từ đoạn code trên:**
1. **Deferred Execution (Thực thi trì hoãn):** Tất cả các dòng `query = from w in query where ...` chỉ đang **lắp ráp bản nháp câu SQL** trong bộ nhớ. Chỉ đúng đến dòng cuối `.ToListAsync()`, EF Core mới dịch toàn bộ điều kiện thành **1 câu SQL duy nhất** gửi xuống MySQL!
2. **`AsNoTracking()` vs `track: true`:**
   - Khi chỉ **đọc lên để hiển thị** lên `DataGridView`, ta dùng `.AsNoTracking()` để EF Core không tốn RAM theo dõi thay đổi → chạy nhanh hơn hẳn.
   - Khi đọc lên để **sửa dữ liệu** (như `GetByIdAsync(id, track: true)` trong Transaction), ta bật `track: true` để EF Core ghi nhớ bản gốc; khi ta sửa `item.Status = WorkItemStatus.Done;` và gọi `SaveChangesAsync()`, EF Core tự phát hiện đúng cột `Status` đổi và tự sinh lệnh SQL `UPDATE WorkItems SET Status = 5 WHERE WorkItemId = ...`!

### 4.3. Giải phẫu `UnitOfWorkFactory.cs` & `UnitOfWork.cs` — Vì sao WinForms BẮT BUỘC có lớp này?

Trên ứng dụng Desktop WinForms, `MainForm` mở liên tục hàng tiếng đồng hồ. Nếu ta tiêm trực tiếp 1 `DevFlowDbContext` dùng chung cho cả `MainForm`:
- Khi 2 tab cùng tải dữ liệu bất đồng bộ (`async/await`) một lúc → EF Core lập tức sập lỗi: *"A second operation was started on this context instance before a previous operation completed"*.
- Khi 1 Transaction bị `Rollback`, các đối tượng đã sửa dở vẫn còn kẹt trong bộ nhớ `ChangeTracker` của `DbContext` cũ làm hỏng các thao tác sau!

**Giải pháp chuẩn kiến trúc trong `UnitOfWorkFactory.cs`:**
```csharp
public IUnitOfWork Create()
{
    IServiceScope scope = _scopeFactory.CreateScope();                       // 1. Mở 1 "phòng làm việc" DI mới tinh
    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>(); // 2. Lấy UnitOfWork + 1 DbContext sạch + 6 Repo cùng dùng DbContext đó
    if (unitOfWork is UnitOfWork concrete) concrete.AttachScope(scope);       // 3. Giao quyền giữ Scope cho UnitOfWork
    return unitOfWork;
}
```
Khi tầng BUS dùng cú pháp `await using var uow = _uowFactory.Create();`:
- Trong `uow` có sẵn 6 kho (`uow.Projects`, `uow.Developers`, `uow.WorkItems`, `uow.Sprints`, `uow.WorkLogs`, `uow.Releases`) **cùng dùng chung 1 kết nối MySQL**.
- `uow.BeginTransactionAsync()` → gửi `START TRANSACTION` xuống MySQL.
- `uow.SaveChangesAsync()` → đẩy các lệnh `INSERT`/`UPDATE`/`DELETE` vào giao dịch tạm (chưa chốt).
- `uow.CommitTransactionAsync()` → chốt vĩnh viễn (`COMMIT`).
- `uow.RollbackTransactionAsync()` → hoàn tác sạch sẽ (`ROLLBACK`).
- Khi rời khỏi dấu `}` của hàm, `DisposeAsync()` tự chạy (có khóa `Interlocked.Exchange(ref _ownedScope, null)` chống giải phóng lặp) → đóng sạch kết nối MySQL!

---

## Chương 5 — Giải Phẫu Code Tầng 3 (`DevFlowALM.BUS`): Từng Dòng 5 Giao Dịch ACID (TV1 / TV2 / TV3 / TV4)

### 5.1. Khuôn mẫu vàng 10 dòng của mọi Transaction trong dự án

Cả 3 file Service ở tầng BUS đều tuân thủ **đúng 1 khuôn mẫu an toàn tuyệt đối** sau — thuộc khuôn này là bạn đọc hiểu mọi hàm Transaction trong cả 3 phân hệ:

```csharp
await using var uow = _uowFactory.Create();  // 1. Mở 1 phiên làm việc sạch (DbContext riêng)
await uow.BeginTransactionAsync();           // 2. Bắt đầu hộp giao dịch (START TRANSACTION)
try
{
    // 3. Tải dữ liệu (track: true), kiểm tra luật nghiệp vụ (nếu vi phạm -> throw InvalidOperationException)
    // 4. Thêm / sửa nhiều bảng thông qua uow.Projects, uow.WorkItems, uow.Sprints...
    await uow.SaveChangesAsync();            // 5. Ghi tạm vào Transaction trên MySQL
    await uow.CommitTransactionAsync();      // 6. Mọi thứ hợp lệ -> CHỐT VĨNH VIỄN (COMMIT)
}
catch
{
    await uow.RollbackTransactionAsync();    // 7. Hễ có BẤT KỲ lỗi nào -> HỦY SẠCH TOÀN BỘ (ROLLBACK)
    throw;                                   // 8. Ném lỗi ngược lên GUI để hiện MessageBox cảnh báo người dùng
}
```

> **Mẹo hay bị hỏi vấn đáp:** *"Trong `try` thấy gọi `await uow.SaveChangesAsync()` ở giữa hàm rồi mà sau đó gặp lỗi thì dữ liệu ở bước giữa có bị lưu thừa vào MySQL không?"*
> **Trả lời chắc nịch:** **KHÔNG!** Vì đang nằm trong `BeginTransactionAsync()`, lệnh `SaveChangesAsync()` ở giữa chỉ ghi tạm để xin MySQL cấp số `Id` tự tăng (`ProjectId`, `ReleaseId`, `WorkItemId`) làm khóa ngoại cho các bảng con. Chưa chạy qua dòng `CommitTransactionAsync()` thì chỉ cần gọi `RollbackTransactionAsync()` là MySQL xóa sạch toàn bộ kể cả những dòng đã `SaveChangesAsync()` trước đó!

---

### 5.2. Thành viên 1 — `ProjectBacklogService.cs`

#### A. Transaction #1: `CreateProjectBootstrapAsync(...)` (4 bảng: `Projects` → `ServerEnvironments` → `WorkItems` → `WorkItemHistories`)
1. Gọi `ValidateProject(project)` kiểm tra mã dự án không rỗng, ngân sách > 0, ngày kết thúc >= ngày bắt đầu (`BR-02`), và kiểm tra trùng mã dự án `ExistsByCodeAsync` (`BR-01`).
2. **Bảng 1 (`Projects`):** `await uow.Projects.AddAsync(project); await uow.SaveChangesAsync();` → sau dòng này biến `project.ProjectId` tự động nhận ID thật từ MySQL (ví dụ `3`).
3. **Bảng 2 (`ServerEnvironments`):** Tạo mảng 3 máy chủ `DEV`, `STAGING`, `PRODUCTION` đều gắn `ProjectId = project.ProjectId`, gọi `AddEnvironmentRangeAsync(envs)`.
4. **Bảng 3 & 4 (`WorkItems` + `WorkItemHistories`):** Nếu `seedStarterBacklog == true`, kiểm tra chống trùng `ItemKey` (`ExistsByKeyAsync`), thêm 2 công việc mẫu, gọi `SaveChangesAsync()` lấy `WorkItemId` rồi ghi 2 dòng nhật ký khởi tạo vào `WorkItemHistories`.
5. Cuối cùng gọi `SaveChangesAsync()` + `CommitTransactionAsync()`.

#### B. Luật xóa an toàn `BR-04`: `DeleteBacklogItemAsync(int workItemId)`
```csharp
if (existing.Status != WorkItemStatus.Backlog || existing.SprintId.HasValue)
    throw new InvalidOperationException("Quy tắc BR-04: Chỉ được phép xóa hạng mục đang ở Product Backlog...");

if (await uow.WorkItems.HasWorkLogsAsync(workItemId))
    throw new InvalidOperationException("Quy tắc BR-04: Không thể xóa hạng mục đã phát sinh nhật ký giờ công!");

// Do khóa ngoại WorkItemHistories -> WorkItems dùng Restrict, phải xóa bảng con Histories trước rồi mới xóa WorkItem
await uow.WorkItems.RemoveHistoriesByWorkItemIdAsync(workItemId);
uow.WorkItems.Remove(existing);
await uow.SaveChangesAsync();
```

---

### 5.3. Thành viên 2 — `SprintExecutionService.cs`

#### A. Transaction #2: `AssignBacklogItemsToSprintAsync(...)` (Chốt chặn chống quá tải `BR-05` trên 3 bảng)
Hãy nhìn 20 dòng cốt lõi nhất của phân hệ TV2 (dòng 263–298 `SprintExecutionService.cs`):
```csharp
decimal addingHours = items.Sum(i => i.EstimatedHours);            // Cộng tổng giờ của cả lô Task được tick
decimal projectedAllocated = allocation.AllocatedHours + addingHours;

foreach (var item in items)                                        // Bảng 1 & 2: Gán SprintId, AssigneeId, đổi Backlog -> Todo & ghi Audit Trail
{
    item.SprintId = sprintId;
    item.AssigneeId = developerId;
    item.Status = WorkItemStatus.Todo;
    await uow.WorkItems.AddHistoryAsync(new WorkItemHistory { ... });
}

allocation.AllocatedHours = projectedAllocated;                    // Bảng 3: Cộng giờ vào bảng quỹ giờ SprintAllocations
await uow.SaveChangesAsync();                                      // Ghi tạm 3 bảng trong Transaction

// CHỐT CHẶN CAPACITY GUARD (BR-05): Vượt 100% quỹ giờ dù chỉ 0.5h -> NÉM LỖI -> NHẢY VÀO CATCH -> ROLLBACK TOÀN BỘ!
if (allocation.AllocatedHours > allocation.MaxCapacityHours)
{
    decimal overflow = allocation.AllocatedHours - allocation.MaxCapacityHours;
    throw new InvalidOperationException($"CHỐT CHẶN CAPACITY GUARD (BR-05) — ROLLBACK GIAO DỊCH!...");
}

await uow.CommitTransactionAsync();                                // Chỉ xuống được dòng này khi <= 100% quỹ giờ!
```

#### B. Máy trạng thái Kanban `BR-07`: `IsValidKanbanTransition(WorkItemStatus from, WorkItemStatus to)`
Hàm dùng `switch expression` của C# quy định **đồ thị chuyển bước hợp lệ**:
- `Todo` → chỉ được sang `InProgress`
- `InProgress` → sang `CodeReview` (hoặc lui `Todo`)
- `CodeReview` → sang `QAVerify` (hoặc trả lại `InProgress` nếu code chưa đạt)
- `QAVerify` → sang `Done` (hoặc trả lại `InProgress` nếu kiểm thử phát hiện bug)
- Mọi bước nhảy cóc (như `Todo → Done`) đều trả `false` → ném lỗi chặn ngay!

#### C. Transaction #3: `CloseSprintWithRolloverAsync(...)` (4 bảng: `Sprints`, `WorkItems`, `SprintAllocations`, `WorkItemHistories`)
- Tìm mọi `WorkItem` trong Sprint đang đóng mà `Status != Done && Status != Released`.
- Với mỗi việc tồn: trừ bớt `EstimatedHours` khỏi `SprintAllocation` của Sprint cũ; nếu người dùng chọn Sprint đích thì chuyển `item.SprintId = targetSprintId` và cộng tải sang `SprintAllocation` của Sprint mới (còn nếu không chọn thì đặt `SprintId = null, AssigneeId = null, Status = Backlog` trả về kho).
- Ghi `WorkItemHistory`, đổi `sprint.Status = SprintStatus.Closed`, rồi `CommitTransactionAsync()`.

---

### 5.4. Thành viên 3 & Thành viên 4 — `ReleaseCostingService.cs`

#### A. [TV3] Transaction #4: `LogWorkAndBurnBudgetAsync(...)` (5 bảng: `WorkLogs`, `WorkItems`, `WorkItemHistories`, `SprintAllocations`, `Projects`)
```csharp
decimal costAmount = Math.Round(hoursSpent * dev.HourlyRate, 2);   // Khóa đơn giá giờ công tại thời điểm chấm công
await uow.WorkLogs.AddAsync(new WorkLog { ..., CostAmount = costAmount }); // Bảng 1: Ghi nhật ký giờ công

item.ActualHours += hoursSpent;                                    // Bảng 2: Cộng giờ thực tế vào Task
if (item.Status == WorkItemStatus.Todo)                            // Quy tắc BR-09: Tự động kích hoạt Todo -> InProgress
{
    item.Status = WorkItemStatus.InProgress;
    await uow.WorkItems.AddHistoryAsync(new WorkItemHistory { ... }); // Bảng 3: Ghi Audit Trail
}

if (item.SprintId.HasValue)                                        // Bảng 4: Cộng giờ thực tế vào SprintAllocations
{
    var alloc = await uow.Sprints.GetAllocationAsync(item.SprintId.Value, developerId, track: true);
    if (alloc != null) alloc.LoggedHours += hoursSpent;
}

project.LoggedHours += hoursSpent;                                 // Bảng 5: Cộng giờ & khấu trừ ngân sách dự án
project.SpentBudget += costAmount;
await uow.SaveChangesAsync();

// CHỐT CHẶN NGÂN SÁCH (BR-08): Nếu SpentBudget vượt TotalBudget -> Ném lỗi -> ROLLBACK CẢ 5 BẢNG!
if (project.SpentBudget > project.TotalBudget)
    throw new InvalidOperationException($"CHỐT CHẶN NGÂN SÁCH (BR-08) — ROLLBACK GIAO DỊCH!...");

await uow.CommitTransactionAsync();
```

#### B. [TV4] Transactions #5a, #5b & #5c: Đóng gói Release, Cổng Chất Lượng Quality Gate (`BR-11`) & Rollback Khẩn Cấp (`BR-12`)
1. **`CreateReleasePackageAsync` (Tx #5a — 3 bảng):** Kiểm tra mọi item phải `Status == Done && ReleaseId == null` (`BR-10`), dùng `StringBuilder` tự ghép `ReleaseNotes`, tạo `ReleasePackage`, gán `item.ReleaseId = release.ReleaseId` và chuyển `item.Status = WorkItemStatus.Released` + ghi `WorkItemHistory`.
2. **`DeployReleaseAsync` (Tx #5b — 3 bảng):** Khi đích là `EnvironmentTier.Production`, gọi `await uow.Releases.HasSuccessfulStagingDeployAsync(releaseId)`. Nếu `false` (chưa chạy qua Staging) và không thỏa `emergencyHotfixBypass && containsHotfix` → **ném lỗi chặn triển khai**! Nếu hợp lệ: lưu lại `previousReleaseId = env.CurrentReleaseId`, hạ bản cũ sang `Deprecated`, trỏ `env.CurrentReleaseId = release.ReleaseId` và thêm dòng vào `DeploymentRecords`.
3. **`RollbackEnvironmentAsync` (Tx #5c — 5 bảng):** Tra bản ghi Deploy gần nhất để lấy `PreviousReleaseId` làm điểm khôi phục → trỏ `env.CurrentReleaseId = prevReleaseId` → đổi trạng thái bản lỗi thành `ReleaseStatus.RolledBack` → khôi phục bản cũ về `ProductionLive` → tải toàn bộ `WorkItems` thuộc bản lỗi đổi ngược từ `Released → QAVerify` kèm `WorkItemHistory` → ghi thêm 1 bản ghi `DeploymentAction.Rollback` → `CommitTransactionAsync()`.

---

## Chương 6 — Giải Phẫu Code Tầng 4 (`DevFlowALM.GUI`): Thuộc Tính Control, Sự Kiện & 5 Kỹ Thuật WinForms

### 6.1. Cách `MainForm.cs` gắn kết 4 `UserControl` bằng DI và Callback

Trong `MainForm.cs`:
```csharp
[ActivatorUtilitiesConstructor]
public MainForm(
    IProjectBacklogService projectService,
    UcDashboardOverview ucDashboard,
    UcProjectAndBacklog ucProjectBacklog,
    UcSprintAndKanban ucSprintKanban,
    UcReleaseAndCosting ucReleaseCosting)
```
- **Điểm thông minh 1:** `MainForm` không tự viết `new UcProjectAndBacklog(...)` mà nhận cả 4 màn hình con trực tiếp từ **DI Container** rồi gắn vào 4 `TabPage` (`Dock = DockStyle.Fill`).
- **Điểm thông minh 2 (Callback `Func<Task>?`):** Thay vì để màn hình con phải nắm tham chiếu ngược về `MainForm`, các `UserControl` chỉ khai báo 1 sợi dây tín hiệu `public Func<Task>? OnDataChangedAsync { get; set; }`. Ở `MainForm`, ta nối dây:
  `_ucReleaseCosting.OnDataChangedAsync = () => ReloadAllModulesAsync();`
  Nhờ vậy, mỗi khi TV3 lưu Worklog hay TV4 Deploy/Rollback xong, màn hình con chỉ bấm chuông `await OnDataChangedAsync()`, là `MainForm` tự động cập nhật thanh ngân sách trên Header và làm mới toàn bộ Dashboard!
- **Tại sao trên các property callback có `[Browsable(false)]` & `[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]`?** Để WinForms Designer (`.NET 9/10`) không cố sinh mã lưu thuộc tính hàm `Func<Task>` vào file `.Designer.cs` (tránh lỗi biên dịch `WFO1000`).

### 6.2. Bảng tra cứu nhanh Thuộc tính (Properties) & Sự kiện (Events) của 11 Điều khiển WinForms

| Control | Thuộc tính quan trọng trong code | Sự kiện (`Event`) gắn vào | Ý nghĩa thực tế trong bài |
| :--- | :--- | :--- | :--- |
| **`DataGridView`** | `AutoGenerateColumns = false`, `DataPropertyName`, `ReadOnly = true`, `SelectionMode = FullRowSelect`, `MultiSelect = false`, `AutoSizeMode` (`AllCells`/`Fill`), `MinimumWidth`, `DefaultCellStyle.Format` (`"N0"`, `"dd/MM/yyyy"`), `DoubleBuffered = true` | `SelectionChanged`<br>`CellFormatting` | Hiển thị danh sách DTO đẹp mắt, không lộ cột ID thừa; click chọn dòng tự đổ sang Form nhập liệu; tự tô màu cảnh báo đỏ/vàng theo dữ liệu |
| **`ComboBox`** | `DropDownStyle = DropDownList` (khóa gõ tay), `DataSource`, `DisplayMember`, `ValueMember`, `SelectedItem`, `SelectedValue` | `SelectedIndexChanged` | Chọn Dự án, Người vận hành, Sprint, Loại Task, Developer (lấy đúng đối tượng DTO qua `SelectedItem`) |
| **`CheckedListBox`** | `CheckOnClick = true` (tick 1 lần ăn ngay), `DisplayMember = "DisplayPickLabel"`, `CheckedItems` | `ItemCheck` | Tích chọn nhiều Task Backlog cùng lúc để gán vào Sprint (Tx #2) hoặc đóng gói Release (Tx #5a) |
| **`NumericUpDown`** | `Minimum`, `Maximum`, `DecimalPlaces`, `Increment`, `ThousandsSeparator = true`, `Value` | `ValueChanged` | Ép nhập số trong biên hợp lệ (0.5..16h, StoryPoints 1..21, ngân sách VNĐ); đổi giờ công tự nhân tiền ngay lập tức |
| **`DateTimePicker`** | `Format = Custom`, `CustomFormat = "dd/MM/yyyy"`, `Value` | *(đọc `.Value.Date` khi bấm lưu)* | Chọn ngày bắt đầu/kết thúc dự án, Sprint và ngày chấm công Worklog chuẩn Việt Nam |
| **`TextBox`** | `PlaceholderText`, `ReadOnly`, `Multiline = true`, `ScrollBars = Vertical` | `KeyDown` (bắt `Keys.Enter`) | Gõ từ khóa tìm kiếm (nhấn Enter lọc ngay + `e.SuppressKeyPress = true` tắt tiếng bíp), khóa sửa mã định danh `ItemKey`/`ProjectCode` khi đang cập nhật |
| **`ProgressBar`** | `Minimum = 0`, `Maximum = 100`, `Value` (luôn bọc `Math.Clamp(..., 0, 100)`) | *(chỉ hiển thị)* | Thanh phần trăm tiêu thụ ngân sách và mức tải Capacity của Developer (`Math.Clamp` chống lỗi văng ngoại lệ khi > 100%) |
| **`SplitContainer`** | `Orientation` (`Vertical`/`Horizontal`), `SplitterDistance`, `Panel1MinSize`, `Panel2MinSize` | `HandleCreated`, `SizeChanged`, `Layout` | Chia đôi màn hình kéo giãn linh hoạt (tạo qua `UiTheme.CreateSafeSplit` tránh lỗi `InvalidOperationException` khi control mới có kích thước mặc định 150×100) |
| **`TableLayoutPanel`** | `ColumnCount`, `RowCount`, `ColumnStyles` (`Absolute`/`Percent`), `RowStyles`, `SetColumnSpan` | *(container bố cục)* | Dàn hàng thẳng tắp cho Form nhập liệu và các hàng nút bấm chia phần trăm để không bao giờ bị cắt chữ hay đè nút |
| **`FlowLayoutPanel`** | `FlowDirection`, `WrapContents`, `AutoScroll = true` | *(container bố cục)* | Thanh bộ lọc nằm ngang 1 dòng (`WrapContents = false`) và khu vực tự sinh thẻ Server (`WrapContents = true`) |
| **`Button`** | `FlatStyle = Flat`, `UseVisualStyleBackColor = false`, `Enabled`, `Tag`, `DialogResult` | `Click` | Bật/tắt nút theo quy tắc nghiệp vụ; dùng `Tag` gửi kèm đối tượng Server; dùng `DialogResult` + `AcceptButton`/`CancelButton` trong hộp thoại Tạo Sprint |

### 6.3. Giải phẫu 5 đoạn code WinForms "đắt giá" nhất (Cô hỏi là ghi điểm tuyệt đối!)

#### Kỹ thuật 1: Cờ `private bool _isBinding;` — Chống nổ sự kiện giả
```csharp
_isBinding = true;
try
{
    _dgvBacklog.DataSource = items;   // Khi gán DataSource, WinForms tự động bắn SelectionChanged!
    _dgvBacklog.ClearSelection();
}
finally
{
    _isBinding = false;
}
```
Trong hàm `DgvBacklog_SelectionChanged`, dòng đầu tiên luôn là `if (_isBinding) return;`. Nếu bỏ cờ này, mỗi lần tải lại lưới hoặc bấm nút "Xóa lọc" (đặt lại 4 bộ lọc), sự kiện sẽ bắn liên hoàn gây gọi MySQL 4–5 lần vô ích!

#### Kỹ thuật 2: `CheckedListBox.ItemCheck` + `BeginInvoke(...)` (trong `UcSprintAndKanban.cs`)
```csharp
_clbBacklogItems.ItemCheck += (_, _) => BeginInvoke(new Action(UpdateAssignPreview));
```
- **Tại sao không gọi thẳng `UpdateAssignPreview()` mà phải bọc `BeginInvoke(...)`?**
- Vì trong WinForms, sự kiện `ItemCheck` chạy **TRƯỚC** khi dấu tick kịp cập nhật vào danh sách `_clbBacklogItems.CheckedItems`! Nếu gọi trực tiếp, tổng số giờ sẽ luôn bị lệch chậm đi 1 cú click. Dùng `BeginInvoke` hẹn giao diện vẽ dấu tick xong xuôi rồi (sau 1 nhịp Message Loop) mới chạy `UpdateAssignPreview()` → cộng giờ chính xác 100% tức thì!

#### Kỹ thuật 3: `CellFormatting` — Tô màu cảnh báo trực quan
```csharp
if (cap.LoadPercentage >= 95m)
{
    e.CellStyle!.BackColor = Color.FromArgb(254, 226, 226); // Đỏ nhạt cảnh báo quá tải
    e.CellStyle.ForeColor = UiTheme.DangerRed;
}
else if (cap.LoadPercentage >= 75m)
{
    e.CellStyle!.BackColor = Color.FromArgb(254, 243, 199); // Vàng hổ phách cảnh báo cao
}
```
Sự kiện `CellFormatting` chạy tự động mỗi khi `DataGridView` chuẩn bị vẽ 1 ô ra màn hình. Ta lấy đúng đối tượng DTO của dòng qua `_dgvCapacity.Rows[e.RowIndex].DataBoundItem as SprintCapacityDto` để đổi màu ô ngay lúc vẽ.

#### Kỹ thuật 4: Sinh thẻ Server động bằng vòng lặp C# & dùng `Button.Tag` (trong `UcReleaseAndCosting.cs`)
```csharp
// 1. Giải phóng bộ nhớ GDI của các thẻ Server cũ trước khi dựng thẻ mới
var oldControls = _flpServerCards.Controls.Cast<Control>().ToArray();
_flpServerCards.Controls.Clear();
foreach (var old in oldControls) old.Dispose();

// 2. Tạo nút Deploy trên từng thẻ và nhét đối tượng env vào thuộc tính Tag
btnDeploy.Tag = env;
btnDeploy.Click += BtnCardDeploy_Click;
```
Khi người dùng bấm bất kỳ nút Deploy nào trên 3 thẻ `DEV` / `STAGING` / `PROD`, tất cả cùng chạy vào **1 hàm duy nhất** `BtnCardDeploy_Click`:
```csharp
if (sender is not Button btn || btn.Tag is not EnvironmentStatusDto env) return;
// Từ đây biết chính xác env.EnvironmentId là máy chủ nào vừa bị bấm!
```

#### Kỹ thuật 5: Hàm bọc bảo vệ `RunGuardedAsync(...)` cho mọi nút bấm bất đồng bộ
```csharp
private async Task RunGuardedAsync(Button? button, Func<Task> action, bool restoreButtonOnSuccess = true)
{
    if (button != null) button.Enabled = false; // 1. Khóa tạm nút tránh bấm đúp gửi 2 Transaction song song
    Cursor = Cursors.WaitCursor;                // 2. Đổi con trỏ chuột sang vòng tròn xoay
    bool succeeded = false;
    try
    {
        await action();                         // 3. Chạy hàm nghiệp vụ tầng BUS
        succeeded = true;
    }
    catch (Exception ex)
    {
        // 4. Bắt mọi lỗi throw từ BUS (như vượt Capacity, vượt Ngân sách, chặn Quality Gate) hiện thông báo đẹp
        MessageBox.Show(ex.Message, "Cảnh báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    finally
    {
        Cursor = Cursors.Default;               // 5. Luôn trả lại con trỏ bình thường
        // 6. Kiểm tra !button.IsDisposed và không ghi đè trạng thái nút nếu màn hình vừa tự khóa nút sau reload
        if (button != null && !button.IsDisposed && (!succeeded || restoreButtonOnSuccess))
            button.Enabled = true;
    }
}
```

---

## Chương 7 — Theo Dấu 1 Cú Click Chuột Xuyên Suốt 4 Tầng (Từ Đầu Đến Cuối)

Để lắp ghép toàn bộ kiến thức ở 6 chương trên thành một mạch duy nhất, hãy theo dấu **đúng 1 cú click chuột** vào nút **"Lưu Worklog & Trừ Ngân sách (Transaction)"** trên màn hình TV3:

```mermaid
sequenceDiagram
    participant User as "Người dùng"
    participant GUI as "UcReleaseAndCosting.cs (GUI)"
    participant BUS as "ReleaseCostingService.cs (BUS)"
    participant UOW as "UnitOfWorkFactory + UnitOfWork (DAL)"
    participant DB as "MySQL (DevFlowAlmDb)"
    participant Main as "MainForm.cs (Header + Dashboard)"

    User->>GUI: Click nút "Lưu Worklog & Trừ Ngân sách"
    GUI->>GUI: BtnLogWork_Click() -> RunGuardedAsync() khóa nút, bật WaitCursor
    GUI->>BUS: await _releaseService.LogWorkAndBurnBudgetAsync(taskId, devId, date, 4h, note, actor)
    BUS->>UOW: await using var uow = _uowFactory.Create() (Mở DI Scope + DbContext mới)
    BUS->>UOW: await uow.BeginTransactionAsync()
    UOW->>DB: START TRANSACTION
    BUS->>UOW: Đọc WorkItem (track), Developer, Project (track), SprintAllocation (track)
    UOW->>DB: SELECT ... (qua 4 Repositories LINQ)
    BUS->>BUS: Tính cost = 4h * HourlyRate, kiểm tra SpentBudget <= TotalBudget (BR-08)
    BUS->>UOW: Ghi 5 bảng (WorkLogs, WorkItems, WorkItemHistories, SprintAllocations, Projects)
    BUS->>UOW: await uow.SaveChangesAsync() & CommitTransactionAsync()
    UOW->>DB: INSERT / UPDATE 5 bảng + COMMIT (hoặc ROLLBACK nếu lỗi!)
    BUS-->>GUI: Trả về WorkLogDto (gồm CostAmount đã chốt)
    UOW->>UOW: Hết khối await using -> DisposeAsync() đóng sạch Scope & kết nối MySQL
    GUI->>User: MessageBox.Show("Đã khấu trừ 1.400.000 VNĐ...")
    GUI->>GUI: await LoadProjectContextAsync() tải lại bảng WorkLogs
    GUI->>Main: await OnDataChangedAsync() -> cập nhật thanh Ngân sách Header & KPI Dashboard!
```

### Tóm tắt 6 điểm dừng chính của cú click đó trong code:
1. **`UcReleaseAndCosting.cs` → `BtnLogWork_Click`:** Kiểm tra người dùng đã chọn Task & Developer trong `ComboBox` chưa, rồi giao cho `RunGuardedAsync` gọi `_releaseService.LogWorkAndBurnBudgetAsync(...)`.
2. **`ReleaseCostingService.cs` → `LogWorkAndBurnBudgetAsync`:** Kiểm tra giờ công trong `0.5..16h`, mở `UnitOfWork` riêng qua `_uowFactory.Create()` và bật `BeginTransactionAsync()`.
3. **`WorkItemRepository` / `DeveloperRepository` / `ProjectRepository` / `SprintRepository` / `WorkLogRepository`:** Chạy truy vấn LINQ lấy các thực thể cần sửa (`track: true`) và chèn bản ghi mới.
4. **Kiểm tra chốt chặn `BR-08`:** Nếu `project.SpentBudget > project.TotalBudget`, lệnh `throw new InvalidOperationException(...)` nhảy thẳng sang khối `catch` gọi `RollbackTransactionAsync()`, rồi `throw` tiếp lên tầng GUI cho `RunGuardedAsync` bắt và hiện `MessageBox` màu vàng.
5. **Nếu hợp lệ:** Gọi `CommitTransactionAsync()`, trả về `WorkLogDto`, và khối `await using` tự gọi `UnitOfWork.DisposeAsync()` dọn sạch bộ nhớ.
6. **Cập nhật giao diện:** `UcReleaseAndCosting` nạp lại bảng `WorkLogs`, sau đó gọi callback `OnDataChangedAsync()` để `MainForm` cập nhật lại thanh `ProgressBar` ngân sách trên Header và 4 thẻ KPI ở `UcDashboardOverview`.

---

> **Gợi ý cách học thuộc nhanh trong 20 phút cho từng thành viên trước giờ vấn đáp:**
> - **Cả 4 thành viên cùng đọc kỹ:** Chương 1 (ký hiệu C#), Chương 2 (`Program.cs` & DI), Chương 4 (LINQ `GetFilteredAsync` & `UnitOfWorkFactory`), và Chương 6 (5 kỹ thuật WinForms).
> - **Thành viên 1 đọc sâu thêm:** Mục 5.2 (`ProjectBacklogService.cs`) + file `UcProjectAndBacklog.cs`.
> - **Thành viên 2 đọc sâu thêm:** Mục 5.3 (`SprintExecutionService.cs`) + file `UcSprintAndKanban.cs`.
> - **Thành viên 3 đọc sâu thêm:** Mục 5.4.A (`LogWorkAndBurnBudgetAsync` + `GetDashboardOverviewAsync`) + Chương 7 + file `UcReleaseAndCosting.cs` (Sub-tab 2: Worklog) & `UcDashboardOverview.cs`.
> - **Thành viên 4 đọc sâu thêm:** Mục 5.4.B (`CreateReleasePackageAsync`, `DeployReleaseAsync`, `RollbackEnvironmentAsync`) + file `UcReleaseAndCosting.cs` (Sub-tab 1: Release & thẻ Server động).
