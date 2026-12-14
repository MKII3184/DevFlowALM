# Cẩm nang Toàn diện từ A–Z về DevFlow ALM (Dành cho Người Không Biết Code)

> **Tài liệu này dành cho ai?**
> Dành cho **bất kỳ ai** — kể cả bạn chưa từng viết một dòng code nào — vẫn có thể đọc xong trong 10–15 phút để:
> 1. Hiểu rõ phần mềm **DevFlow ALM** làm nghề gì và giải quyết bài toán thực tế nào.
> 2. Tự tay tải về, điền mật khẩu và bật phần mềm lên chạy trên máy Windows mà không sợ nhầm.
> 3. Biết đọc từng con số và bấm từng nút trên cả **6 màn hình** (có hình chụp thật minh họa).
> 4. Hiểu bản chất các khái niệm kỹ thuật (*3 tầng, DI, Bất đồng bộ, Transaction, LINQ*) bằng **ví dụ đời thường** để tự tin trình bày hoặc trả lời câu hỏi.

---

## Mục lục Nhanh
- [Phần 1 — Bức tranh Toàn cảnh: Phần mềm này làm gì?](#phần-1--bức-tranh-toàn-cảnh-phần-mềm-này-làm-gì)
- [Phần 2 — Hướng dẫn Tự Cài Đặt & Mở Phần Mềm Từ Con Số 0](#phần-2--hướng-dẫn-tự-cài-đặt--mở-phần-mềm-từ-con-số-0)
- [Phần 3 — Cẩm nang Bấm Từng Nút Trên Cả 6 Màn Hình](#phần-3--cẩm-nang-bấm-từng-nút-trên-cả-6-màn-hình)
- [Phần 4 — Hiểu Bản Chất Kỹ Thuật Qua Ví Dụ Đời Thường](#phần-4--hiểu-bản-chất-kỹ-thuật-qua-ví-dụ-đời-thường)
- [Phần 5 — Kịch bản Demo 5 Phút & Hỏi – Đáp Nhanh (FAQ)](#phần-5--kịch-bản-demo-5-phút--hỏi--đáp-nhanh-faq)

---

## Phần 1 — Bức tranh Toàn cảnh: Phần mềm này làm gì?

### 1.1. Câu chuyện đời thường để hiểu ngay trong 30 giây

Hãy tưởng tượng bạn là **Giám đốc điều hành một công ty sản xuất phần mềm** vừa ký hợp đồng làm một hệ thống lớn trị giá **450 triệu đồng** cho khách hàng. Bạn có 5 kỹ sư với mức lương theo giờ khác nhau (người 200.000đ/giờ, người 350.000đ/giờ).

Nếu chỉ quản lý bằng giấy tờ hoặc file Excel rời rạc, công ty sẽ lập tức gặp **5 rắc rối chí mạng**:
1. **Giao việc quá sức:** Một kỹ sư chỉ làm được tối đa 60 giờ trong 2 tuần, nhưng sếp cứ giao dồn 90 giờ → nhân viên kiệt sức, trễ hạn cả dự án.
2. **Không biết công việc đang tắc ở khâu nào:** Không rõ tính năng mới đã viết xong chưa, đã qua kiểm thử chưa, ai là người duyệt, khi có lỗi thì không biết truy trách nhiệm ai.
3. **Vỡ ngân sách lúc nào không hay:** Nhân viên cứ làm ngày làm đêm nhưng đến cuối tháng mới cộng sổ thì tiền lương đã vượt quá 450 triệu hợp đồng!
4. **Đưa nhầm hàng lỗi ra cho khách dùng:** Chưa kiểm tra trên máy chạy thử mà kỹ sư đã đẩy thẳng bản cập nhật lên hệ thống chính → khách hàng bị sập web!
5. **Sự cố xảy ra không kịp cứu:** Bản mới đưa lên bị lỗi nghiêm trọng nhưng không biết quay về bản cũ chạy ổn định kiểu gì.

**DevFlow ALM** được xây dựng để **giải quyết trọn vẹn 5 rắc rối đó trên cùng một phần mềm duy nhất** — giống như "bộ não điều phối" kiểm soát toàn bộ vòng đời một dự án phần mềm từ lúc ký hợp đồng đến khi bàn giao cho khách hàng!

```mermaid
flowchart LR
    B1["1. Khởi tạo Dự án\n(Tự dựng sẵn 3 Máy chủ\n& 2 việc mẫu)"]
    B2["2. Gom đầu việc\nvào Kho Backlog\n& Tuyển nhân sự"]
    B3["3. Chia việc vào Đợt\n(Sprint) kèm khóa\nchống quá tải 100%"]
    B4["4. Theo dõi tiến độ\nKanban & Chấm công\ntrừ Ngân sách"]
    B5["5. Đóng gói phiên bản\n(v1.1.0) & Qua trạm\nkiểm duyệt STAGING"]
    B6["6. Lên máy chủ thật\nPRODUCTION (hoặc\nThu hồi Rollback nếu lỗi)"]

    B1 --> B2 --> B3 --> B4 --> B5 --> B6
```

### 1.2. Từ điển "Tiếng IT → Tiếng Đời Thường" (14 thuật ngữ xuất hiện trên màn hình)

Đừng lo nếu trên màn hình bạn thấy nhiều chữ tiếng Anh chuyên ngành — bảng dưới đây "dịch" toàn bộ sang tiếng đời thường:

| Chữ trên màn hình | Nghĩa đời thường cực dễ hiểu | Ví dụ trong thực tế |
| :--- | :--- | :--- |
| **Project (Dự án)** | Một hợp đồng làm phần mềm trọn gói với khách hàng | Hợp đồng làm hệ thống *CloudGate* ngân sách 450 triệu |
| **Product Backlog (Kho việc)** | Danh sách tổng tất cả các đầu việc cần làm của dự án, chưa chia cho ai | Cuốn sổ liệt kê 10 tính năng khách hàng đặt làm |
| **WorkItem / Task (Hạng mục)** | Một đầu việc cụ thể (tính năng mới, sửa lỗi, tối ưu hệ thống...) | Việc `CLD-102`: *Xây dựng bộ giới hạn lưu lượng* (dự kiến 30 giờ) |
| **Story Points (SP)** | Điểm ước lượng độ khó của công việc (từ 1 đến 21 điểm) | 3 SP = việc dễ; 8 SP = việc khó, nhiều kỹ thuật |
| **Sprint (Đợt chạy nước rút)** | Một chu kỳ làm việc ngắn (thường dài 2 tuần) có mục tiêu rõ ràng | *Sprint 02* từ ngày 01/12 đến 14/12 |
| **Capacity (Quỹ giờ / Sức chứa)** | Số giờ tối đa 1 nhân viên có thể nhận trong 1 Sprint | Anh Quân có quỹ 60 giờ; chị Lan Anh có quỹ 80 giờ |
| **Capacity Guard (Chốt chặn quá tải)** | Hàng rào tự động ngăn không cho giao vượt 100% quỹ giờ của nhân viên | Anh Quân còn trống 20h mà giao thêm 25h → máy **từ chối thẳng tay** |
| **Kanban (Bảng tiến độ)** | Dây chuyền 5 bước tuần tự của 1 công việc | `Todo` (Chờ) → `InProgress` (Đang làm) → `CodeReview` (Soát bài) → `QAVerify` (Kiểm thử) → `Done` (Xong) |
| **Audit Trail (Sổ nhật ký camera)** | Bảng ghi tự động không thể xóa: *Ai* vừa đổi trạng thái gì, *lúc mấy giờ*, *lý do gì* | *"09/12 00:00 — Phạm Ngọc Hà chuyển QAVerify → Done"* |
| **Worklog (Chấm công giờ làm)** | Nhân viên khai báo hôm nay làm mấy tiếng cho việc nào để tự nhân ra tiền | Chị Lan Anh làm 4 tiếng × 250.000đ/h = trừ **1.000.000đ** vào ngân sách |
| **Release Package (Gói phát hành)** | Gom các công việc đã xong (`Done`) đóng thành một "thùng thành phẩm" có số phiên bản | Phiên bản **`v1.0.0`** hoặc **`v1.1.0`** kèm danh sách tính năng mới (*Release Notes*) |
| **DEV / STAGING / PRODUCTION** | 3 máy chủ theo 3 cấp độ an toàn:<br>• **DEV:** Phòng nháp của lập trình viên<br>• **STAGING:** Phòng chạy thử giống thật 100%<br>• **PRODUCTION:** Cửa hàng thật khách hàng đang dùng | Món ăn mới nấu xong ở bếp nháp (`DEV`) → mang cho đầu bếp trưởng nếm thử (`STAGING`) → đạt mới bưng ra bàn khách (`PRODUCTION`) |
| **Quality Gate (Trạm gác chất lượng)** | Quy định bắt buộc: bản mới **phải chạy qua STAGING** rồi mới được phép đưa lên **PRODUCTION** | Bấm đưa thẳng `v1.1.0` lên `PRODUCTION` khi chưa qua `STAGING` → phần mềm báo chặn! |
| **Hotfix Bypass & Emergency Rollback** | • **Hotfix Bypass:** Luồng ưu tiên khẩn cấp (chỉ mở khi gói có chứa bản vá lỗi khẩn `Hotfix`)<br>• **Rollback khẩn cấp:** Nút "quay ngược thời gian" rút ngay bản lỗi khỏi máy chủ và bật lại bản cũ đang chạy êm | Bản `v2.0.0` vừa lên bị lỗi → bấm 1 nút **Rollback** → máy chủ lập tức quay lại `v1.0.0` và trả việc lỗi về cho QA kiểm tra lại |

---

## Phần 2 — Hướng dẫn Tự Cài Đặt & Mở Phần Mềm Từ Con Số 0

> **Yên tâm:** Bạn **không cần biết lập trình**, không cần tự tạo bảng dữ liệu bằng tay. Chỉ cần làm đúng **5 bước** bên dưới trên máy tính **Windows 10 hoặc Windows 11**.

### Bước 1: Cài bộ khung chạy phần mềm (.NET 10)
Phần mềm này chạy trên nền tảng **.NET 10** của Microsoft (giống như muốn đọc file Word thì máy cần cài Microsoft Word vậy).
1. Mở trình duyệt web (Chrome / Edge) và truy cập: https://dotnet.microsoft.com/download/dotnet/10.0
2. Tìm mục **.NET 10.0 SDK** → dòng **Windows** → bấm tải bản **`x64`** (nếu máy bạn là Windows thông thường).
3. Tải xong thì nháy đúp file vừa tải → bấm **Install** → chờ thanh màu xanh chạy hết → bấm **Close**.

### Bước 2: Kiểm tra xem MySQL (nơi lưu dữ liệu) đã bật chưa
Toàn bộ danh sách dự án, nhân viên, công việc đều được lưu an toàn trong kho dữ liệu **MySQL**.
- Nếu máy bạn đã cài **MySQL Server** (hoặc **XAMPP / Laragon**):
  - **Cách kiểm tra trên Windows:** Nhấn tổ hợp phím **`Windows + R`** → gõ chữ `services.msc` → nhấn **Enter**.
  - Kéo xuống tìm dòng có chữ **`MySQL`** (ví dụ `MySQL80` hoặc `MySQL84`). Nhìn cột **Status**: nếu thấy chữ **`Running`** là đã bật sẵn! Nếu đang trống thì chuột phải vào dòng đó → chọn **Start**.
  - *(Nếu bạn dùng XAMPP: chỉ cần mở XAMPP Control Panel lên và bấm nút **Start** ở dòng **MySQL** cho đến khi chữ MySQL chuyển sang nền màu xanh lá).*
- **Ghi nhớ 1 thông tin duy nhất:** Mật khẩu tài khoản `root` của MySQL trên máy bạn là gì? *(Nếu bạn dùng XAMPP mặc định thì mật khẩu thường để trống; nếu cài MySQL Installer thì là mật khẩu bạn đặt lúc cài).*

> **Lưu ý cực tiện:** Bạn **KHÔNG cần** tự mở MySQL lên tạo database hay tạo bảng gì cả! Khi mở phần mềm DevFlow ALM lần đầu, nó sẽ **tự động tạo sẵn kho dữ liệu `DevFlowAlmDb` gồm 10 bảng và nạp sẵn toàn bộ dữ liệu mẫu** cho bạn dùng thử ngay lập tức.

### Bước 3: Tải bộ phần mềm về máy

#### Cách A — Dành cho người KHÔNG biết dùng Git (Nhanh & Dễ nhất)
1. Mở đường link GitHub của dự án: **https://github.com/MKII3184/DevFlowALM**
2. Bấm vào nút màu xanh lá **`<> Code`** ở góc trên bên phải.
3. Bấm chọn **`Download ZIP`** ở dòng cuối cùng để tải file nén về máy.
4. Tìm file `DevFlowALM-main.zip` trong thư mục `Downloads` → chuột phải vào nó → chọn **`Extract All...` (Giải nén)** → giải nén ra một thư mục gọn gàng (ví dụ trên Desktop).

#### Cách B — Dành cho người đã cài Git
Mở PowerShell tại thư mục muốn lưu và chạy:
```powershell
git clone https://github.com/MKII3184/DevFlowALM.git
cd DevFlowALM
```

### Bước 4: Điền mật khẩu MySQL của máy bạn bằng Notepad
Vì kho mã nguồn trên GitHub ở chế độ công khai nên mật khẩu thật đã được giấu đi thành chữ mẫu `YOUR_MYSQL_PASSWORD`. Bạn cần thay chữ mẫu này bằng mật khẩu MySQL trên máy mình:

1. Mở thư mục `DevFlowALM` (hoặc `DevFlowALM-main`) bạn vừa tải về.
2. Nháy đúp vào thư mục con **`DevFlowALM.GUI`**.
3. Tìm tệp tên là **`App.config`** → chuột phải vào nó → chọn **Open with** → chọn **Notepad**.
4. Tìm dòng có chữ:
   ```xml
   connectionString="server=localhost;port=3306;database=DevFlowAlmDb;user=root;password=YOUR_MYSQL_PASSWORD;"
   ```
5. Bôi đen đúng cụm chữ **`YOUR_MYSQL_PASSWORD`** và gõ mật khẩu MySQL của máy bạn vào thay thế *(ví dụ nếu mật khẩu của bạn là `123456` thì sửa thành `password=123456;`; nếu dùng XAMPP không có mật khẩu thì xóa chữ đó đi để thành `password=;`)*.
6. Nhấn **`Ctrl + S`** để lưu tệp lại, rồi tắt Notepad.

> *(Tùy chọn: Nếu sau này bạn muốn chạy thêm bộ kiểm tra tự động 9 bài test thì mở thêm tệp `DevFlowALM.Verifier/App.config` và sửa mật khẩu y hệt như trên).*

### Bước 5: Mở phần mềm lên chạy!

#### Cách A — Không cần cài Visual Studio (Chỉ tốn 10 giây)
1. Quay ra thư mục gốc **`DevFlowALM`** (nơi nhìn thấy tệp `DevFlowALM.sln` và thư mục `DevFlowALM.GUI`).
2. Bấm chuột vào **thanh địa chỉ đường dẫn** ở phía trên cùng của cửa sổ File Explorer (chỗ hiện `C:\...\DevFlowALM`), gõ chữ **`powershell`** rồi nhấn phím **Enter**. Một cửa sổ nền xanh/đen sẽ hiện ra.
3. Copy đúng dòng lệnh dưới đây, chuột phải để dán vào cửa sổ đó rồi nhấn **Enter**:
   ```powershell
   dotnet run --project DevFlowALM.GUI/DevFlowALM.GUI.csproj
   ```
4. Đợi khoảng 5–10 giây cho lần chạy đầu tiên (phần mềm tự tải thư viện, tự tạo 10 bảng MySQL và nạp sẵn dữ liệu mẫu). Ngay sau đó **cửa sổ ứng dụng DevFlow ALM sẽ tự động bật lên**!

#### Cách B — Nếu máy đã có sẵn phần mềm Visual Studio
1. Nháy đúp chuột vào tệp **`DevFlowALM.sln`** để mở bằng Visual Studio.
2. Nhìn cột **Solution Explorer** bên tay phải → chuột phải vào dòng **`DevFlowALM.GUI`** → chọn **Set as Startup Project** (tên dòng đó sẽ in đậm lên).
3. Bấm nút **mũi tên tam giác màu xanh lá** ở thanh trên cùng (hoặc nhấn phím **`F5`** trên bàn phím) để chạy.

---

## Phần 3 — Cẩm nang Bấm Từng Nút Trên Cả 6 Màn Hình

Khi mở phần mềm lên, bạn sẽ thấy một **Thanh tiêu đề màu xanh đen (Header)** luôn cố định ở trên cùng của mọi màn hình:

- **Ô `Dự án đang chọn`:** Bấm để chuyển đổi qua lại giữa các dự án (mặc định có sẵn 2 dự án mẫu là `[PRJ-CLOUD]` và `[PRJ-AIOPS]`). Đổi dự án ở đây thì toàn bộ số liệu ở tất cả các tab bên dưới đều tự động đổi theo!
- **Ô `Người vận hành (Audit)`:** Giả lập xem *ai đang ngồi trước màn hình bấm chuột* (ví dụ: TechLead Nguyễn Minh Quân, QA Phạm Ngọc Hà, DevOps Vũ Quốc Bảo...). Mọi thao tác của bạn sẽ được ghi đúng tên người này vào sổ nhật ký lịch sử!
- **Thanh `Ngân sách`:** Hiển thị ngay bạn đã tiêu bao nhiêu % và bao nhiêu tiền trong tổng ngân sách dự án.
- **Huy hiệu màu xanh lá `PROD: v1.0.0`:** Cho biết phiên bản phần mềm nào đang chạy thật phục vụ khách hàng trên máy chủ Production.
- **Nút `Làm mới`:** Tải lại toàn bộ dữ liệu mới nhất từ MySQL.

Ngay bên dưới thanh tiêu đề là **4 Tab lớn**, mở ra tổng cộng **6 màn hình** nghiệp vụ như sau:

---

### Màn hình 1: Dashboard Tổng quan (KPI) — Đọc "sức khỏe" dự án trong 5 giây

![Dashboard Tổng quan KPI](screenshots/01_dashboard.png)

Màn hình này giống như **bảng đồng hồ trên xe hơi** — chỉ dùng để xem tổng quan, giúp sếp nắm toàn cảnh mà không cần bấm vào từng mục:
1. **4 thẻ số lớn trên cùng:**
   - *Ngân sách đã sử dụng:* Tổng tiền đã chi / Tổng ngân sách + Tổng số giờ đã làm.
   - *Tiến độ hoàn thành Work Items:* Đã xong bao nhiêu việc trên tổng số việc (`3 / 10 Items`).
   - *Sprint Active & Tải Team:* Mức độ bận rộn trung bình của cả đội ngũ trong đợt hiện tại (`42,0% Tải TB`).
   - *Phiên bản Production Live:* Phiên bản đang chạy ngoài thị trường (`v1.0.0`), số lần cập nhật và số sự cố phải thu hồi.
2. **Dải giữa (3 thẻ máy chủ):** Nhìn lướt qua biết ngay 3 máy chủ `DEV`, `STAGING`, `PRODUCTION` đang chạy phiên bản nào và trạng thái sức khỏe (`Healthy` = Khỏe mạnh).
3. **2 bảng dưới cùng:**
   - *Trái:* Bảng xem nhanh ai đang rảnh, ai đang sắp quá tải giờ làm (`% Tải`).
   - *Phải:* 5 lần đưa bản mới lên máy chủ gần nhất.

---

### Màn hình 2 (Thành viên 1): Product Backlog & Lọc Tìm Công Việc

*(Vào tab **Phân hệ 1: Dự án, Nhân sự & Backlog (TV1)** → Tab con **1. Product Backlog & Lọc LINQ Đa tiêu chí**)*

![Product Backlog](screenshots/02_backlog.png)

Đây là **kho chứa toàn bộ đầu việc** của dự án:
- **Thanh lọc phía trên cùng:** Bạn có thể kết hợp lọc cùng lúc theo **Loại** (*Feature = Tính năng mới, Bug = Sửa lỗi, Hotfix = Vá khẩn cấp, TechDebt = Tối ưu kỹ thuật*), **Trạng thái**, ô tích **"Chỉ hiện Backlog chưa vào Sprint"**, hoặc gõ từ khóa vào ô tìm kiếm rồi nhấn `Enter` / bấm **`Lọc (LINQ)`**. Bấm **`Xóa lọc`** để hiện lại tất cả.
- **Bảng danh sách bên trái:** Tự động tô **chữ đỏ đậm** cho việc cực kỳ khẩn cấp (`Critical`), **chữ cam** cho việc ưu tiên cao (`High`), **chữ xanh lá** cho việc đã xong (`Done`/`Released`).
- **Khung nhập liệu bên phải:**
  - Muốn **thêm việc mới:** Bấm **`Nhập mới`** → điền *Mã ItemKey* (ví dụ `CLD-111`), *Tiêu đề*, chọn *Loại*, *Độ ưu tiên*, *Story Points*, *Giờ ước* → bấm nút xanh lá **`Thêm mới`**.
  - Muốn **sửa việc cũ:** Bấm chọn 1 dòng trên bảng trái → dữ liệu tự đổ sang phải → sửa thông tin → bấm nút xanh dương **`Lưu sửa`**.
  - Muốn **xóa việc:** Bấm chọn 1 dòng trên bảng trái → bấm nút đỏ **`Xóa (BR-04)`**.
  - **Điểm thông minh cần để ý:** Bạn sẽ thấy nếu chọn việc đã đưa vào làm rồi (ví dụ `Done` hoặc `InProgress`), nút **`Xóa (BR-04)` tự động bị làm mờ đi**! Đó không phải lỗi, mà là **luật bảo vệ dữ liệu**: việc người ta đã làm rồi thì không được phép xóa mất dấu vết công sức và tiền bạc; chỉ được xóa việc còn nằm mới tinh trong kho `Backlog`!

---

### Màn hình 3 (Thành viên 1): Quản trị Dự án (Bootstrap) & Hồ sơ Nhân sự

*(Vào tab **Phân hệ 1** → Tab con **2. Quản trị Dự án (Bootstrap Transaction) & Nhân sự Developer**)*

![Quản trị Dự án và Nhân sự](screenshots/03_projects_devs.png)

Màn hình chia làm 2 nửa đối xứng cực rõ ràng:
- **Nửa bên trái — Quản trị Dự án:**
  - **Tạo dự án mới chỉ bằng 1 cú bấm:** Bấm **`Nhập mới`** → nhập *Mã dự án* (ví dụ `PRJ-SHOP`), *Khách hàng*, *Tên dự án*, *Ngân sách*, *Quỹ giờ*, *Ngày bắt đầu/kết thúc* → giữ dấu tích màu xanh **"Tự động sinh 3 Server (DEV / STAGING / PROD) + 2 Starter Backlog"** → bấm nút xanh lá **`Khởi tạo Bootstrap (Tx #1)`**.
  - *Điều kỳ diệu xảy ra sau 1 giây:* Phần mềm không chỉ tạo 1 dự án rỗng, mà **tự dựng đồng bộ luôn 3 máy chủ + 2 công việc khởi đầu** cho dự án mới đó! Nếu có bất kỳ lỗi nào (như trùng mã dự án), tất cả sẽ hủy sạch chứ không bao giờ tạo dở dang.
  - **Sửa dự án:** Click vào 1 dự án ở bảng phía trên → sửa tên, ngân sách hoặc ngày kết thúc → bấm **`Lưu sửa Dự án`**. *(Phần mềm sẽ tự chặn nếu bạn cố hạ ngân sách xuống thấp hơn số tiền đã chi!).*
- **Nửa bên phải — Hồ sơ Nhân sự Developer:**
  - Quản lý danh sách nhân viên kèm **Đơn giá giờ công (đ/h)** (dùng để tính tiền ngân sách) và **Cap/Sprint** (quỹ giờ làm tối đa mặc định mỗi đợt).
  - Bấm **`Mới`** → điền thông tin → **`Thêm Dev`** để tuyển thêm người; click 1 nhân viên để **`Cập nhật`**; hoặc bấm nút vàng **`Bật / Tắt Active`** để đánh dấu nhân viên đang nghỉ phép/tạm ngưng (tạm ẩn khỏi danh sách chấm công mới nhưng vẫn giữ nguyên lịch sử làm việc cũ).

---

### Màn hình 4 (Thành viên 2): Chia việc vào Sprint, Chống quá tải & Bảng Kanban

*(Vào tab **Phân hệ 2: Lập Sprint, Capacity & Kanban (TV2)**)*

![Lập Sprint Capacity và Kanban](screenshots/04_sprint_kanban.png)

Đây là màn hình **điều phối công việc hằng ngày** của trưởng nhóm (Scrum Master), gồm 4 khung cực trực quan:
1. **Thanh trên cùng:** Chọn đợt `Sprint` muốn xem; bấm **`+ Tạo Sprint mới`** để mở đợt làm việc mới (phần mềm tự chia sẵn bảng quỹ giờ cho cả 5 nhân viên); bấm **`Kích hoạt`** để chuyển đợt mới thành đợt đang chạy (*mỗi dự án chỉ được chạy 1 Sprint tại một thời điểm để tránh dàn trải*).
2. **Khung Trên-Trái (Quỹ giờ Capacity) & Khung Trên-Phải (Phân bổ Backlog — Chống quá tải):**
   - Nhìn bảng trái: Nhân viên nào tải từ **75% trở lên** sẽ tự tô nền **vàng cảnh báo** (như chị *Trần Thị Lan Anh — 75,0%*), từ **95% trở lên** sẽ tô nền **đỏ**.
   - **Hãy thử ngay tính năng "Chốt chặn quá tải":**
     1. Click chọn **Trần Thị Lan Anh** ở bảng trái (chị đang làm 60h/80h, chỉ còn trống **20 giờ**).
     2. Nhìn sang khung phải, tích chọn 2 công việc: `CLD-108 (16h)` và `CLD-109 (26h)` (tổng cộng +42 giờ).
     3. Lập tức dòng chữ dự báo phía dưới đổi sang **MÀU ĐỎ**: *`Dự kiến: 102h / 80h [VƯỢT TẢI - SẼ ROLLBACK!]`*.
     4. Cố bấm nút xanh dương **`Phân bổ vào Sprint`** → phần mềm hiện bảng cảnh báo chặn lại ngay và **không giao bất kỳ việc nào trong 2 việc đó** (bảo vệ nhân viên tuyệt đối!).
     5. Bỏ tích `CLD-109`, chỉ giữ `CLD-108 (16h)` → dòng dự báo đổi sang **MÀU XANH `[HỢP LỆ]`** (76h/80h) → bấm **`Phân bổ vào Sprint`** → thành công ngay!
3. **Khung Dưới-Trái (Bảng tiến độ Kanban) & Khung Dưới-Phải (Sổ nhật ký Audit Trail):**
   - Click 1 công việc ở bảng dưới-trái → bảng dưới-phải lập tức hiện toàn bộ lịch sử ai đã làm gì với việc này.
   - Chọn trạng thái bước tiếp theo ở ô `Chuyển sang`, gõ ghi chú rồi bấm **`Chuyển trạng thái`**.
   - *Lưu ý:* Phần mềm bắt buộc đi đúng quy trình (`Todo → InProgress → CodeReview → QAVerify → Done`). Nếu cố nhảy cóc từ `Todo` lên thẳng `Done`, phần mềm sẽ **chặn ngay** để tránh làm ẩu bỏ qua bước kiểm thử!
4. **Đóng Sprint & Tự động chuyển việc tồn (Rollover):**
   - Cuối đợt, chọn `Đích Rollover` ở thanh trên cùng (chuyển sang Sprint kế tiếp hoặc trả về kho Backlog), rồi bấm nút cam **`Đóng Sprint & Rollover`**.
   - Những việc đã `Done` sẽ được chốt thành tích; mọi việc còn dang dở sẽ tự động được phần mềm bưng sang Sprint tiếp theo và ghi sổ nhật ký đầy đủ!

---

### Màn hình 5 (Thành viên 3): Đóng gói Phiên bản, Đưa lên Máy chủ & Thu hồi Khẩn cấp

*(Vào tab **Phân hệ 3: Worklog, Release & Deploy Server (TV3)** → Tab con **1. Đóng gói Release, Triển khai Server (Quality Gate) & Rollback**)*

![Release và Server Deployment](screenshots/05_release_servers.png)

Đây là màn hình **vận hành phát hành sản phẩm** (DevOps) — rất thích hợp để trình diễn:
1. **Khung Trên-Trái (Đóng gói bản phát hành):**
   - Tích chọn các công việc đã hoàn thành (`Done`) trong danh sách (ví dụ `CLD-102` và `CLD-103`).
   - Nhập `Version` (ví dụ **`v1.1.0`**), `Build` (ví dụ **`build-20261215.1`**), `Tiêu đề` → bấm nút tím **`Đóng gói Release Package & Tự sinh Release Notes`**.
   - Phần mềm sẽ tự gom chúng vào gói `v1.1.0` và tự viết luôn bản mô tả tính năng (*Release Notes*) hiện ở khung xám bên phải!
2. **Khung Dưới-Trái (3 Thẻ Máy chủ `DEV` / `STAGING` / `PROD` — Trạm gác Quality Gate):**
   - Click chọn dòng **`v1.1.0`** ở bảng trên-phải (chú ý cột **`Qua STG?`** đang là **`False`**).
   - **Thử nghiệm Trạm gác chất lượng:** Bấm nút **`Deploy bản đang chọn`** ngay trên thẻ màu đỏ **`[PROD]`** → phần mềm **CHẶN NGAY LẬP TỨC** vì `v1.1.0` chưa hề được chạy thử trên `STAGING`! *(Trừ khi gói đó chứa bản vá khẩn `Hotfix` và bạn chủ động tích ô đỏ "Cho phép Emergency Hotfix Bypass").*
   - Bây giờ bấm **`Deploy bản đang chọn`** ở thẻ màu vàng **`[STAGING]`** → thành công, cột `Qua STG?` lập tức đổi thành **`True`**!
   - Lúc này mới bấm **`Deploy bản đang chọn`** ở thẻ màu đỏ **`[PROD]`** → thành công! Chữ trên thẻ đỏ đổi thành `Live: v1.1.0`, bản trước là `v1.0.0`, và **nút đỏ `Rollback khẩn cấp` lập tức sáng lên**!
3. **Thử nghiệm Nút đỏ "Thu hồi khẩn cấp" (Emergency Rollback):**
   - Giả sử `v1.1.0` vừa đưa lên phục vụ khách hàng thì phát sinh lỗi.
   - Bấm nút đỏ **`Rollback khẩn cấp`** trên thẻ `[PROD]` → xác nhận `Yes`.
   - *Kết quả chỉ trong 1 tích tắc:* Máy chủ `[PROD]` quay ngược về chạy **`v1.0.0`**, gói `v1.1.0` bị đóng dấu lỗi (`RolledBack`), toàn bộ công việc nằm trong `v1.1.0` tự động mở lại trạng thái `QAVerify` đẩy về cho bộ phận QA kiểm tra, và nhật ký bên phải ghi thêm 1 dòng `Rollback` rõ ràng!

---

### Màn hình 6 (Thành viên 3): Chấm công Giờ làm (Worklog) & Trừ tiền Ngân sách

*(Vào tab **Phân hệ 3** → Tab con **2. Ghi nhận Giờ công Worklog & Khấu trừ Ngân sách Dự án**)*

![Worklog và Ngân sách](screenshots/06_worklog_costing.png)

- **Nửa bên trái (Form chấm công):**
  1. Chọn **Hạng mục Task** đang thực hiện trong Sprint.
  2. Chọn **Developer** đã làm việc đó (cạnh tên có hiện rõ đơn giá, ví dụ `Nguyễn Minh Quân - 350.000đ/h`).
  3. Chọn **Ngày làm việc** và chỉnh **Số giờ (h)** (ví dụ `4,0`).
  4. Ngay khi bạn bấm tăng/giảm số giờ hoặc đổi người, dòng chữ xanh lá **`Chi phí phát sinh`** tự động nhân tiền ngay trước mắt: **`1.400.000 VNĐ (4h × 350.000đ/h)`**.
  5. Gõ nội dung công việc rồi bấm nút xanh lá **`Lưu Worklog & Trừ Ngân sách (Transaction)`**.
- **Điều gì tự động xảy ra đằng sau?**
  - Phần mềm kiểm tra xem cộng thêm khoản này có bị **vượt tổng ngân sách dự án** không. Nếu vượt, nó **chặn lại và hủy toàn bộ**!
  - Nếu hợp lệ: ghi 1 dòng vào bảng nhật ký bên phải, cộng dồn số giờ thực tế vào công việc, trừ tiền vào ngân sách dự án (thanh tiến độ trên đầu cửa sổ nhích lên ngay), và nếu công việc đó đang ở trạng thái `Todo` thì tự động chuyển sang `InProgress` (vì đã có người bắt tay vào làm rồi!).
  - **Điểm tinh tế về kế toán:** Đơn giá giờ công lúc chấm công được "chụp ảnh khóa cứng" vào từng dòng nhật ký. Sau này nhân viên đó có được tăng lương thì các khoản chi phí trong quá khứ **không bao giờ bị sai lệch**!

---

## Phần 4 — Hiểu Bản Chất Kỹ Thuật Qua Ví Dụ Đời Thường

Nếu bạn không chuyên về lập trình nhưng muốn hiểu (hoặc giải thích cho người khác / giảng viên) **tại sao phần mềm này được thiết kế chuẩn kỹ thuật**, chỉ cần nhớ **5 ví dụ đời thường** sau đây:

### 1. Kiến trúc 3 Tầng (`GUI` – `BUS` – `DAL`) là gì?
Hãy tưởng tượng một **Nhà hàng sang trọng có 3 bộ phận tách biệt**:
- **Tầng `GUI` (Màn hình WinForms) = Nhân viên phục vụ ngoài sảnh:** Chỉ làm nhiệm vụ bày biện bàn ghế cho đẹp, nhận yêu cầu bấm nút của khách và bưng kết quả ra. *Khách và nhân viên phục vụ tuyệt đối không được tự ý chạy thẳng xuống kho lạnh lục đồ!* (Trong code: project `DevFlowALM.GUI` không hề kết nối trực tiếp tới `DAL` hay `MySQL`).
- **Tầng `BUS` (Services) = Bếp trưởng kiểm soát chất lượng:** Nhận phiếu yêu cầu từ ngoài sảnh, kiểm tra mọi quy định nghiêm ngặt (có vượt 100% quỹ giờ không? có vượt ngân sách không? đã qua phòng thử `STAGING` chưa?) rồi mới ra lệnh chế biến.
- **Tầng `DAL` (Repositories & DbContext) = Thủ kho:** Người duy nhất cầm chìa khóa kho lạnh **MySQL**, chuyên lấy dữ liệu lên và cất dữ liệu xuống theo đúng lệnh của Bếp trưởng.
- **Tầng `Entities` (Entities & DTOs) = Cái khay đựng thức ăn:** Dùng chung để chuyền dữ liệu gọn gàng qua lại giữa 3 bộ phận.

### 2. Dependency Injection (DI — Tiêm phụ thuộc) là gì?
Hãy tưởng tượng cái **quạt điện cắm vào ổ điện tường**:
- **Cách code cũ (không dùng DI):** Hàn chết dây đồng của cái quạt thẳng vào bức tường — muốn thay cái quạt mới hoặc kiểm tra thử thì phải đập cả mảng tường!
- **Cách dùng DI trong DevFlow ALM:** Các màn hình không tự "tự chế" các bộ xử lý bên trong, mà chỉ khai báo *"Tôi cần một đầu cắm theo chuẩn `IProjectBacklogService`"*. Lúc khởi động ở `Program.cs`, bộ tổng đài (**DI Container**) sẽ tự động cắm đúng bộ xử lý thật vào cho từng màn hình. Nhờ vậy code cực kỳ gọn gàng, dễ thay thế và dễ kiểm thử tự động!

### 3. Lập trình Bất đồng bộ (`async` / `await`) là gì?
Hãy tưởng tượng **Quán trà sữa đông khách**:
- **Cách đồng bộ cũ:** Khách A gọi 1 ly trà sữa, nhân viên thu ngân đứng chết trân nhìn máy pha suốt 3 phút cho xong rồi mới chịu hỏi khách B → trên phần mềm WinForms, hiện tượng đó chính là cửa sổ bị **treo trắng màn hình ("Not Responding")** mỗi lần chờ MySQL trả dữ liệu!
- **Cách bất đồng bộ (`async` / `await`):** Thu ngân nhận đơn của khách A, đưa 1 cái **thẻ rung (`Task`)** rồi tiếp tục giữ màn hình mượt mà. Khi MySQL lấy dữ liệu xong, thẻ rung báo hiệu (`await` hoàn tất) và màn hình lập tức hiển thị kết quả lên bảng!

### 4. Giao dịch Đa bảng (`ACID Transaction` — `Commit` & `Rollback`) là gì?
Hãy tưởng tượng thao tác **Chuyển khoản ngân hàng 1 triệu từ tài khoản A sang tài khoản B** (gồm 2 bước: Trừ 1 triệu ở A, Cộng 1 triệu vào B):
- Nếu bước 1 trừ tiền A xong mà mạng bị đứt trước khi kịp cộng tiền cho B → tiền bị bốc hơi!
- **Transaction** gom nhiều thao tác trên nhiều bảng (3 đến 5 bảng cùng lúc) vào chung một **chiếc hộp nguyên tử**:
  - Nếu **tất cả các bước đều hợp lệ và thành công** → đóng dấu **`Commit`** (lưu vĩnh viễn tất cả cùng lúc).
  - Nếu **bất kỳ bước nào bị lỗi hoặc vi phạm luật** (như giao Task thứ 2 bị vượt quỹ giờ của Developer, hoặc ghi Worklog bị lố ngân sách) → nhấn nút **`Rollback`** (hủy toàn bộ như chưa từng bấm nút, không bao giờ để lại dữ liệu rác hay lệch sổ!).

### 5. EF Core Code First & LINQ là gì?
- **EF Core Code First:** Thay vì phải gõ hàng trăm dòng lệnh SQL thủ công để tạo 10 bảng trong MySQL, lập trình viên chỉ cần mô tả bản thiết kế 10 đối tượng bằng C#, rồi EF Core tự động dịch thành lệnh SQL dựng nguyên hệ thống bảng và khóa ngoại chính xác 100% (*Migration*).
- **LINQ:** Giống như một **phiên dịch viên thông minh** — cho phép viết các câu điều kiện lọc, tìm kiếm, cộng tổng ngân sách bằng cú pháp C# dễ đọc và an toàn, sau đó tự động dịch sang câu lệnh SQL tối ưu để hỏi MySQL.

---

## Phần 5 — Kịch bản Demo 5 Phút & Hỏi – Đáp Nhanh (FAQ)

### 5.1. Kịch bản trải nghiệm / thuyết trình trọn vẹn trong 5 phút

Nếu bạn muốn tự bấm thử một mạch hoặc giới thiệu phần mềm trước người khác, chỉ cần đi đúng **5 bước sau**:
1. **Phút 1 — Tổng quan (Dashboard):** Mở phần mềm, giới thiệu 4 thẻ KPI, 3 máy chủ và thử đổi `Dự án đang chọn` từ `PRJ-CLOUD` sang `PRJ-AIOPS` (rồi đổi lại `PRJ-CLOUD`) để thấy toàn hệ thống cập nhật tức thì.
2. **Phút 2 — Khởi tạo Dự án chuẩn DevOps (Tab 1 → Sub-tab 2):** Tạo nhanh 1 dự án mới `PRJ-DEMO` với dấu tích Bootstrap → mở sang Tab 3 sẽ thấy ngay 3 máy chủ `DEV/STAGING/PROD` và 2 việc mẫu đã tự động hiện ra sẵn! *(Sau đó chuyển lại `PRJ-CLOUD` cho 3 bước tiếp).*
3. **Phút 3 — Chốt chặn chống quá tải Capacity Guard (Tab 2):** Chọn chị *Trần Thị Lan Anh* (còn trống 20h) → tích 2 việc tổng 42h → dòng chữ báo đỏ `[VƯỢT TẢI]` → bấm phân bổ để xem phần mềm chặn & Rollback → bỏ bớt 1 việc còn 16h → bấm phân bổ thành công!
4. **Phút 4 — Chấm công trừ Ngân sách (Tab 3 → Sub-tab 2):** Ghi 4 giờ công cho `CLD-103` → chỉ vào con số tiền tự tính realtime → bấm lưu → nhìn thanh ngân sách trên cùng lập tức tăng thêm đúng số tiền vừa trừ!
5. **Phút 5 — Quality Gate & Emergency Rollback (Tab 3 → Sub-tab 1):** Đóng gói 2 việc `Done` thành bản `v1.1.0` → bấm thử `Deploy` thẳng lên `[PROD]` để chứng minh bị Trạm gác chặn → `Deploy` qua `[STAGING]` trước rồi lên `[PROD]` thành công → cuối cùng bấm nút đỏ **`Rollback khẩn cấp`** trên `[PROD]` để chứng minh hệ thống khôi phục bản `v1.0.0` chỉ trong 1 giây!

### 5.2. Hỏi – Đáp Nhanh (Gặp vấn đề gì tra ngay bảng này)

| Câu hỏi thường gặp | Giải đáp cực ngắn gọn |
| :--- | :--- |
| **1. Sao tôi bấm vào 1 công việc trên Backlog mà nút `Xóa (BR-04)` bị mờ không bấm được?** | Đây là **tính năng bảo vệ** chứ không phải lỗi! Chỉ các việc còn mới ở trạng thái `Backlog` mới được phép xóa. Việc đã đưa vào Sprint hoặc đã hoàn thành bị khóa nút Xóa để giữ nguyên lịch sử và số tiền đã chi. |
| **2. Sao nút `Rollback khẩn cấp` trên thẻ Server có màu xám, không bấm được?** | Vì máy chủ đó mới triển khai đúng 1 phiên bản đầu tiên (`v1.0.0`), chưa có *Bản trước* (`PreviousVersion = -`) để lùi về. Sau khi bạn Deploy thêm bản mới (ví dụ `v1.1.0`), nút đỏ sẽ tự động sáng lên! |
| **3. Sao tôi bấm `Deploy` lên thẻ `[PROD]` nó báo lỗi không cho lên?** | Vì bản phát hành đó chưa chạy thử qua máy chủ **`[STAGING]`** (`Qua STG? = False`). Hãy bấm Deploy lên thẻ màu vàng `[STAGING]` trước rồi mới Deploy lên thẻ màu đỏ `[PROD]`. |
| **4. Khi bật phần mềm hiện hộp thoại *"Chưa cấu hình mật khẩu MySQL"*?** | Bạn quên chưa làm **Bước 4**! Hãy mở `DevFlowALM.GUI/App.config` bằng Notepad và thay chữ `YOUR_MYSQL_PASSWORD` thành mật khẩu MySQL của máy bạn rồi lưu lại (`Ctrl + S`). |
| **5. Khi bật phần mềm báo *"Unable to connect to any of the specified MySQL hosts"*?** | Dịch vụ **MySQL** trên máy chưa được bật (hoặc chạy ở cổng khác `3306`). Xem lại **Bước 2** để bấm `Start` dịch vụ MySQL. |
| **6. Tôi muốn chạy bài kiểm tra tự động xem mọi chức năng có hoạt động đúng 100% không?** | Sửa mật khẩu MySQL trong `DevFlowALM.Verifier/App.config` giống Bước 4, sau đó mở PowerShell tại thư mục `DevFlowALM` và chạy lệnh:<br>`dotnet run --project DevFlowALM.Verifier/DevFlowALM.Verifier.csproj`<br>Nếu thấy dòng **`TỔNG KẾT: 9/9 TEST CASES ĐẠT 100% TRÊN MYSQL THẬT!`** nghĩa là mọi thứ đều hoàn hảo! |
| **7. Tôi bấm thử lung tung, giờ muốn khôi phục lại dữ liệu mẫu sạch sẽ ban đầu thì làm sao?** | Chỉ cần mở MySQL Workbench (hoặc phpMyAdmin) xóa database `DevFlowAlmDb` (`DROP DATABASE DevFlowAlmDb;`), rồi bật lại phần mềm DevFlow ALM — nó sẽ tự động tạo lại mới tinh 10 bảng và nạp lại bộ dữ liệu mẫu ban đầu chỉ trong 2 giây! |

---

> **Muốn đọc sâu hơn về mặt kỹ thuật?**
> Sau khi đã hiểu toàn bộ bức tranh ở tài liệu này, bạn có thể xem thêm bộ 6 tài liệu đặc tả chi tiết dành cho đội ngũ kỹ thuật trong cùng thư mục `docs/`:
> - [01 — Tài liệu Yêu cầu Nghiệp vụ (BRD)](01_BRD_Business_Requirements.md)
> - [02 — Đặc tả Use Case & Phân công 3 Thành viên (SRS)](02_SRS_UseCase_And_Team_Allocation.md)
> - [03 — Đặc tả Giao diện WinForms, Thuộc tính & Sự kiện](03_UI_UX_Controls_And_Events_Spec.md)
> - [04 — Kiến trúc 3 Tầng, DI, Async & 5 Giao dịch ACID](04_Technical_Architecture_DI_Async_Transaction.md)
> - [05 — Sơ đồ Cơ sở dữ liệu ERD & Từ điển Dữ liệu MySQL](05_Database_ERD_And_Data_Dictionary.md)
> - [06 — Kiểm thử & Cẩm nang Vấn đáp 1-1](06_Testing_And_Oral_Defense_Guide.md)
