using System.ComponentModel;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI.Controls;

/// <summary>
/// ============================================================================
/// PHÂN HỆ THÀNH VIÊN 3 &amp; 4:
///   - TV3 (Sub-tab 2): Worklog Timesheet &amp; Khấu trừ Ngân sách (Transaction #4 — 5 bảng)
///   - TV4 (Sub-tab 1): Đóng gói Release Package (Transaction #5a), Triển khai Server Quality Gate
///     &amp; Rollback Khẩn cấp (Transactions #5b/5c)
/// ============================================================================
/// Kiến trúc 3 tầng (Three-Layer) + Dependency Injection:
///   - Tiêm 2 Service tầng BUS qua Constructor Injection: IReleaseCostingService &amp; IProjectBacklogService.
///   - Gồm 2 Sub-tab nghiệp vụ lớn:
///       1) Đóng gói Release (Transaction #5a — BR-10), Triển khai Server với chốt chặn Quality Gate
///          Staging-trước-Production (Transaction #5b — BR-11) &amp; Rollback Khẩn cấp 5 bảng (Transaction #5c — BR-12).
///       2) Ghi nhận Giờ công Worklog Timesheet &amp; Khấu trừ Ngân sách 5 bảng (Transaction #4 — BR-08 &amp; BR-09).
/// </summary>
public partial class UcReleaseAndCosting : UserControl
{
    private readonly IReleaseCostingService? _releaseService;
    private readonly IProjectBacklogService? _projectService;

    private int _projectId;
    private string _operatorName = "DevOps Engineer";
    private bool _isBinding;

    // Callback báo MainForm cập nhật lại Dashboard KPI & các phân hệ khác sau khi ghi Worklog / Deploy / Rollback
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<Task>? OnDataChangedAsync { get; set; }

    private TabControl _subTabs = null!;

    // ---------------- Sub-tab 2: Worklog Timesheet & Khấu trừ Ngân sách ----------------
    private ComboBox _cboWorklogTask = null!;
    private ComboBox _cboWorklogDev = null!;
    private DateTimePicker _dtpWorkDate = null!;
    private NumericUpDown _numWorkHours = null!;
    private TextBox _txtWorkNote = null!;
    private Label _lblCostPreview = null!;
    private DataGridView _dgvWorkLogs = null!;

    // ---------------- Sub-tab 1: Release Packaging & Server Deployment ----------------
    private CheckedListBox _clbDoneItems = null!;
    private TextBox _txtVersionTag = null!;
    private TextBox _txtReleaseTitle = null!;
    private TextBox _txtBuildNumber = null!;
    private DataGridView _dgvReleases = null!;
    private TextBox _txtReleaseNotes = null!;
    private CheckBox _chkHotfixBypass = null!;
    private FlowLayoutPanel _flpServerCards = null!;
    private DataGridView _dgvDeployHistory = null!;

    /// <summary>Constructor không tham số dành cho WinForms Designer</summary>
    public UcReleaseAndCosting()
    {
        InitializeComponent();
        BuildLayout();
    }

    /// <summary>Constructor chính dùng tại Runtime nhận DI Container tiêm IReleaseCostingService &amp; IProjectBacklogService</summary>
    [ActivatorUtilitiesConstructor]
    public UcReleaseAndCosting(
        IReleaseCostingService releaseService,
        IProjectBacklogService projectService)
    {
        InitializeComponent();
        _releaseService = releaseService;
        _projectService = projectService;
        BuildLayout();
    }

    /// <summary>Chuyển nhanh Sub-tab (0 = Release &amp; Deploy, 1 = Worklog &amp; Ngân sách)</summary>
    public void SelectSubTab(int index)
    {
        if (index >= 0 && index < _subTabs.TabPages.Count)
            _subTabs.SelectedIndex = index;
    }

