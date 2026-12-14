using System.ComponentModel;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI.Controls;

/// <summary>
/// ============================================================================
/// PHÂN HỆ THÀNH VIÊN 1 (TV1): QUẢN TRỊ DỰ ÁN, NHÂN SỰ DEVELOPER &amp; PRODUCT BACKLOG
/// ============================================================================
/// Kiến trúc 3 tầng (Three-Layer) + Dependency Injection:
///   - UserControl này thuộc tầng GUI, KHÔNG tham chiếu DAL hay EF Core.
///   - Chỉ làm việc thông qua Interface tầng BUS: IProjectBacklogService (tiêm qua Constructor DI).
///   - Bao gồm 2 Sub-tab nghiệp vụ:
///       1) Product Backlog &amp; Lọc LINQ Đa tiêu chí (CRUD WorkItem, BR-03, BR-04)
///       2) Quản trị Dự án (Bootstrap Transaction #1 sinh Project + 3 Server + 2 Backlog, sửa Dự án)
///          &amp; Hồ sơ Nhân sự Developer (CRUD + Bật/Tắt trạng thái Active)
/// </summary>
public partial class UcProjectAndBacklog : UserControl
{
    // Service nghiệp vụ tầng BUS được tiêm từ DI Container (nullable để WinForms Designer khởi tạo không lỗi)
    private readonly IProjectBacklogService? _service;

    // Ngữ cảnh dự án và người thao tác hiện tại do MainForm truyền xuống
    private int _projectId;
    private string _operatorName = "Project Manager";

    // Cờ chống kích hoạt sự kiện vòng lặp (SelectedIndexChanged / SelectionChanged) khi đang gán DataSource
    private bool _isBinding;

    // Callback thông báo ngược lên MainForm tải lại ComboBox Dự án (khi vừa thêm/sửa Dự án)
    // Phải gắn [Browsable(false)] & [DesignerSerializationVisibility(Hidden)] để tránh lỗi WFO1000 (.NET 9/10 WinForms)
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<int?, Task>? OnProjectsListChangedAsync { get; set; }

    // Callback thông báo lên MainForm cập nhật lại Dashboard KPI và các tab khác khi dữ liệu thay đổi
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<Task>? OnDataChangedAsync { get; set; }

    // Điều khiển Tab con chia 2 khu vực chức năng của TV1
    private TabControl _subTabs = null!;

    // ---------------- Sub-tab 1: Product Backlog & Bộ lọc LINQ ----------------
    private ComboBox _cboFilterType = null!;
    private ComboBox _cboFilterStatus = null!;
    private CheckBox _chkBacklogOnly = null!;
    private TextBox _txtSearchKeyword = null!;
    private DataGridView _dgvBacklog = null!;

    // Form nhập liệu chi tiết WorkItem bên phải
    private int? _selectedWorkItemId;
    private TextBox _txtItemKey = null!;
    private TextBox _txtItemTitle = null!;
    private TextBox _txtItemDesc = null!;
    private ComboBox _cboItemType = null!;
    private ComboBox _cboItemPriority = null!;
    private NumericUpDown _numStoryPoints = null!;
    private NumericUpDown _numEstHours = null!;
    private Button _btnAddItem = null!;
    private Button _btnUpdateItem = null!;
    private Button _btnDeleteItem = null!;

    // ---------------- Sub-tab 2: Dự án (Bootstrap Transaction #1) ----------------
    private DataGridView _dgvProjects = null!;
    private int? _selectedProjectId;
    private ProjectStatus _selectedProjectStatus = ProjectStatus.Active;
    private TextBox _txtPrjCode = null!;
    private TextBox _txtPrjName = null!;
    private TextBox _txtPrjClient = null!;
    private NumericUpDown _numPrjBudget = null!;
    private NumericUpDown _numPrjHours = null!;
    private DateTimePicker _dtpPrjStart = null!;
    private DateTimePicker _dtpPrjEnd = null!;
    private CheckBox _chkBootstrapSeed = null!;
    private Button _btnCreatePrj = null!;
    private Button _btnUpdatePrj = null!;

    // ---------------- Sub-tab 2: Nhân sự Developer ----------------
    private DataGridView _dgvDevelopers = null!;
    private int? _selectedDevId;
    private bool _selectedDevIsActive = true; // Giữ nguyên trạng thái Active hiện tại khi bấm Cập nhật hồ sơ
    private TextBox _txtEmpCode = null!;
    private TextBox _txtDevName = null!;
    private TextBox _txtDevEmail = null!;
    private ComboBox _cboDevRole = null!;
    private TextBox _txtDevSkills = null!;
    private NumericUpDown _numDevRate = null!;
    private NumericUpDown _numDevCap = null!;

    /// <summary>Constructor không tham số dành riêng cho Visual Studio WinForms Designer</summary>
    public UcProjectAndBacklog()
    {
        InitializeComponent();
        BuildLayout();
    }

    /// <summary>
    /// Constructor chính dùng tại Runtime:
    /// Attribute [ActivatorUtilitiesConstructor] chỉ dẫn Microsoft DI Container luôn gọi constructor này
    /// và tự động tiêm IProjectBacklogService (tầng BUS) vào giao diện.
    /// </summary>
    [ActivatorUtilitiesConstructor]
    public UcProjectAndBacklog(IProjectBacklogService service)
    {
        InitializeComponent();
        _service = service;
        BuildLayout();
    }

    /// <summary>Chuyển nhanh đến Sub-tab mong muốn (0 = Backlog, 1 = Dự án &amp; Nhân sự)</summary>
    public void SelectSubTab(int index)
    {
        if (index >= 0 && index < _subTabs.TabPages.Count)
            _subTabs.SelectedIndex = index;
    }

