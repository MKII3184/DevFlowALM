# 03 — Đặc tả Giao diện WinForms, Thuộc tính & Sự kiện (Lite v2)

## 1. Nguyên tắc Thiết kế UI
- **4 tab phẳng, không tab con, không `SplitContainer` lồng nhau** — mở `[Design]` trong Visual Studio thấy và chọn được từng control ngay lập tức.
- **Tất cả sự kiện gắn tên tường minh trong `*.Designer.cs`** (nháy đúp nút trong Designer nhảy thẳng vào hàm xử lý thật).
- **Đồng bộ DPI (`AutoScaleDimensions = 96F, 96F`, `AutoScaleMode = AutoScaleMode.Dpi`)** trên cả `MainForm` và 4 `UserControl`.
- **Cuộn an toàn ở mọi kích thước & mọi mức DPI:** 4 `UserControl` bật `AutoScroll = true`, `AutoScrollMargin = (12, 12)`, **không** dùng `AutoScrollMinSize` hay `AnchorStyles.Bottom` cứng; các khung cấp 1 neo `Top | Left` để `AutoScroll` luôn tự tính đúng vùng cuộn từ kích thước thực đã nhân DPI (chừa lề phải & dưới `12px`).

---

## 2. Cửa sổ chính (`MainForm`)
- **Kích thước:** `ClientSize = (1160, 640)`, `MinimumSize = (760, 460)`.
- **Header (`pnlHeader`, `Dock = Top`, cao `58px`):**
  - `cboProject` (`DropDownList`, `DisplayMember = "DisplayLabel"`, `ValueMember = "ProjectId"`) → `CboProject_SelectedIndexChanged`.
  - `lblBudget` (`AutoEllipsis = true`, neo `Top | Left | Right` tránh đè nút khi thu nhỏ) + `prgBudget` (neo `Top | Left | Right`).
  - `btnRefresh` (neo `Top | Right`) → `BtnRefresh_Click`.
- **TabControl (`tabMain`, `Dock = Fill`)** → `TabMain_SelectedIndexChanged`: 4 `TabPage` (`tabTv1..tabTv4`) chứa đúng 4 `UserControl` (`Dock = Fill`).

---

## 3. Chi tiết Control & Sự kiện của 4 Tab

### Tab 1 — `UcProjectBacklog` (TV1) — **7 nút**
| Khu vực | Control chính | Sự kiện (`*.Designer.cs`) |
| :--- | :--- | :--- |
| **A. Dự án** | `dgvProjects`, `txtPrjCode`, `txtPrjClient`, `txtPrjName`, `numPrjBudget`, `chkSampleTask` | `DgvProjects_SelectionChanged` |
| | `btnPrjNew` (`Mới`), `btnPrjSave` (`Lưu` — thêm/sửa), `btnPrjDelete` (`Xóa`) | `BtnPrjNew_Click`, `BtnPrjSave_Click`, `BtnPrjDelete_Click` |
| **B. Công việc (Backlog)** | `cboFilterStatus`, `txtSearch`, `btnSearch` (`Tìm`), `dgvBacklog` | `CboFilterStatus_SelectedIndexChanged`, `BtnSearch_Click`, `DgvBacklog_SelectionChanged` |
| | `txtTaskKey`, `txtTaskTitle`, `cboTaskType`, `cboTaskPriority`, `numTaskHours` | — |
| | `btnTaskNew` (`Mới`), `btnTaskSave` (`Lưu` — thêm/sửa), `btnTaskDelete` (`Xóa`) | `BtnTaskNew_Click`, `BtnTaskSave_Click`, `BtnTaskDelete_Click` |

### Tab 2 — `UcSprintTeam` (TV2) — **6 nút**
| Khu vực | Control chính | Sự kiện (`*.Designer.cs`) |
| :--- | :--- | :--- |
| **A. Nhân sự Developer** | `dgvDevs`, `txtEmpCode`, `txtDevName`, `cboDevRole`, `numRate`, `numCap` | `DgvDevs_SelectionChanged` |
| | `btnDevNew` (`Mới`), `btnDevSave` (`Lưu` — thêm/sửa), `btnDevToggle` (`Bật/Tắt`) | `BtnDevNew_Click`, `BtnDevSave_Click`, `BtnDevToggle_Click` |
| **B. Chu kỳ Sprint** | `dgvSprints`, `txtSprintCode`, `txtSprintName`, `dtpStart`, `dtpEnd` | `DgvSprints_SelectionChanged` |
| | `btnSprintAdd` (`Tạo`), `btnSprintActivate` (`Kích hoạt`), `btnSprintClose` (`Đóng`) | `BtnSprintAdd_Click`, `BtnSprintActivate_Click`, `BtnSprintClose_Click` |

### Tab 3 — `UcTaskBoard` (TV3) — **3 nút**
| Khu vực | Control chính | Sự kiện (`*.Designer.cs`) |
| :--- | :--- | :--- |
| **A. Giao việc từ Backlog** | `cboSprint`, `cboDev`, `clbBacklog` (`CheckOnClick = true`), `btnAssign` (`Giao việc`) | `CboSprint_SelectedIndexChanged`, `CboDev_SelectedIndexChanged`, `BtnAssign_Click` |
| **B. Công việc trong Sprint** | `cboStatus`, `btnChangeStatus` (`Cập nhật`), `dgvTasks` | `BtnChangeStatus_Click` |
| **C. Chấm công (Worklog)** | `dtpWorkDate`, `numHours`, `txtNote`, `lblCostPreview`, `btnLogWork` (`Lưu Worklog`), `dgvLogs` | `NumHours_ValueChanged`, `BtnLogWork_Click` |

### Tab 4 — `UcReleaseReport` (TV4) — **4 nút**
| Khu vực | Control chính | Sự kiện (`*.Designer.cs`) |
| :--- | :--- | :--- |
| **3 thẻ KPI** (`tlpKpi`) | `pnlKpiBudget`, `pnlKpiTask`, `pnlKpiProd` (chia đều 33,3% trong `TableLayoutPanel`) | Tự cập nhật qua `LoadDataAsync` |
| **A. Đóng gói Release** | `clbDone` (`CheckOnClick = true`), `txtVersion`, `txtTitle`, `btnPack` (`Đóng gói`) | `BtnPack_Click` |
| **B. Danh sách Phát hành** | `btnStaging` (`Lên Staging`), `btnProd` (`Lên Production`), `btnRollback` (`Rollback`), `dgvReleases` | `BtnStaging_Click`, `BtnProd_Click`, `BtnRollback_Click` |

---

## 4. Ảnh chụp Giao diện Thực tế
| TV1: Dự án & Backlog | TV2: Nhân sự & Sprint |
| :---: | :---: |
| ![TV1](screenshots/01_tv1_project_backlog.png) | ![TV2](screenshots/02_tv2_team_sprint.png) |
| **TV3: Giao việc & Worklog** | **TV4: Phát hành & KPI** |
| ![TV3](screenshots/03_tv3_task_worklog.png) | ![TV4](screenshots/04_tv4_release_kpi.png) |