    /// <summary>Khởi tạo TabControl gồm 2 Sub-tab độc lập: Release &amp; Deploy (TV4) và Worklog &amp; Ngân sách (TV3)</summary>
    private void BuildLayout()
    {
        SuspendLayout();
        Padding = new Padding(8);

        _subTabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        var tabRelease = new TabPage("1. Đóng gói Release, Triển khai Server (Quality Gate) & Rollback");
        var tabWorklog = new TabPage("2. Ghi nhận Giờ công Worklog & Khấu trừ Ngân sách Dự án");

        BuildReleaseTab(tabRelease);
        BuildWorklogTab(tabWorklog);

        _subTabs.TabPages.Add(tabRelease);
        _subTabs.TabPages.Add(tabWorklog);
        Controls.Add(_subTabs);
        ResumeLayout(true);
    }

    /// <summary>
    /// Xây dựng Sub-tab 2 (Worklog &amp; Costing):
    ///   - Trái (36%): Form ghi giờ công + nhãn tính nhẩm chi phí tức thời (Hours x HourlyRate)
    ///   - Phải (64%): Lưới Nhật ký WorkLogs lịch sử kèm cột Đơn giá Snapshot &amp; Thành tiền VNĐ
    /// </summary>
    private void BuildWorklogTab(TabPage tab)
    {
        tab.BackColor = UiTheme.SlateSurface;
        tab.Padding = new Padding(8);

        var split = UiTheme.CreateSafeSplit(Orientation.Vertical, 0.36, 380, 460);

        // ---------------- NỬA TRÁI: FORM GHI NHẬN GIỜ CÔNG ----------------
        var grpLog = new GroupBox
        {
            Text = "Ghi nhận Giờ công && Khấu trừ Ngân sách (Transaction #4 — 5 bảng)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(12)
        };

        var form = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 7 };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int r = 0; r < 4; r++) form.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Ô Nội dung công việc tự giãn ở giữa
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));  // Dòng hiển thị chi phí dự kiến realtime
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));  // Nút Lưu Transaction

        _cboWorklogTask = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "DisplayPickLabel", ValueMember = "WorkItemId", Font = new Font("Segoe UI", 9f), Margin = new Padding(3, 4, 3, 4) };
        _cboWorklogDev = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "DisplayLabel", ValueMember = "DeveloperId", Font = new Font("Segoe UI", 9f), Margin = new Padding(3, 4, 3, 4) };
        // Đổi Developer -> tính lại ngay chi phí dự kiến theo đơn giá HourlyRate mới
        _cboWorklogDev.SelectedIndexChanged += (_, _) => UpdateCostPreview();

        _dtpWorkDate = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today, Font = new Font("Segoe UI", 9.2f), Margin = new Padding(3, 4, 3, 4) };
        // NumericUpDown ép nhập từ 0.5h đến 16h/ngày (bước nhảy 0.5h); sự kiện ValueChanged tính nhẩm VNĐ tức thời
        _numWorkHours = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0.5m, Maximum = 16m, DecimalPlaces = 1, Increment = 0.5m, Value = 4m, Font = new Font("Segoe UI", 9.5f), Margin = new Padding(3, 4, 3, 4) };
        _numWorkHours.ValueChanged += (_, _) => UpdateCostPreview();

        _txtWorkNote = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Segoe UI", 9.2f), PlaceholderText = "Mô tả công việc thực hiện...", Margin = new Padding(3, 4, 3, 6) };

        _lblCostPreview = new Label
        {
            Text = "Chi phí dự kiến: 0 VNĐ",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = UiTheme.SuccessGreen,
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false
        };

        var btnLogWork = UiTheme.CreateStyledButton("Lưu Worklog && Trừ Ngân sách (Transaction)", UiTheme.SuccessGreen);
        btnLogWork.Dock = DockStyle.Fill;
        btnLogWork.Margin = new Padding(0, 4, 0, 2);
        btnLogWork.Click += BtnLogWork_Click;

        AddFormRow(form, 0, "Hạng mục Task:", _cboWorklogTask);
        AddFormRow(form, 1, "Developer:", _cboWorklogDev);
        AddFormRow(form, 2, "Ngày làm việc:", _dtpWorkDate);
        AddFormRow(form, 3, "Số giờ (h):", _numWorkHours);
        AddFormRow(form, 4, "Nội dung:", _txtWorkNote);
        AddFormRow(form, 5, "Chi phí phát sinh:", _lblCostPreview);
        form.Controls.Add(btnLogWork, 0, 6);
        form.SetColumnSpan(btnLogWork, 2);

        grpLog.Controls.Add(form);

        // ---------------- NỬA PHẢI: NHẬT KÝ WORKLOGS ----------------
        var grpGrid = new GroupBox
        {
            Text = "Nhật ký Giờ công && Chi phí Nhân sự của Dự án",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(8)
        };

        _dgvWorkLogs = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleGrid(_dgvWorkLogs);
        _dgvWorkLogs.Columns.AddRange(
            UiTheme.CreateColumn("colDate", "Ngày", "WorkDate", 92, DataGridViewAutoSizeColumnMode.AllCells, format: "dd/MM/yyyy"),
            UiTheme.CreateColumn("colKey", "Mã Task", "ItemKey", 80, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colDev", "Developer", "DeveloperName", 132, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colHrs", "Số giờ", "HoursSpent", 64, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.#"),
            UiTheme.CreateColumn("colRate", "Đơn giá/h", "HourlyRateSnapshot", 88, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "N0"),
            UiTheme.CreateColumn("colCost", "Thành tiền (đ)", "CostAmount", 110, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "N0"),
            UiTheme.CreateColumn("colNote", "Ghi chú công việc", "WorkNote", 180, DataGridViewAutoSizeColumnMode.Fill, minWidth: 160)
        );
        grpGrid.Controls.Add(_dgvWorkLogs);

        split.Panel1.Controls.Add(grpLog);
        split.Panel2.Controls.Add(grpGrid);
        tab.Controls.Add(split);
    }

    /// <summary>
    /// Xây dựng Sub-tab 1 (Release &amp; Server Deployment):
    ///   - Nửa trên (45%): Trái = Đóng gói Release từ các Task Done (Tx #5a) | Phải = Danh sách Release + Release Notes
    ///   - Nửa dưới (55%): Trái = Thẻ động 3 Server (DEV / STAGING / PROD) + Nút Deploy/Rollback | Phải = Nhật ký Triển khai
    /// </summary>
    private void BuildReleaseTab(TabPage tab)
    {
        tab.BackColor = UiTheme.SlateSurface;
        tab.Padding = new Padding(8);

        var mainSplit = UiTheme.CreateSafeSplit(Orientation.Horizontal, 0.45, 220, 260);

        // ---------------- NỬA TRÊN: ĐÓNG GÓI RELEASE & DANH SÁCH RELEASE ----------------
        var topSplit = UiTheme.CreateSafeSplit(Orientation.Vertical, 0.42, 380, 450);

        var grpPack = new GroupBox
        {
            Text = "Đóng gói Bản phát hành từ các Task đạt Done (Transaction #5a)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(8)
        };

        _clbDoneItems = new CheckedListBox
        {
            Dock = DockStyle.Fill,
            CheckOnClick = true,
            Font = new Font("Segoe UI", 9f),
            BorderStyle = BorderStyle.FixedSingle
        };

        var pnlPackBottom = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 114,
            ColumnCount = 4,
            RowCount = 3,
            Padding = new Padding(0, 6, 0, 0)
        };
        pnlPackBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
        pnlPackBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
        pnlPackBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 55F));
        pnlPackBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
        pnlPackBottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        pnlPackBottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        pnlPackBottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));

        _txtVersionTag = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "v1.1.0", Margin = new Padding(2, 4, 6, 4) };
        _txtBuildNumber = new TextBox { Dock = DockStyle.Fill, PlaceholderText = $"build-{DateTime.Now:yyyyMMdd}.1", Margin = new Padding(2, 4, 2, 4) };
        _txtReleaseTitle = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Tiêu đề gói phát hành...", Margin = new Padding(2, 4, 2, 4) };

        pnlPackBottom.Controls.Add(new Label { Text = "Version:", AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 8.8f) }, 0, 0);
        pnlPackBottom.Controls.Add(_txtVersionTag, 1, 0);
        pnlPackBottom.Controls.Add(new Label { Text = "Build:", AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 8.8f) }, 2, 0);
        pnlPackBottom.Controls.Add(_txtBuildNumber, 3, 0);

        pnlPackBottom.Controls.Add(new Label { Text = "Tiêu đề:", AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 8.8f) }, 0, 1);
        pnlPackBottom.Controls.Add(_txtReleaseTitle, 1, 1);
        pnlPackBottom.SetColumnSpan(_txtReleaseTitle, 3);

        var btnCreateRelease = UiTheme.CreateStyledButton("Đóng gói Release Package && Tự sinh Release Notes", UiTheme.IndigoAccent);
        btnCreateRelease.Dock = DockStyle.Fill;
        btnCreateRelease.Margin = new Padding(0, 3, 0, 1);
        btnCreateRelease.Click += BtnCreateRelease_Click;
        pnlPackBottom.Controls.Add(btnCreateRelease, 0, 2);
        pnlPackBottom.SetColumnSpan(btnCreateRelease, 4);

        grpPack.Controls.Add(_clbDoneItems);
        grpPack.Controls.Add(pnlPackBottom);

        var grpReleases = new GroupBox
        {
            Text = "Danh sách Bản phát hành (Chọn 1 bản để Deploy xuống thẻ Server bên dưới)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(8)
        };

        _dgvReleases = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleGrid(_dgvReleases);
        _dgvReleases.Columns.AddRange(
            UiTheme.CreateColumn("colVer", "Version", "VersionTag", 78, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colTitle", "Tiêu đề phát hành", "ReleaseTitle", 160, DataGridViewAutoSizeColumnMode.Fill, minWidth: 150),
            UiTheme.CreateColumn("colBuild", "Build #", "BuildNumber", 118, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colCnt", "Items", "IncludedItemsCount", 56, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colStg", "Qua STG?", "PassedStaging", 78, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colSt", "Trạng thái", "StatusText", 112, DataGridViewAutoSizeColumnMode.AllCells)
        );
        // Chọn 1 dòng Release -> hiển thị ngay Release Notes tự sinh ở khung TextBox Consolas phía dưới
        _dgvReleases.SelectionChanged += DgvReleases_SelectionChanged;

        _txtReleaseNotes = new TextBox
        {
            Dock = DockStyle.Bottom,
            Height = 74,
            Multiline = true,
            ReadOnly = true,
            BackColor = UiTheme.SlateSurface,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Consolas", 8.8f)
        };

        grpReleases.Controls.Add(_dgvReleases);
        grpReleases.Controls.Add(_txtReleaseNotes);

        topSplit.Panel1.Controls.Add(grpPack);
        topSplit.Panel2.Controls.Add(grpReleases);

        // ---------------- NỬA DƯỚI: THẺ SERVER ĐỘNG (55%) & NHẬT KÝ TRIỂN KHAI (45%) ----------------
        var bottomSplit = UiTheme.CreateSafeSplit(Orientation.Vertical, 0.55, 450, 360);

        var grpServers = new GroupBox
        {
            Text = "Triển khai Server Environments (Quality Gate BR-11 && Emergency Rollback BR-12)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(8)
        };

        // CheckBox bật cờ cho phép Emergency Hotfix vượt chốt Staging (tầng BUS vẫn kiểm tra có Task Hotfix thật hay không)
        _chkHotfixBypass = new CheckBox
        {
            Text = "Cho phép Emergency Hotfix Bypass (chỉ bỏ qua Staging Gate khi gói có chứa hạng mục Hotfix)",
            Dock = DockStyle.Top,
            Height = 26,
            Font = new Font("Segoe UI", 8.6f, FontStyle.Bold),
            ForeColor = UiTheme.DangerRed
        };

        // FlowLayoutPanel chứa các thẻ Server sinh động từ CSDL (WrapContents = true + AutoScroll = true)
        _flpServerCards = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            BackColor = UiTheme.SlateSurface,
            Padding = new Padding(4)
        };

        grpServers.Controls.Add(_flpServerCards);
        grpServers.Controls.Add(_chkHotfixBypass);

        var grpHistory = new GroupBox
        {
            Text = "Nhật ký Triển khai && Rollback (DeploymentRecords)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(8)
        };

        _dgvDeployHistory = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleGrid(_dgvDeployHistory);
        _dgvDeployHistory.Columns.AddRange(
            UiTheme.CreateColumn("colTime", "Thời gian", "DeployedAt", 104, DataGridViewAutoSizeColumnMode.AllCells, format: "dd/MM HH:mm"),
            UiTheme.CreateColumn("colEnv", "Server", "EnvironmentName", 120, DataGridViewAutoSizeColumnMode.None),
            UiTheme.CreateColumn("colAct", "Loại", "ActionTypeText", 68, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colVer", "Bản mới", "VersionTag", 72, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colPrev", "Bản cũ", "PreviousVersionTag", 68, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colLog", "Chi tiết Log", "DeploymentLog", 160, DataGridViewAutoSizeColumnMode.Fill, minWidth: 150)
        );
        grpHistory.Controls.Add(_dgvDeployHistory);

        bottomSplit.Panel1.Controls.Add(grpServers);
        bottomSplit.Panel2.Controls.Add(grpHistory);

        mainSplit.Panel1.Controls.Add(topSplit);
        mainSplit.Panel2.Controls.Add(bottomSplit);
        tab.Controls.Add(mainSplit);
    }

    private static void AddFormRow(TableLayoutPanel panel, int row, string label, Control ctrl)
    {
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 9f) }, 0, row);
        panel.Controls.Add(ctrl, 1, row);
    }

    /// <summary>Tải đồng bộ dữ liệu cho cả 2 Sub-tab (Worklog + Release + Server Cards + Deployment History)</summary>
    public async Task LoadProjectContextAsync(int projectId, string operatorName)
    {
        _projectId = projectId;
        _operatorName = operatorName;
        if (_projectId <= 0 || _projectService == null || _releaseService == null) return;

        _isBinding = true;
        try
        {
            // Lọc bằng LINQ các Task đủ điều kiện ghi giờ công (không nằm ở Backlog và chưa Released)
            var allItems = await _projectService.GetWorkItemsAsync(_projectId);
            var loggableItems = allItems
                .Where(w => w.Status != WorkItemStatus.Backlog && w.Status != WorkItemStatus.Released)
                .ToList();
            _cboWorklogTask.DataSource = loggableItems;

            // Chỉ hiển thị các Developer đang hoạt động (activeOnly: true) trong ComboBox ghi Worklog
            var activeDevs = await _projectService.GetDevelopersAsync(activeOnly: true);
            _cboWorklogDev.DataSource = activeDevs;

            _dgvWorkLogs.DataSource = await _releaseService.GetWorkLogsByProjectAsync(_projectId);

            // Tải các hạng mục đã Done và chưa đóng gói (ReleaseId == null) vào CheckedListBox đóng gói Release
            var doneItems = await _releaseService.GetDoneUnpackagedItemsAsync(_projectId);
            _clbDoneItems.Items.Clear();
            foreach (var item in doneItems)
            {
                _clbDoneItems.Items.Add(item, false);
            }
            _clbDoneItems.DisplayMember = "DisplayPickLabel";

            var releases = await _releaseService.GetReleasesByProjectAsync(_projectId);
            _dgvReleases.DataSource = releases;
            _dgvDeployHistory.DataSource = await _releaseService.GetDeploymentHistoryAsync(_projectId);

            var envs = await _releaseService.GetEnvironmentsByProjectAsync(_projectId);
            RenderServerCards(envs);
        }
        finally
        {
            _isBinding = false;
        }

        UpdateCostPreview();
        DgvReleases_SelectionChanged(null, EventArgs.Empty);
    }

    /// <summary>
    /// Sinh động (Dynamic Control Generation) các thẻ Server (DEV / STAGING / PROD) trong FlowLayoutPanel:
    ///   - Giải phóng (Dispose) các control thẻ cũ trước khi tạo thẻ mới để tránh rò rỉ GDI Handle.
    ///   - Gắn đối tượng EnvironmentStatusDto vào thuộc tính Button.Tag = env để 1 hàm sự kiện duy nhất
    ///     (BtnCardDeploy_Click / BtnCardRollback_Click) nhận biết chính xác người dùng bấm vào Server nào.
    /// </summary>
    private void RenderServerCards(List<EnvironmentStatusDto> envs)
    {
        _flpServerCards.SuspendLayout();
        var oldControls = _flpServerCards.Controls.Cast<Control>().ToArray();
        _flpServerCards.Controls.Clear();
        foreach (var old in oldControls) old.Dispose();

        foreach (var env in envs)
        {
            // Quy ước màu dải nhấn trên cùng theo cấp độ môi trường (Production = Đỏ, Staging = Vàng, Dev = Xanh dương)
            Color tierColor = env.Tier switch
            {
                EnvironmentTier.Production => UiTheme.DangerRed,
                EnvironmentTier.Staging => UiTheme.WarningAmber,
                _ => UiTheme.PrimaryBlue
            };

            Color healthColor = env.HealthStatus == ServerHealthStatus.Healthy
                ? UiTheme.SuccessGreen
                : UiTheme.WarningAmber;

            var card = new Panel
            {
                Width = 212,
                Height = 218,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(6)
            };

            var inner = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                Padding = new Padding(8, 6, 8, 8)
            };
            inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 6F));   // Dải màu nhận diện Tier
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));  // Mã môi trường [DEV/STAGING/PROD]
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));  // Phiên bản đang chạy Live
            inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  // Health, Bản trước, URL
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));  // Nút Deploy
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));  // Nút Rollback

            inner.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = tierColor, Margin = new Padding(0) }, 0, 0);

            string shortTier = env.Tier switch
            {
                EnvironmentTier.Development => "DEV",
                EnvironmentTier.Staging => "STAGING",
                EnvironmentTier.Production => "PROD",
                _ => env.TierText.ToUpperInvariant()
            };

            inner.Controls.Add(new Label
            {
                Text = $"[{shortTier}] {env.EnvCode}",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = tierColor,
                TextAlign = ContentAlignment.BottomLeft,
                UseMnemonic = false
            }, 0, 1);

            inner.Controls.Add(new Label
            {
                Text = $"Live: {env.CurrentVersionTag}",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = UiTheme.NavyHeader,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            }, 0, 2);

            inner.Controls.Add(new Label
            {
                Text = $"Health: {env.HealthText}\nBản trước: {env.PreviousVersionTag}\n{env.ServerUrl}",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.2f),
                ForeColor = healthColor,
                UseMnemonic = false
            }, 0, 3);

            var btnDeploy = UiTheme.CreateStyledButton("Deploy bản đang chọn", UiTheme.PrimaryBlue);
            btnDeploy.Dock = DockStyle.Fill;
            btnDeploy.Margin = new Padding(0, 2, 0, 3);
            btnDeploy.Tag = env; // Gắn ngữ cảnh Server vào thuộc tính Tag để tái sử dụng 1 Event Handler chung
            btnDeploy.Click += BtnCardDeploy_Click;

            // Chỉ bật nút Rollback khi Server đang có PreviousReleaseId hợp lệ (CanRollback == true)
            var btnRollback = UiTheme.CreateStyledButton("Rollback khẩn cấp", env.CanRollback ? UiTheme.DangerRed : Color.LightGray);
            btnRollback.Dock = DockStyle.Fill;
            btnRollback.Margin = new Padding(0, 2, 0, 0);
            btnRollback.Enabled = env.CanRollback;
            btnRollback.Tag = env;
            btnRollback.Click += BtnCardRollback_Click;

            inner.Controls.Add(btnDeploy, 0, 4);
            inner.Controls.Add(btnRollback, 0, 5);

            card.Controls.Add(inner);
            _flpServerCards.Controls.Add(card);
        }
        _flpServerCards.ResumeLayout(true);
    }

    /// <summary>Tính nhẩm chi phí giờ công tức thời (Số giờ × Đơn giá giờ công Developer đang chọn)</summary>
    private void UpdateCostPreview()
    {
        if (_cboWorklogDev.SelectedItem is DeveloperDto dev)
        {
            decimal cost = _numWorkHours.Value * dev.HourlyRate;
            _lblCostPreview.Text = $"{cost:N0} VNĐ ({_numWorkHours.Value:0.#}h × {dev.HourlyRate:N0}đ/h)";
        }
        else
        {
            _lblCostPreview.Text = "0 VNĐ";
        }
    }

    /// <summary>Sự kiện SelectionChanged của lưới Release: hiển thị Release Notes Markdown của phiên bản đang chọn</summary>
    private void DgvReleases_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding) return;
        if (_dgvReleases.CurrentRow?.DataBoundItem is ReleasePackageDto rel)
        {
            _txtReleaseNotes.Text = $"=== RELEASE NOTES {rel.VersionTag} ({rel.BuildNumber}) ===\r\n{rel.ReleaseNotes}";
        }
        else
        {
            _txtReleaseNotes.Clear();
        }
    }

    /// <summary>
    /// Xử lý nút "Lưu Worklog &amp; Trừ Ngân sách" (Transaction #4 — 5 bảng: WorkLogs, WorkItems, Projects, WorkItemHistories, Developers):
    ///   - BR-08: Nếu tổng chi sau khi trừ vượt TotalBudget -> Rollback toàn bộ Transaction.
    ///   - BR-09: Nếu Task đang ở trạng thái Todo -> tự động chuyển sang InProgress và ghi Audit Trail.
    /// </summary>
    private async void BtnLogWork_Click(object? sender, EventArgs e)
    {
        if (_releaseService == null) return;
        if (_cboWorklogTask.SelectedItem is not WorkItemDto task)
        {
            MessageBox.Show("Không có hạng mục nào đang chạy trong Sprint để ghi nhận Worklog!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_cboWorklogDev.SelectedItem is not DeveloperDto dev) return;

        await RunGuardedAsync(sender as Button, async () =>
        {
            var created = await _releaseService.LogWorkAndBurnBudgetAsync(
                task.WorkItemId,
                dev.DeveloperId,
                _dtpWorkDate.Value.Date,
                _numWorkHours.Value,
                _txtWorkNote.Text,
                _operatorName);

            MessageBox.Show(
                $"Ghi nhận {created.HoursSpent:0.#}h cho [{created.ItemKey}] thành công!\n" +
                $"Đã khấu trừ {created.CostAmount:N0} VNĐ vào ngân sách dự án qua Transaction 5 bảng.",
                "Commit Transaction thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _txtWorkNote.Clear();
            await LoadProjectContextAsync(_projectId, _operatorName);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    /// <summary>
    /// Xử lý nút "Đóng gói Release Package" (Transaction #5a — BR-10):
    /// Đóng gói các Task đã Done vào 1 phiên bản Semantic Version mới, gán khóa ngoại ReleaseId và tự sinh Release Notes.
    /// </summary>
    private async void BtnCreateRelease_Click(object? sender, EventArgs e)
    {
        if (_releaseService == null) return;
        var selectedIds = _clbDoneItems.CheckedItems.OfType<WorkItemDto>().Select(w => w.WorkItemId).ToList();
        if (selectedIds.Count == 0)
        {
            MessageBox.Show("Hãy tick chọn ít nhất 1 hạng mục đã Done để đóng gói!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await RunGuardedAsync(sender as Button, async () =>
        {
            var rel = await _releaseService.CreateReleasePackageAsync(
                _projectId,
                _txtVersionTag.Text,
                _txtReleaseTitle.Text,
                _txtBuildNumber.Text,
                selectedIds,
                _operatorName);

            MessageBox.Show(
                $"Đã đóng gói thành công phiên bản '{rel.VersionTag}' gồm {rel.IncludedItemsCount} hạng mục ({rel.TotalStoryPoints} SP)!",
                "Đóng gói Release thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _txtVersionTag.Clear();
            _txtReleaseTitle.Clear();
            _txtBuildNumber.Clear();
            await LoadProjectContextAsync(_projectId, _operatorName);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    /// <summary>
    /// Xử lý nút "Deploy bản đang chọn" trên từng thẻ Server (Transaction #5b — Quality Gate BR-11):
    /// Lấy thông tin Server đích từ sender.Tag và gọi BUS kiểm tra chốt chặn Staging-trước-Production.
    /// </summary>
    private async void BtnCardDeploy_Click(object? sender, EventArgs e)
    {
        if (_releaseService == null) return;
        if (sender is not Button btn || btn.Tag is not EnvironmentStatusDto env) return;
        if (_dgvReleases.CurrentRow?.DataBoundItem is not ReleasePackageDto rel)
        {
            MessageBox.Show("Vui lòng chọn 1 gói Release trong bảng phía trên trước khi bấm Deploy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await RunGuardedAsync(btn, async () =>
        {
            await _releaseService.DeployReleaseAsync(rel.ReleaseId, env.EnvironmentId, _operatorName, _chkHotfixBypass.Checked);
            MessageBox.Show(
                $"Triển khai thành công phiên bản '{rel.VersionTag}' lên môi trường [{env.TierText}] {env.EnvName}!",
                "Deploy thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            await LoadProjectContextAsync(_projectId, _operatorName);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        }, restoreButtonOnSuccess: false);
    }

    /// <summary>
    /// Xử lý nút "Rollback khẩn cấp" trên thẻ Server (Transaction #5c — BR-12 tác động 5 bảng):
    /// Đảo ngược phiên bản Server về PreviousRelease, đánh dấu Release lỗi = RolledBack,
    /// mở lại toàn bộ WorkItems thuộc bản lỗi từ Released về QAVerify kèm Audit Trail và ghi nhật ký Rollback.
    /// </summary>
    private async void BtnCardRollback_Click(object? sender, EventArgs e)
    {
        if (_releaseService == null) return;
        if (sender is not Button btn || btn.Tag is not EnvironmentStatusDto env) return;

        if (MessageBox.Show(
            $"XÁC NHẬN ROLLBACK KHẨN CẤP MÔI TRƯỜNG [{env.EnvCode}]?\n" +
            $"Phiên bản lỗi hiện tại ({env.CurrentVersionTag}) sẽ bị hoàn tác về ({env.PreviousVersionTag})\n" +
            $"và toàn bộ các WorkItem thuộc {env.CurrentVersionTag} sẽ được mở lại về QAVerify!",
            "Emergency Rollback Transaction (BR-12)", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        await RunGuardedAsync(btn, async () =>
        {
            await _releaseService.RollbackEnvironmentAsync(
                env.EnvironmentId,
                _operatorName,
                $"Khôi phục khẩn cấp từ {env.CurrentVersionTag} về {env.PreviousVersionTag} theo yêu cầu vận hành");

            MessageBox.Show(
                $"ROLLBACK THÀNH CÔNG!\nMôi trường {env.EnvCode} đã quay về phiên bản ổn định {env.PreviousVersionTag}.",
                "Rollback hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);

            await LoadProjectContextAsync(_projectId, _operatorName);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        }, restoreButtonOnSuccess: false);
    }

    /// <summary>
    /// Hàm bọc bảo vệ chuẩn cho mọi tác vụ async/await trên nút bấm:
    /// Chống bấm đúp, bắt lỗi nghiệp vụ từ BUS hiển thị thông báo dễ hiểu, và kiểm tra !button.IsDisposed
    /// (đặc biệt quan trọng khi RenderServerCards giải phóng các thẻ Server cũ sau Deploy/Rollback).
    /// </summary>
    private async Task RunGuardedAsync(Button? button, Func<Task> action, bool restoreButtonOnSuccess = true)
    {
        if (button != null) button.Enabled = false;
        Cursor = Cursors.WaitCursor;
        bool succeeded = false;
        try
        {
            await action();
            succeeded = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Cảnh báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            Cursor = Cursors.Default;
            if (button != null && !button.IsDisposed && (!succeeded || restoreButtonOnSuccess))
            {
                button.Enabled = true;
            }
        }
    }
}
