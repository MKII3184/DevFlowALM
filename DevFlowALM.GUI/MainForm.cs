using System.ComponentModel;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.GUI.Controls;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI;

/// <summary>
/// Cửa sổ chính (Shell Form) của ứng dụng DevFlow ALM.
/// Áp dụng kiến trúc Shell + 4 Modular UserControls (mỗi thành viên phụ trách riêng 1 UserControl độc lập).
/// Toàn bộ Services và UserControls được tiêm qua Constructor Dependency Injection.
/// </summary>
public partial class MainForm : Form
{
    // Các Interface tầng BUS được tiêm từ DI Container (GUI không bao giờ gọi DAL hay DbContext!)
    private readonly IProjectBacklogService? _projectService;
    private readonly IReleaseCostingService? _releaseService;

    // 4 UserControl con tương ứng 4 Tab chính của ứng dụng
    private readonly UcDashboardOverview _ucDashboard = null!;
    private readonly UcProjectAndBacklog _ucProjectBacklog = null!;
    private readonly UcSprintAndKanban _ucSprintKanban = null!;
    private readonly UcReleaseAndCosting _ucReleaseCosting = null!;

    // Cờ chặn sự kiện SelectedIndexChanged bắn lặp ngoài ý muốn khi đang gán DataSource cho ComboBox/TabControl
    private bool _isBinding;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool SuppressCloseConfirmation { get; set; }

    private ComboBox _cboActiveProject = null!;
    private ComboBox _cboOperator = null!;
    private ProgressBar _prgHeaderBudget = null!;
    private Label _lblHeaderBudget = null!;
    private Label _lblProdBadge = null!;
    private TabControl _tabMain = null!;

    /// <summary>
    /// Constructor không tham số dành riêng cho Visual Studio WinForms Designer khi mở thiết kế giao diện.
    /// </summary>
    public MainForm()
    {
        InitializeComponent();
        _ucDashboard = new UcDashboardOverview();
        _ucProjectBacklog = new UcProjectAndBacklog();
        _ucSprintKanban = new UcSprintAndKanban();
        _ucReleaseCosting = new UcReleaseAndCosting();
        BuildShellLayout();
    }

    /// <summary>
    /// Constructor Dependency Injection chính — thuộc tính [ActivatorUtilitiesConstructor] chỉ định
    /// cho Microsoft DI Container ưu tiên gọi constructor này lúc chạy ứng dụng thật.
    /// </summary>
    [ActivatorUtilitiesConstructor]
    public MainForm(
        IProjectBacklogService projectService,
        IReleaseCostingService releaseService,
        UcDashboardOverview ucDashboard,
        UcProjectAndBacklog ucProjectBacklog,
        UcSprintAndKanban ucSprintKanban,
        UcReleaseAndCosting ucReleaseCosting)
    {
        InitializeComponent();

        _projectService = projectService;
        _releaseService = releaseService;
        _ucDashboard = ucDashboard;
        _ucProjectBacklog = ucProjectBacklog;
        _ucSprintKanban = ucSprintKanban;
        _ucReleaseCosting = ucReleaseCosting;

        BuildShellLayout();
        WireCallbacks();
    }

    /// <summary>
    /// Khởi tạo thanh Header 6 cột co giãn tự động (TableLayoutPanel) và TabControl 4 phân hệ.
    /// </summary>
    private void BuildShellLayout()
    {
        SuspendLayout();

        // Thanh Header xanh Navy phía trên cùng (Dock = Top)
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = UiTheme.NavyHeader,
            Padding = new Padding(12, 8, 12, 8)
        };