    /// <summary>Khởi tạo cây điều khiển (Control Tree) gồm TabControl 2 trang con</summary>
    private void BuildLayout()
    {
        SuspendLayout();
        Padding = new Padding(8);

        _subTabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        // Lưu ý WinForms: TabPage.Text KHÔNG dùng '&' làm phím tắt (mnemonic) nên viết 1 dấu '&' bình thường
        var tabBacklog = new TabPage("1. Product Backlog & Lọc LINQ Đa tiêu chí");
        var tabPrjDev = new TabPage("2. Quản trị Dự án (Bootstrap Transaction) & Nhân sự Developer");

        BuildBacklogTab(tabBacklog);
        BuildProjectAndDevTab(tabPrjDev);

        _subTabs.TabPages.Add(tabBacklog);
        _subTabs.TabPages.Add(tabPrjDev);
        Controls.Add(_subTabs);
        ResumeLayout(true);
    }

    /// <summary>
    /// Xây dựng Sub-tab 1: Thanh lọc LINQ đa tiêu chí ở trên + SplitContainer (Trái: DataGridView Backlog, Phải: Form Editor)
    /// </summary>
    private void BuildBacklogTab(TabPage tab)
    {
        tab.BackColor = UiTheme.SlateSurface;
        tab.Padding = new Padding(8);

        // Thanh bộ lọc nằm ngang dùng FlowLayoutPanel (WrapContents = false để các điều khiển thẳng hàng 1 dòng)
        var pnlFilter = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(8, 7, 8, 4),
            WrapContents = false
        };

        // Bộ lọc Loại hạng mục (DropDownList khóa không cho gõ chữ tự do)
        pnlFilter.Controls.Add(new Label { Text = "Loại:", AutoSize = true, Margin = new Padding(4, 7, 2, 0), Font = new Font("Segoe UI", 9f, FontStyle.Bold) });
        _cboFilterType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 112, Font = new Font("Segoe UI", 9f) };
        _cboFilterType.Items.Add("-- Tất cả --");
        foreach (var val in Enum.GetValues<WorkItemType>()) _cboFilterType.Items.Add(val);
        _cboFilterType.SelectedIndex = 0;
        // Sự kiện SelectedIndexChanged: gọi truy vấn lọc bất đồng bộ khi người dùng đổi loại (bỏ qua nếu _isBinding = true)
        _cboFilterType.SelectedIndexChanged += async (_, _) => { if (!_isBinding) await LoadBacklogAsync(); };
        pnlFilter.Controls.Add(_cboFilterType);

        // Bộ lọc Trạng thái WorkItem
        pnlFilter.Controls.Add(new Label { Text = "Trạng thái:", AutoSize = true, Margin = new Padding(10, 7, 2, 0), Font = new Font("Segoe UI", 9f, FontStyle.Bold) });
        _cboFilterStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 122, Font = new Font("Segoe UI", 9f) };
        _cboFilterStatus.Items.Add("-- Tất cả --");
        foreach (var val in Enum.GetValues<WorkItemStatus>()) _cboFilterStatus.Items.Add(val);
        _cboFilterStatus.SelectedIndex = 0;
        _cboFilterStatus.SelectedIndexChanged += async (_, _) => { if (!_isBinding) await LoadBacklogAsync(); };
        pnlFilter.Controls.Add(_cboFilterStatus);

        // CheckBox lọc nhanh các hạng mục chưa đưa vào Sprint (SprintId == null)
        _chkBacklogOnly = new CheckBox
        {
            Text = "Chỉ hiện Backlog chưa vào Sprint",
            AutoSize = true,
            Margin = new Padding(12, 6, 8, 0),
            Font = new Font("Segoe UI", 9f)
        };
        _chkBacklogOnly.CheckedChanged += async (_, _) => { if (!_isBinding) await LoadBacklogAsync(); };
        pnlFilter.Controls.Add(_chkBacklogOnly);

        // TextBox tìm kiếm theo Mã Task hoặc Tiêu đề, hỗ trợ nhấn phím Enter (KeyDown)
        _txtSearchKeyword = new TextBox
        {
            Width = 200,
            Font = new Font("Segoe UI", 9f),
            PlaceholderText = "Tìm mã (CLD-...) hoặc tiêu đề...",
            Margin = new Padding(6, 4, 4, 0)
        };
        _txtSearchKeyword.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Tắt tiếng "bíp" mặc định của WinForms TextBox khi bấm Enter
                await LoadBacklogAsync();
            }
        };
        pnlFilter.Controls.Add(_txtSearchKeyword);

        var btnSearch = UiTheme.CreateStyledButton("Lọc (LINQ)", UiTheme.PrimaryBlue, 95, 29);
        btnSearch.Margin = new Padding(4, 2, 4, 0);
        btnSearch.Click += async (_, _) => await LoadBacklogAsync();
        pnlFilter.Controls.Add(btnSearch);

        var btnResetFilter = UiTheme.CreateStyledButton("Xóa lọc", UiTheme.MutedSlate, 78, 29);
        btnResetFilter.Margin = new Padding(2, 2, 4, 0);
        btnResetFilter.Click += async (_, _) =>
        {
            // Bật _isBinding để gán lại 4 điều khiển lọc mà KHÔNG kích hoạt 4 truy vấn DB liên tiếp
            _isBinding = true;
            _cboFilterType.SelectedIndex = 0;
            _cboFilterStatus.SelectedIndex = 0;
            _chkBacklogOnly.Checked = false;
            _txtSearchKeyword.Clear();
            _isBinding = false;
            await LoadBacklogAsync(); // Chỉ truy vấn DB đúng 1 lần sau khi đặt lại xong
        };
        pnlFilter.Controls.Add(btnResetFilter);

        // SplitContainer dọc an toàn (66% Trái: Bảng Backlog / 34% Phải: Form chi tiết WorkItem)
        var split = UiTheme.CreateSafeSplit(Orientation.Vertical, 0.66, 520, 360);
        split.Margin = new Padding(0, 6, 0, 0);

        // DataGridView hiển thị danh sách WorkItemDto
        // Cột Tiêu đề đặt AutoSize = Fill + MinimumWidth = 220; Sprint & Assignee đặt chiều rộng cố định gọn
        // để cột Tiêu đề luôn rộng rãi, dễ đọc trên mọi độ phân giải màn hình.
        _dgvBacklog = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleGrid(_dgvBacklog);
        _dgvBacklog.Columns.AddRange(
            UiTheme.CreateColumn("colKey", "Mã Task", "ItemKey", 80, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colTitle", "Tiêu đề hạng mục", "Title", 240, DataGridViewAutoSizeColumnMode.Fill, minWidth: 220),
            UiTheme.CreateColumn("colType", "Loại", "TypeText", 72, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colPri", "Ưu tiên", "PriorityText", 70, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colSp", "SP", "StoryPoints", 40, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colEst", "Ước (h)", "EstimatedHours", 60, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.#"),
            UiTheme.CreateColumn("colAct", "Thực (h)", "ActualHours", 60, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.#"),
            UiTheme.CreateColumn("colStatus", "Trạng thái", "StatusText", 86, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colSprint", "Sprint", "SprintName", 98, DataGridViewAutoSizeColumnMode.None),
            UiTheme.CreateColumn("colDev", "Assignee", "AssigneeName", 118, DataGridViewAutoSizeColumnMode.None)
        );
        // Sự kiện SelectionChanged đổ dòng được chọn sang Form bên phải; CellFormatting tô màu cảnh báo Priority/Status
        _dgvBacklog.SelectionChanged += DgvBacklog_SelectionChanged;
        _dgvBacklog.CellFormatting += DgvBacklog_CellFormatting;

        // Khung Form nhập liệu WorkItem dùng TableLayoutPanel 2 cột x 8 hàng để tự căn thẳng lề
        var grpEditor = new GroupBox
        {
            Text = "Chi tiết Hạng mục Công việc (WorkItem)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(10)
        };

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 8
        };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int r = 0; r < 6; r++) form.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Ô Mô tả kỹ thuật tự giãn chiếm phần còn lại
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));  // Hàng chứa 4 nút hành động

        _txtItemKey = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f), PlaceholderText = "VD: CLD-111", Margin = new Padding(3, 4, 3, 4) };
        _txtItemTitle = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f), Margin = new Padding(3, 4, 3, 4) };
        _txtItemDesc = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.2f), Multiline = true, ScrollBars = ScrollBars.Vertical, Margin = new Padding(3, 4, 3, 6) };

        // Bind trực tiếp Enum lên ComboBox.DataSource để SelectedItem trả đúng kiểu Enum (an toàn kiểu)
        _cboItemType = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f), DataSource = Enum.GetValues<WorkItemType>(), Margin = new Padding(3, 4, 3, 4) };
        _cboItemPriority = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f), DataSource = Enum.GetValues<PriorityLevel>(), Margin = new Padding(3, 4, 3, 4) };

        // NumericUpDown ép ràng buộc biên nhập liệu ngay ở tầng UI (Story Points 1..21, Giờ ước 0.5..200)
        _numStoryPoints = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 21, Value = 5, Font = new Font("Segoe UI", 9.5f), Margin = new Padding(3, 4, 3, 4) };
        _numEstHours = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0.5m, Maximum = 200m, DecimalPlaces = 1, Increment = 0.5m, Value = 8m, Font = new Font("Segoe UI", 9.5f), Margin = new Padding(3, 4, 3, 4) };

        AddFormRow(form, 0, "Mã ItemKey:", _txtItemKey);
        AddFormRow(form, 1, "Tiêu đề:", _txtItemTitle);
        AddFormRow(form, 2, "Loại:", _cboItemType);
        AddFormRow(form, 3, "Độ ưu tiên:", _cboItemPriority);
        AddFormRow(form, 4, "Story Points:", _numStoryPoints);
        AddFormRow(form, 5, "Giờ ước (h):", _numEstHours);
        AddFormRow(form, 6, "Mô tả kỹ thuật:", _txtItemDesc);

        // 4 nút chia đều 25% trong TableLayoutPanel giúp không bao giờ bị tràn hoặc cắt chữ khi co cửa sổ
        var btnGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0, 4, 0, 0) };
        for (int c = 0; c < 4; c++) btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var btnNew = UiTheme.CreateStyledButton("Nhập mới", UiTheme.MutedSlate);
        btnNew.Dock = DockStyle.Fill;
        btnNew.Margin = new Padding(0, 0, 4, 0);
        btnNew.Click += (_, _) =>
        {
            _dgvBacklog.ClearSelection();
            ResetWorkItemEditor();
        };

        _btnAddItem = UiTheme.CreateStyledButton("Thêm mới", UiTheme.SuccessGreen);
        _btnAddItem.Dock = DockStyle.Fill;
        _btnAddItem.Margin = new Padding(2, 0, 4, 0);
        _btnAddItem.Click += BtnAddItem_Click;

        _btnUpdateItem = UiTheme.CreateStyledButton("Lưu sửa", UiTheme.PrimaryBlue);
        _btnUpdateItem.Dock = DockStyle.Fill;
        _btnUpdateItem.Margin = new Padding(2, 0, 4, 0);
        _btnUpdateItem.Click += BtnUpdateItem_Click;

        _btnDeleteItem = UiTheme.CreateStyledButton("Xóa (BR-04)", UiTheme.DangerRed);
        _btnDeleteItem.Dock = DockStyle.Fill;
        _btnDeleteItem.Margin = new Padding(2, 0, 0, 0);
        _btnDeleteItem.Click += BtnDeleteItem_Click;

        btnGrid.Controls.Add(btnNew, 0, 0);
        btnGrid.Controls.Add(_btnAddItem, 1, 0);
        btnGrid.Controls.Add(_btnUpdateItem, 2, 0);
        btnGrid.Controls.Add(_btnDeleteItem, 3, 0);

        form.Controls.Add(btnGrid, 0, 7);
        form.SetColumnSpan(btnGrid, 2);

        grpEditor.Controls.Add(form);

        split.Panel1.Controls.Add(_dgvBacklog);
        split.Panel2.Controls.Add(grpEditor);

        // Thứ tự Add chuẩn WinForms Dock: Add control Dock.Fill trước, Dock.Top sau
        // để Dock.Top chiếm dải trên cùng và Dock.Fill tự lấp kín phần không gian còn lại.
        tab.Controls.Add(split);
        tab.Controls.Add(pnlFilter);
    }

    /// <summary>
    /// Xây dựng Sub-tab 2: Chia đôi 50/50
    ///   - Trái: Danh sách Dự án + Form Khởi tạo Bootstrap Transaction #1 &amp; Sửa thông tin Dự án
    ///   - Phải: Danh sách Nhân sự Developer + Form CRUD &amp; Bật/Tắt trạng thái Active
    /// </summary>
    private void BuildProjectAndDevTab(TabPage tab)
    {
        tab.BackColor = UiTheme.SlateSurface;
        tab.Padding = new Padding(8);

        var split = UiTheme.CreateSafeSplit(Orientation.Vertical, 0.50, 420, 420);

        // ---------------- NỬA TRÁI: QUẢN TRỊ DỰ ÁN ----------------
        // Lưu ý WinForms: Dùng "&&" trong GroupBox.Text để hiển thị ký tự '&' thật thay vì gạch chân phím tắt
        var grpPrj = new GroupBox
        {
            Text = "Quản trị Dự án && Khởi tạo Chuẩn DevOps (Bootstrap Transaction #1)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(8)
        };

        var prjLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        prjLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        prjLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // DataGridView Dự án tự co giãn
        prjLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 224F)); // Form nhập liệu cố định chiều cao

        _dgvProjects = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleGrid(_dgvProjects);
        _dgvProjects.Columns.AddRange(
            UiTheme.CreateColumn("colCode", "Mã DA", "ProjectCode", 90, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colName", "Tên dự án", "ProjectName", 160, DataGridViewAutoSizeColumnMode.Fill, minWidth: 140),
            UiTheme.CreateColumn("colBudget", "Ngân sách", "TotalBudget", 100, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "N0"),
            UiTheme.CreateColumn("colSpent", "Đã chi", "SpentBudget", 92, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "N0"),
            UiTheme.CreateColumn("colPct", "% Chi", "BudgetUsagePercent", 58, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.0'%'"),
            UiTheme.CreateColumn("colSt", "Trạng thái", "StatusText", 76, DataGridViewAutoSizeColumnMode.AllCells)
        );
        // Click 1 dòng dự án -> đổ dữ liệu xuống Form để chỉnh sửa thông tin Dự án
        _dgvProjects.SelectionChanged += DgvProjects_SelectionChanged;

        var prjForm = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 6, Padding = new Padding(0, 8, 0, 0) };
        prjForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        prjForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        prjForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 98F));
        prjForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        for (int r = 0; r < 4; r++) prjForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        prjForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F)); // Hàng CheckBox Bootstrap
        prjForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F)); // Hàng 3 nút hành động

        _txtPrjCode = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "PRJ-ECOM", Margin = new Padding(3, 4, 6, 4) };
        _txtPrjName = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Tên dự án phần mềm...", Margin = new Padding(3, 4, 3, 4) };
        _txtPrjClient = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Khách hàng...", Margin = new Padding(3, 4, 3, 4) };
        _numPrjBudget = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1000000m, Maximum = 50000000000m, Increment = 10000000m, Value = 250000000m, ThousandsSeparator = true, Margin = new Padding(3, 4, 6, 4) };
        _numPrjHours = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 20, Maximum = 100000, Value = 600, Margin = new Padding(3, 4, 3, 4) };
        _dtpPrjStart = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today, Margin = new Padding(3, 4, 6, 4) };
        _dtpPrjEnd = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today.AddMonths(4), Margin = new Padding(3, 4, 3, 4) };
        _chkBootstrapSeed = new CheckBox
        {
            Text = "Tự động sinh 3 Server (DEV / STAGING / PROD) + 2 Starter Backlog (Transaction)",
            Checked = true,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
            ForeColor = UiTheme.SuccessGreen
        };

        // 3 nút hành động Dự án chia tỷ lệ rõ ràng: Nhập mới (20%) | Khởi tạo Bootstrap (48%) | Lưu sửa Dự án (32%)
        var prjBtnGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = new Padding(0, 4, 0, 2) };
        prjBtnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        prjBtnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
        prjBtnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        prjBtnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var btnPrjNew = UiTheme.CreateStyledButton("Nhập mới", UiTheme.MutedSlate);
        btnPrjNew.Dock = DockStyle.Fill;
        btnPrjNew.Margin = new Padding(0, 0, 4, 0);
        btnPrjNew.Click += (_, _) =>
        {
            _dgvProjects.ClearSelection();
            ResetProjectEditor();
        };

        _btnCreatePrj = UiTheme.CreateStyledButton("Khởi tạo Bootstrap (Tx #1)", UiTheme.SuccessGreen);
        _btnCreatePrj.Dock = DockStyle.Fill;
        _btnCreatePrj.Margin = new Padding(2, 0, 4, 0);
        _btnCreatePrj.Click += BtnCreatePrj_Click;

        _btnUpdatePrj = UiTheme.CreateStyledButton("Lưu sửa Dự án", UiTheme.PrimaryBlue);
        _btnUpdatePrj.Dock = DockStyle.Fill;
        _btnUpdatePrj.Margin = new Padding(2, 0, 0, 0);
        _btnUpdatePrj.Enabled = false;
        _btnUpdatePrj.Click += BtnUpdatePrj_Click;

        prjBtnGrid.Controls.Add(btnPrjNew, 0, 0);
        prjBtnGrid.Controls.Add(_btnCreatePrj, 1, 0);
        prjBtnGrid.Controls.Add(_btnUpdatePrj, 2, 0);

        AddPairRow(prjForm, 0, "Mã dự án:", _txtPrjCode, "Khách hàng:", _txtPrjClient);
        prjForm.Controls.Add(new Label { Text = "Tên dự án:", AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 9f) }, 0, 1);
        prjForm.Controls.Add(_txtPrjName, 1, 1);
        prjForm.SetColumnSpan(_txtPrjName, 3);
        AddPairRow(prjForm, 2, "Ngân sách:", _numPrjBudget, "Quỹ giờ:", _numPrjHours);
        AddPairRow(prjForm, 3, "Bắt đầu:", _dtpPrjStart, "Kết thúc:", _dtpPrjEnd);

        prjForm.Controls.Add(_chkBootstrapSeed, 0, 4);
        prjForm.SetColumnSpan(_chkBootstrapSeed, 4);
        prjForm.Controls.Add(prjBtnGrid, 0, 5);
        prjForm.SetColumnSpan(prjBtnGrid, 4);

        prjLayout.Controls.Add(_dgvProjects, 0, 0);
        prjLayout.Controls.Add(prjForm, 0, 1);
        grpPrj.Controls.Add(prjLayout);

        // ---------------- NỬA PHẢI: HỒ SƠ NHÂN SỰ DEVELOPER ----------------
        var grpDev = new GroupBox
        {
            Text = "Hồ sơ Nhân sự Developer (Đơn giá giờ công && Quỹ Capacity Sprint)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(8)
        };

        var devLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        devLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        devLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        devLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 196F));

        _dgvDevelopers = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleGrid(_dgvDevelopers);
        _dgvDevelopers.Columns.AddRange(
            UiTheme.CreateColumn("colEmp", "Mã NV", "EmployeeCode", 74, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colFullName", "Họ tên", "FullName", 130, DataGridViewAutoSizeColumnMode.Fill, minWidth: 120),
            UiTheme.CreateColumn("colRole", "Vai trò", "RoleText", 92, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colRate", "Đơn giá/h", "HourlyRate", 88, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "N0"),
            UiTheme.CreateColumn("colCap", "Cap (h)", "DefaultSprintCapacityHours", 64, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.#"),
            UiTheme.CreateColumn("colAct", "Trạng thái", "ActiveText", 104, DataGridViewAutoSizeColumnMode.AllCells)
        );
        _dgvDevelopers.SelectionChanged += DgvDevelopers_SelectionChanged;

        var devForm = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 5, Padding = new Padding(0, 8, 0, 0) };
        devForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        devForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        devForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        devForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        for (int r = 0; r < 4; r++) devForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        devForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

        _txtEmpCode = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "DEV-006", Margin = new Padding(3, 4, 6, 4) };
        _txtDevName = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(3, 4, 6, 4) };
        _txtDevEmail = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "name@devflow.vn", Margin = new Padding(3, 4, 3, 4) };
        _cboDevRole = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Enum.GetValues<DevRole>(), Margin = new Padding(3, 4, 3, 4) };
        _txtDevSkills = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "C#, EF Core, MySQL, Docker", Margin = new Padding(3, 4, 3, 4) };
        _numDevRate = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 50000m, Maximum = 5000000m, Increment = 25000m, Value = 220000m, ThousandsSeparator = true, Margin = new Padding(3, 4, 6, 4) };
        _numDevCap = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 8m, Maximum = 160m, Value = 80m, DecimalPlaces = 1, Margin = new Padding(3, 4, 3, 4) };

        AddPairRow(devForm, 0, "Mã NV:", _txtEmpCode, "Vai trò:", _cboDevRole);
        AddPairRow(devForm, 1, "Họ tên:", _txtDevName, "Email:", _txtDevEmail);
        AddPairRow(devForm, 2, "Giá/giờ (đ):", _numDevRate, "Cap/Sprint:", _numDevCap);
        devForm.Controls.Add(new Label { Text = "Kỹ năng:", AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 9f) }, 0, 3);
        devForm.Controls.Add(_txtDevSkills, 1, 3);
        devForm.SetColumnSpan(_txtDevSkills, 3);

        var devBtnGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0, 4, 0, 2) };
        devBtnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        devBtnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
        devBtnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
        devBtnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        devBtnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var btnDevNew = UiTheme.CreateStyledButton("Mới", UiTheme.MutedSlate);
        btnDevNew.Dock = DockStyle.Fill;
        btnDevNew.Margin = new Padding(0, 0, 4, 0);
        btnDevNew.Click += (_, _) =>
        {
            _dgvDevelopers.ClearSelection();
            ResetDevEditor();
        };

        var btnDevAdd = UiTheme.CreateStyledButton("Thêm Dev", UiTheme.SuccessGreen);
        btnDevAdd.Dock = DockStyle.Fill;
        btnDevAdd.Margin = new Padding(2, 0, 4, 0);
        btnDevAdd.Click += BtnDevAdd_Click;

        var btnDevSave = UiTheme.CreateStyledButton("Cập nhật", UiTheme.PrimaryBlue);
        btnDevSave.Dock = DockStyle.Fill;
        btnDevSave.Margin = new Padding(2, 0, 4, 0);
        btnDevSave.Click += BtnDevSave_Click;

        var btnDevToggle = UiTheme.CreateStyledButton("Bật / Tắt Active", UiTheme.WarningAmber);
        btnDevToggle.Dock = DockStyle.Fill;
        btnDevToggle.Margin = new Padding(2, 0, 0, 0);
        btnDevToggle.Click += BtnDevToggle_Click;

        devBtnGrid.Controls.Add(btnDevNew, 0, 0);
        devBtnGrid.Controls.Add(btnDevAdd, 1, 0);
        devBtnGrid.Controls.Add(btnDevSave, 2, 0);
        devBtnGrid.Controls.Add(btnDevToggle, 3, 0);

        devForm.Controls.Add(devBtnGrid, 0, 4);
        devForm.SetColumnSpan(devBtnGrid, 4);

        devLayout.Controls.Add(_dgvDevelopers, 0, 0);
        devLayout.Controls.Add(devForm, 0, 1);
        grpDev.Controls.Add(devLayout);

        split.Panel1.Controls.Add(grpPrj);
        split.Panel2.Controls.Add(grpDev);
        tab.Controls.Add(split);
    }

    private static void AddFormRow(TableLayoutPanel panel, int row, string label, Control ctrl)
    {
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 9f, FontStyle.Regular) }, 0, row);
        panel.Controls.Add(ctrl, 1, row);
    }

    private static void AddPairRow(TableLayoutPanel panel, int row, string l1, Control c1, string l2, Control c2)
    {
        panel.Controls.Add(new Label { Text = l1, AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 9f) }, 0, row);
        panel.Controls.Add(c1, 1, row);
        panel.Controls.Add(new Label { Text = l2, AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 9f) }, 2, row);
        panel.Controls.Add(c2, 3, row);
    }

    /// <summary>Hàm công khai được MainForm gọi mỗi khi người dùng đổi Dự án hoặc bấm Làm mới</summary>
    public async Task LoadProjectContextAsync(int projectId, string operatorName)
    {
        _projectId = projectId;
        _operatorName = operatorName;
        if (_service == null) return;
        await LoadBacklogAsync();
        await LoadProjectsAndDevelopersAsync();
    }

    /// <summary>Tải danh sách Product Backlog theo 4 tiêu chí lọc LINQ bất đồng bộ từ tầng BUS</summary>
    private async Task LoadBacklogAsync()
    {
        if (_projectId <= 0 || _service == null) return;

        WorkItemType? typeFilter = _cboFilterType.SelectedItem is WorkItemType t ? t : null;
        WorkItemStatus? statusFilter = _cboFilterStatus.SelectedItem is WorkItemStatus s ? s : null;
        bool backlogOnly = _chkBacklogOnly.Checked;
        string? keyword = _txtSearchKeyword.Text;

        _isBinding = true;
        try
        {
            var items = await _service.GetWorkItemsAsync(_projectId, null, typeFilter, statusFilter, backlogOnly, keyword);
            _dgvBacklog.DataSource = items;
            _dgvBacklog.ClearSelection();
            ResetWorkItemEditor();
        }
        finally
        {
            _isBinding = false;
        }
    }

    /// <summary>Tải đồng bộ danh sách Dự án &amp; Hồ sơ Developer</summary>
    private async Task LoadProjectsAndDevelopersAsync()
    {
        if (_service == null) return;
        _isBinding = true;
        try
        {
            _dgvProjects.DataSource = await _service.GetProjectsAsync();
            _dgvProjects.ClearSelection();
            ResetProjectEditor();

            _dgvDevelopers.DataSource = await _service.GetDevelopersAsync();
            _dgvDevelopers.ClearSelection();
            ResetDevEditor();
        }
        finally
        {
            _isBinding = false;
        }
    }

    /// <summary>
    /// Sự kiện SelectionChanged của lưới Backlog:
    /// Đổ dữ liệu DTO của dòng đang chọn sang Form bên phải, đồng thời bật/tắt nút Sửa &amp; Xóa theo luật BR-04.
    /// </summary>
    private void DgvBacklog_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding) return;
        if (_dgvBacklog.CurrentRow?.DataBoundItem is WorkItemDto dto)
        {
            _selectedWorkItemId = dto.WorkItemId;
            _txtItemKey.Text = dto.ItemKey;
            _txtItemKey.ReadOnly = true; // Không cho sửa mã định danh ItemKey khi đang cập nhật
            _txtItemTitle.Text = dto.Title;
            _txtItemDesc.Text = dto.Description;
            _cboItemType.SelectedItem = dto.ItemType;
            _cboItemPriority.SelectedItem = dto.Priority;
            _numStoryPoints.Value = Math.Clamp(dto.StoryPoints, 1, 21);
            _numEstHours.Value = Math.Clamp(dto.EstimatedHours, 0.5m, 200m);

            _btnAddItem.Enabled = false;
            _btnUpdateItem.Enabled = dto.Status != WorkItemStatus.Released; // Đã Released thì khóa sửa
            _btnDeleteItem.Enabled = dto.Status == WorkItemStatus.Backlog;  // BR-04: Chỉ cho xóa ở trạng thái Backlog
        }
    }

    /// <summary>
    /// Sự kiện CellFormatting của lưới Backlog:
    /// Tô màu chữ trực quan theo mức độ ưu tiên (Critical = Đỏ, High = Cam) và trạng thái (Done/Released = Xanh lá).
    /// </summary>
    private void DgvBacklog_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        string colName = _dgvBacklog.Columns[e.ColumnIndex].Name;
        if (colName == "colPri" && e.Value != null)
        {
            string val = e.Value.ToString() ?? string.Empty;
            if (val == "Critical")
            {
                e.CellStyle!.ForeColor = UiTheme.DangerRed;
                e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            }
            else if (val == "High")
            {
                e.CellStyle!.ForeColor = UiTheme.WarningAmber;
                e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            }
        }
        else if (colName == "colStatus" && e.Value != null)
        {
            string val = e.Value.ToString() ?? string.Empty;
            if (val is "Done" or "Released")
            {
                e.CellStyle!.ForeColor = UiTheme.SuccessGreen;
                e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            }
            else if (val == "InProgress")
            {
                e.CellStyle!.ForeColor = UiTheme.PrimaryBlue;
            }
        }
    }

    /// <summary>Đưa Form nhập WorkItem về trạng thái Thêm mới</summary>
    private void ResetWorkItemEditor()
    {
        _selectedWorkItemId = null;
        _txtItemKey.ReadOnly = false;
        _txtItemKey.Clear();
        _txtItemTitle.Clear();
        _txtItemDesc.Clear();
        _cboItemType.SelectedItem = WorkItemType.Feature;
        _cboItemPriority.SelectedItem = PriorityLevel.Medium;
        _numStoryPoints.Value = 5;
        _numEstHours.Value = 8m;
        _btnAddItem.Enabled = true;
        _btnUpdateItem.Enabled = false;
        _btnDeleteItem.Enabled = false;
    }

    /// <summary>Xử lý nút "Thêm mới" WorkItem vào Product Backlog (gọi IProjectBacklogService.CreateWorkItemAsync)</summary>
    private async void BtnAddItem_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        await RunGuardedAsync(sender as Button, async () =>
        {
            var item = new WorkItem
            {
                ProjectId = _projectId,
                ItemKey = _txtItemKey.Text,
                Title = _txtItemTitle.Text,
                Description = _txtItemDesc.Text,
                ItemType = (WorkItemType)_cboItemType.SelectedItem!,
                Priority = (PriorityLevel)_cboItemPriority.SelectedItem!,
                StoryPoints = (int)_numStoryPoints.Value,
                EstimatedHours = _numEstHours.Value
            };

            await _service.CreateWorkItemAsync(item, _operatorName);
            MessageBox.Show($"Đã thêm hạng mục '{item.ItemKey}' vào Product Backlog!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadBacklogAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        }, restoreButtonOnSuccess: false);
    }

    /// <summary>Xử lý nút "Lưu sửa" thông tin WorkItem đang chọn</summary>
    private async void BtnUpdateItem_Click(object? sender, EventArgs e)
    {
        if (!_selectedWorkItemId.HasValue || _service == null) return;
        await RunGuardedAsync(sender as Button, async () =>
        {
            var item = new WorkItem
            {
                WorkItemId = _selectedWorkItemId.Value,
                ProjectId = _projectId,
                ItemKey = _txtItemKey.Text,
                Title = _txtItemTitle.Text,
                Description = _txtItemDesc.Text,
                ItemType = (WorkItemType)_cboItemType.SelectedItem!,
                Priority = (PriorityLevel)_cboItemPriority.SelectedItem!,
                StoryPoints = (int)_numStoryPoints.Value,
                EstimatedHours = _numEstHours.Value
            };

            await _service.UpdateWorkItemAsync(item);
            MessageBox.Show("Đã cập nhật hạng mục công việc!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadBacklogAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        }, restoreButtonOnSuccess: false);
    }

    /// <summary>Xử lý nút "Xóa (BR-04)" — hỏi xác nhận trước khi gọi tầng BUS kiểm tra điều kiện xóa an toàn</summary>
    private async void BtnDeleteItem_Click(object? sender, EventArgs e)
    {
        if (!_selectedWorkItemId.HasValue || _service == null) return;
        if (MessageBox.Show($"Xác nhận xóa hạng mục '{_txtItemKey.Text}' khỏi Product Backlog?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        await RunGuardedAsync(sender as Button, async () =>
        {
            await _service.DeleteBacklogItemAsync(_selectedWorkItemId.Value);
            MessageBox.Show("Đã xóa hạng mục khỏi Backlog!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadBacklogAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        }, restoreButtonOnSuccess: false);
    }

    /// <summary>
    /// Sự kiện SelectionChanged của lưới Dự án:
    /// Đổ thông tin Dự án đang chọn xuống Form để cho phép chỉnh sửa (khóa Mã dự án và CheckBox Bootstrap).
    /// </summary>
    private void DgvProjects_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding) return;
        if (_dgvProjects.CurrentRow?.DataBoundItem is ProjectSummaryDto p)
        {
            _selectedProjectId = p.ProjectId;
            _selectedProjectStatus = p.Status;
            _txtPrjCode.Text = p.ProjectCode;
            _txtPrjCode.ReadOnly = true; // Không cho sửa mã định danh ProjectCode
            _txtPrjName.Text = p.ProjectName;
            _txtPrjClient.Text = p.ClientName;
            _numPrjBudget.Value = Math.Clamp(p.TotalBudget, _numPrjBudget.Minimum, _numPrjBudget.Maximum);
            _numPrjHours.Value = Math.Clamp(p.PlannedHours, _numPrjHours.Minimum, _numPrjHours.Maximum);
            _dtpPrjStart.Value = p.StartDate == default ? DateTime.Today : p.StartDate;
            _dtpPrjEnd.Value = p.TargetEndDate == default ? DateTime.Today.AddMonths(4) : p.TargetEndDate;

            _chkBootstrapSeed.Enabled = false;
            _btnCreatePrj.Enabled = false;
            _btnUpdatePrj.Enabled = true;
        }
    }

    /// <summary>Đưa Form Dự án về chế độ Khởi tạo mới (Bootstrap Transaction #1)</summary>
    private void ResetProjectEditor()
    {
        _selectedProjectId = null;
        _selectedProjectStatus = ProjectStatus.Active;
        _txtPrjCode.ReadOnly = false;
        _txtPrjCode.Clear();
        _txtPrjName.Clear();
        _txtPrjClient.Clear();
        _numPrjBudget.Value = 250000000m;
        _numPrjHours.Value = 600m;
        _dtpPrjStart.Value = DateTime.Today;
        _dtpPrjEnd.Value = DateTime.Today.AddMonths(4);
        _chkBootstrapSeed.Enabled = true;
        _chkBootstrapSeed.Checked = true;
        _btnCreatePrj.Enabled = true;
        _btnUpdatePrj.Enabled = false;
    }

    /// <summary>
    /// Xử lý nút "Khởi tạo Bootstrap (Tx #1)":
    /// Gọi Transaction đa bảng tạo đồng thời 1 Project + 3 ServerEnvironments + 2 Starter Backlog + 2 Audit History.
    /// </summary>
    private async void BtnCreatePrj_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        await RunGuardedAsync(sender as Button, async () =>
        {
            var prj = new Project
            {
                ProjectCode = _txtPrjCode.Text,
                ProjectName = _txtPrjName.Text,
                ClientName = _txtPrjClient.Text,
                TotalBudget = _numPrjBudget.Value,
                PlannedHours = _numPrjHours.Value,
                StartDate = _dtpPrjStart.Value.Date,
                TargetEndDate = _dtpPrjEnd.Value.Date,
                Status = ProjectStatus.Active
            };

            var created = await _service.CreateProjectBootstrapAsync(prj, _chkBootstrapSeed.Checked, _operatorName);
            MessageBox.Show(
                $"Khởi tạo Dự án '{created.ProjectCode}' thành công qua Bootstrap Transaction!\n" +
                $"Đã sinh đồng bộ 3 môi trường Server (DEV / STAGING / PRODUCTION)" +
                (_chkBootstrapSeed.Checked ? " và 2 hạng mục Starter Backlog." : "."),
                "Bootstrap Transaction thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            await LoadProjectsAndDevelopersAsync();
            // Báo MainForm nạp lại ComboBox Dự án và tự động chuyển sang dự án vừa tạo
            if (OnProjectsListChangedAsync != null) await OnProjectsListChangedAsync(created.ProjectId);
        }, restoreButtonOnSuccess: false);
    }

    /// <summary>Xử lý nút "Lưu sửa Dự án" — cập nhật thông tin dự án đang chọn (giữ nguyên ProjectCode &amp; kiểm tra Ngân sách &gt;= Đã chi)</summary>
    private async void BtnUpdatePrj_Click(object? sender, EventArgs e)
    {
        if (!_selectedProjectId.HasValue || _service == null)
        {
            MessageBox.Show("Hãy chọn một dự án trong danh sách để chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int updatedProjectId = _selectedProjectId.Value;
        await RunGuardedAsync(sender as Button, async () =>
        {
            var prj = new Project
            {
                ProjectId = updatedProjectId,
                ProjectCode = _txtPrjCode.Text,
                ProjectName = _txtPrjName.Text,
                ClientName = _txtPrjClient.Text,
                TotalBudget = _numPrjBudget.Value,
                PlannedHours = _numPrjHours.Value,
                StartDate = _dtpPrjStart.Value.Date,
                TargetEndDate = _dtpPrjEnd.Value.Date,
                Status = _selectedProjectStatus // Bảo toàn trạng thái hiện tại của dự án
            };

            await _service.UpdateProjectAsync(prj);
            MessageBox.Show($"Đã cập nhật thông tin Dự án '{prj.ProjectCode}'!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            await LoadProjectsAndDevelopersAsync();
            if (OnProjectsListChangedAsync != null) await OnProjectsListChangedAsync(updatedProjectId);
        }, restoreButtonOnSuccess: false);
    }

    /// <summary>Sự kiện SelectionChanged của lưới Developer: đổ hồ sơ nhân sự sang Form bên dưới</summary>
    private void DgvDevelopers_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding) return;
        if (_dgvDevelopers.CurrentRow?.DataBoundItem is DeveloperDto d)
        {
            _selectedDevId = d.DeveloperId;
            _selectedDevIsActive = d.IsActive; // Lưu lại trạng thái Active thật để không ghi đè thành true khi Lưu sửa
            _txtEmpCode.Text = d.EmployeeCode;
            _txtEmpCode.ReadOnly = true;
            _txtDevName.Text = d.FullName;
            _txtDevEmail.Text = d.Email;
            _cboDevRole.SelectedItem = d.RoleTitle;
            _txtDevSkills.Text = d.SkillStack;
            _numDevRate.Value = Math.Clamp(d.HourlyRate, 50000m, 5000000m);
            _numDevCap.Value = Math.Clamp(d.DefaultSprintCapacityHours, 8m, 160m);
        }
    }

    /// <summary>Đưa Form nhân sự Developer về trạng thái Thêm mới</summary>
    private void ResetDevEditor()
    {
        _selectedDevId = null;
        _selectedDevIsActive = true;
        _txtEmpCode.ReadOnly = false;
        _txtEmpCode.Clear();
        _txtDevName.Clear();
        _txtDevEmail.Clear();
        _txtDevSkills.Clear();
        _cboDevRole.SelectedItem = DevRole.BackendDev;
        _numDevRate.Value = 220000m;
        _numDevCap.Value = 80m;
    }

    /// <summary>Xử lý nút "Thêm Dev" — thêm mới hồ sơ Developer vào hệ thống</summary>
    private async void BtnDevAdd_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        await RunGuardedAsync(sender as Button, async () =>
        {
            var dev = new Developer
            {
                EmployeeCode = _txtEmpCode.Text,
                FullName = _txtDevName.Text,
                Email = _txtDevEmail.Text,
                RoleTitle = (DevRole)_cboDevRole.SelectedItem!,
                SkillStack = _txtDevSkills.Text,
                HourlyRate = _numDevRate.Value,
                DefaultSprintCapacityHours = _numDevCap.Value,
                IsActive = true
            };
            await _service.CreateDeveloperAsync(dev);
            MessageBox.Show($"Đã thêm nhân sự '{dev.FullName}'!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadProjectsAndDevelopersAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    /// <summary>Xử lý nút "Cập nhật" — sửa hồ sơ Developer đang chọn (bảo toàn IsActive hiện có)</summary>
    private async void BtnDevSave_Click(object? sender, EventArgs e)
    {
        if (!_selectedDevId.HasValue || _service == null)
        {
            MessageBox.Show("Hãy chọn một nhân sự trong danh sách để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        await RunGuardedAsync(sender as Button, async () =>
        {
            var dev = new Developer
            {
                DeveloperId = _selectedDevId.Value,
                EmployeeCode = _txtEmpCode.Text,
                FullName = _txtDevName.Text,
                Email = _txtDevEmail.Text,
                RoleTitle = (DevRole)_cboDevRole.SelectedItem!,
                SkillStack = _txtDevSkills.Text,
                HourlyRate = _numDevRate.Value,
                DefaultSprintCapacityHours = _numDevCap.Value,
                IsActive = _selectedDevIsActive
            };
            await _service.UpdateDeveloperAsync(dev);
            MessageBox.Show("Cập nhật hồ sơ nhân sự thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadProjectsAndDevelopersAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    /// <summary>Xử lý nút "Bật / Tắt Active" — chuyển trạng thái Đang hoạt động &lt;-&gt; Tạm ngưng của nhân sự</summary>
    private async void BtnDevToggle_Click(object? sender, EventArgs e)
    {
        if (!_selectedDevId.HasValue || _service == null)
        {
            MessageBox.Show("Hãy chọn một nhân sự trong danh sách để đổi trạng thái!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        await RunGuardedAsync(sender as Button, async () =>
        {
            await _service.ToggleDeveloperActiveAsync(_selectedDevId.Value);
            await LoadProjectsAndDevelopersAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    /// <summary>
    /// Hàm bọc bảo vệ chuẩn cho mọi thao tác bất đồng bộ (async/await) khi bấm nút trên WinForms:
    ///   1. Khóa tạm nút bấm (chống bấm đúp gây gửi 2 Transaction song song) &amp; bật con trỏ WaitCursor.
    ///   2. Bắt mọi ngoại lệ nghiệp vụ từ tầng BUS (InvalidOperationException / ArgumentException) và hiện MessageBox rõ ràng.
    ///   3. Trong khối finally luôn khôi phục con trỏ; chỉ tự bật lại nút nếu có lỗi hoặc tác vụ không tự điều khiển trạng thái Enabled sau reload.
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