        // Dùng TableLayoutPanel 6 cột (Absolute + Percent) thay vì tọa độ Point(x,y) cứng để không bị đè chữ khi resize
        var headerGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 1,
            BackColor = UiTheme.NavyHeader
        };
        headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 275F)); // Cột 0: Thương hiệu
        headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));   // Cột 1: Chọn Dự án Active
        headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));   // Cột 2: Chọn Người vận hành Audit
        headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));   // Cột 3: Thanh tiến độ Ngân sách
        headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F)); // Cột 4: Badge phiên bản PROD Live
        headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 102F)); // Cột 5: Nút Làm mới
        headerGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Cột 0: Brand Title
        var brandBox = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        brandBox.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        brandBox.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        brandBox.Controls.Add(new Label
        {
            Text = "DEVFLOW ALM",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.FromArgb(56, 189, 248),
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 0);
        brandBox.Controls.Add(new Label
        {
            Text = "3-Layer • DI • Async • ACID Transactions",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8f),
            ForeColor = Color.FromArgb(148, 163, 184),
            TextAlign = ContentAlignment.TopLeft
        }, 0, 1);

        // Cột 1: ComboBox chọn Dự án hiện hành
        // DropDownStyle = DropDownList: chỉ cho phép chọn từ danh sách, không gõ tự do
        // DisplayMember / ValueMember: hiển thị thuộc tính "DisplayLabel", lấy giá trị khóa "ProjectId"
        var prjBox = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(4, 0, 8, 0) };
        prjBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        prjBox.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        prjBox.Controls.Add(new Label
        {
            Text = "Dự án đang chọn:",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(203, 213, 225)
        }, 0, 0);
        _cboActiveProject = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = "DisplayLabel",
            ValueMember = "ProjectId",
            Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
        };
        // Sự kiện đổi Dự án (async void) -> tải lại ngữ cảnh cho Header & toàn bộ 4 Tab con
        _cboActiveProject.SelectedIndexChanged += async (_, _) =>
        {
            if (!_isBinding) await RefreshActiveProjectContextAsync();
        };
        prjBox.Controls.Add(_cboActiveProject, 0, 1);

        // Cột 2: ComboBox chọn Người vận hành (ghi vào ChangedBy / DeployedBy của bảng Audit Trail)
        var opBox = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(4, 0, 8, 0) };
        opBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        opBox.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        opBox.Controls.Add(new Label
        {
            Text = "Người vận hành (Audit):",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(203, 213, 225)
        }, 0, 0);
        _cboOperator = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9f)
        };
        _cboOperator.SelectedIndexChanged += async (_, _) =>
        {
            if (!_isBinding) await RefreshActiveProjectContextAsync();
        };
        opBox.Controls.Add(_cboOperator, 0, 1);

        // Cột 3: Thanh tiến độ tiêu hao ngân sách Realtime
        var budBox = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(4, 2, 10, 4) };
        budBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        budBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        _lblHeaderBudget = new Label
        {
            Text = "Ngân sách: 0%",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.BottomLeft
        };
        _prgHeaderBudget = new ProgressBar
        {
            Dock = DockStyle.Fill,
            Minimum = 0,
            Maximum = 100
        };
        budBox.Controls.Add(_lblHeaderBudget, 0, 0);
        budBox.Controls.Add(_prgHeaderBudget, 0, 1);

        // Cột 4: Nhãn Badge nổi bật hiển thị phiên bản đang chạy Live trên Production
        _lblProdBadge = new Label
        {
            Text = "PROD: ...",
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 12, 8, 12),
            BackColor = UiTheme.SuccessGreen,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };

        // Cột 5: Nút làm mới toàn cục
        var btnRefresh = UiTheme.CreateStyledButton("Làm mới", UiTheme.PrimaryBlue, 96, 34);
        btnRefresh.Dock = DockStyle.Fill;
        btnRefresh.Margin = new Padding(4, 12, 0, 12);
        btnRefresh.Click += async (_, _) => await RefreshActiveProjectContextAsync();

        headerGrid.Controls.Add(brandBox, 0, 0);
        headerGrid.Controls.Add(prjBox, 1, 0);
        headerGrid.Controls.Add(opBox, 2, 0);
        headerGrid.Controls.Add(budBox, 3, 0);
        headerGrid.Controls.Add(_lblProdBadge, 4, 0);
        headerGrid.Controls.Add(btnRefresh, 5, 0);
        pnlHeader.Controls.Add(headerGrid);

        // TabControl trung tâm chứa 4 UserControl con (Dock = Fill)
        _tabMain = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Padding = new Point(12, 6)
        };

        _ucDashboard.Dock = DockStyle.Fill;
        _ucProjectBacklog.Dock = DockStyle.Fill;
        _ucSprintKanban.Dock = DockStyle.Fill;
        _ucReleaseCosting.Dock = DockStyle.Fill;

        var tab0 = new TabPage("Dashboard Tổng quan (KPI)");
        tab0.Controls.Add(_ucDashboard);

        var tab1 = new TabPage("Phân hệ 1: Dự án, Nhân sự & Backlog (TV1)");
        tab1.Controls.Add(_ucProjectBacklog);

        var tab2 = new TabPage("Phân hệ 2: Lập Sprint, Capacity & Kanban (TV2)");
        tab2.Controls.Add(_ucSprintKanban);

        var tab3 = new TabPage("Phân hệ 3: Worklog, Release & Deploy Server (TV3)");
        tab3.Controls.Add(_ucReleaseCosting);

        _tabMain.TabPages.AddRange(new[] { tab0, tab1, tab2, tab3 });

        // Mỗi khi người dùng chuyển Tab, tự động tải dữ liệu mới nhất cho Tab vừa chọn
        _tabMain.SelectedIndexChanged += async (_, _) =>
        {
            if (!_isBinding) await RefreshCurrentTabOnlyAsync();
        };

        // Chú ý thứ tự Dock Z-Order trong WinForms: add Control Dock.Fill TRƯỚC, Dock.Top SAU
        Controls.Add(_tabMain);
        Controls.Add(pnlHeader);

        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;

        ResumeLayout(true);
    }

    /// <summary>
    /// Kết nối sự kiện Callback bất đồng bộ từ các UserControl con ngược lên MainForm:
    ///   - Khi TV1 tạo Dự án mới (Bootstrap) -> MainForm nạp lại ComboBox Dự án và chuyển sang dự án mới
    ///   - Khi TV1/TV2/TV3 thay đổi dữ liệu (WorkLog, Deploy, Rollback...) -> cập nhật ngay thanh Ngân sách & Badge PROD trên Header
    /// </summary>
    private void WireCallbacks()
    {
        _ucProjectBacklog.OnProjectsListChangedAsync = async newProjectId =>
        {
            await LoadProjectsAndOperatorsAsync(newProjectId);
            await RefreshActiveProjectContextAsync();
        };
        _ucProjectBacklog.OnDataChangedAsync = RefreshHeaderAndDashboardAsync;
        _ucSprintKanban.OnDataChangedAsync = RefreshHeaderAndDashboardAsync;
        _ucReleaseCosting.OnDataChangedAsync = RefreshHeaderAndDashboardAsync;
    }

    /// <summary>
    /// Sự kiện Form Load (async void): tải danh sách Dự án + Operator và nạp dữ liệu lần đầu không gây đơ UI
    /// </summary>
    private async void MainForm_Load(object? sender, EventArgs e)
    {
        if (_projectService == null || _releaseService == null) return;
        try
        {
            await LoadProjectsAndOperatorsAsync(null);
            await RefreshActiveProjectContextAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi khởi tải ứng dụng: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Hàm hỗ trợ chế độ kiểm thử chụp ảnh giao diện chuyển đúng Tab/SubTab</summary>
    public async Task SelectViewForVerificationAsync(int mainTabIndex, int subTabIndex = 0)
    {
        _isBinding = true;
        try
        {
            _tabMain.SelectedIndex = mainTabIndex;
            if (mainTabIndex == 1) _ucProjectBacklog.SelectSubTab(subTabIndex);
            else if (mainTabIndex == 3) _ucReleaseCosting.SelectSubTab(subTabIndex);
        }
        finally
        {
            _isBinding = false;
        }

        await RefreshCurrentTabOnlyAsync();
        PerformLayout();
        Refresh();
    }

    private async Task LoadProjectsAndOperatorsAsync(int? selectProjectId)
    {
        if (_projectService == null) return;
        _isBinding = true; // Tắt kích hoạt sự kiện SelectedIndexChanged trong lúc đang gán DataSource
        try
        {
            var projects = await _projectService.GetProjectsAsync();
            _cboActiveProject.DataSource = projects;

            if (projects.Count > 0)
            {
                if (selectProjectId.HasValue && projects.Any(p => p.ProjectId == selectProjectId.Value))
                    _cboActiveProject.SelectedValue = selectProjectId.Value;
                else
                    _cboActiveProject.SelectedIndex = 0;
            }

            var devs = await _projectService.GetDevelopersAsync(activeOnly: true);
            var operators = devs.Select(d => $"{d.FullName} ({d.RoleTitle})").ToList();
            if (operators.Count == 0) operators.Add("System Admin");

            string? prevOp = _cboOperator.SelectedItem?.ToString();
            _cboOperator.DataSource = operators;
            if (!string.IsNullOrEmpty(prevOp) && operators.Contains(prevOp))
                _cboOperator.SelectedItem = prevOp;
            else
                _cboOperator.SelectedIndex = 0;
        }
        finally
        {
            _isBinding = false;
        }
    }

    private int CurrentProjectId => _cboActiveProject.SelectedValue is int id ? id : 0;
    private string CurrentOperator => _cboOperator.SelectedItem?.ToString() ?? "Operator";

    public async Task RefreshActiveProjectContextAsync()
    {
        int projectId = CurrentProjectId;
        if (projectId <= 0 || _releaseService == null) return;

        await RefreshHeaderAndDashboardAsync();
        await _ucProjectBacklog.LoadProjectContextAsync(projectId, CurrentOperator);
        await _ucSprintKanban.LoadProjectContextAsync(projectId, CurrentOperator);
        await _ucReleaseCosting.LoadProjectContextAsync(projectId, CurrentOperator);
    }

    private async Task RefreshCurrentTabOnlyAsync()
    {
        int projectId = CurrentProjectId;
        if (projectId <= 0 || _releaseService == null) return;

        await RefreshHeaderKpiStripAsync(projectId);
        switch (_tabMain.SelectedIndex)
        {
            case 0:
                await _ucDashboard.LoadProjectContextAsync(projectId);
                break;
            case 1:
                await _ucProjectBacklog.LoadProjectContextAsync(projectId, CurrentOperator);
                break;
            case 2:
                await _ucSprintKanban.LoadProjectContextAsync(projectId, CurrentOperator);
                break;
            case 3:
                await _ucReleaseCosting.LoadProjectContextAsync(projectId, CurrentOperator);
                break;
        }
    }

    private async Task RefreshHeaderAndDashboardAsync()
    {
        int projectId = CurrentProjectId;
        if (projectId <= 0 || _releaseService == null) return;

        await RefreshHeaderKpiStripAsync(projectId);
        await _ucDashboard.LoadProjectContextAsync(projectId);
    }

    private async Task RefreshHeaderKpiStripAsync(int projectId)
    {
        if (_releaseService == null) return;
        var kpi = await _releaseService.GetProjectDashboardKpiAsync(projectId);
        _lblHeaderBudget.Text = $"Ngân sách: {kpi.BudgetUsagePercent:0.0}% ({kpi.SpentBudget:N0}đ)";
        // Math.Clamp kẹp giá trị trong [0..100] tránh lỗi ArgumentOutOfRangeException của ProgressBar
        _prgHeaderBudget.Value = (int)Math.Clamp(Math.Round(kpi.BudgetUsagePercent), 0, 100);
        _lblProdBadge.Text = $"PROD: {kpi.LiveProdVersion}";
        _lblProdBadge.BackColor = kpi.LiveProdVersion.StartsWith("(") ? UiTheme.MutedSlate : UiTheme.SuccessGreen;
    }

    /// <summary>
    /// Sự kiện FormClosing duy nhất đảm bảo khi người dùng bấm nút X hoặc Alt+F4 đều chỉ hỏi xác nhận ĐÚNG 1 LẦN.
    /// Nếu chọn No -> đặt e.Cancel = true để hủy thao tác đóng cửa sổ.
    /// </summary>
    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (SuppressCloseConfirmation) return;

        if (MessageBox.Show("Bạn có chắc chắn muốn đóng DevFlow ALM Console không?",
            "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            e.Cancel = true;
        }
    }
}
