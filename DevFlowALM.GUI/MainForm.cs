using System.ComponentModel;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.GUI.Controls;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI;

/// <summary>
/// Cửa sổ chính (Shell Form) của ứng dụng DevFlow ALM.
/// Toàn bộ control Header, TabControl và 4 UserControl đều đã nằm trong MainForm.Designer.cs
/// để xem và kéo–thả trực tiếp trong Visual Studio WinForms Designer;
/// ở runtime, Constructor DI sẽ thay thế 4 tab bằng các instance UserControl được tiêm từ ServiceCollection.
/// </summary>
public partial class MainForm : Form
{
    private readonly IProjectBacklogService? _projectService;
    private readonly IReleaseCostingService? _releaseService;

    // Cờ chặn sự kiện SelectedIndexChanged bắn lặp ngoài ý muốn khi đang gán DataSource cho ComboBox/TabControl
    private bool _isBinding;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool SuppressCloseConfirmation { get; set; }

    /// <summary>
    /// Constructor không tham số dành riêng cho Visual Studio WinForms Designer khi mở thiết kế giao diện.
    /// </summary>
    public MainForm()
    {
        InitializeComponent();
        WireEvents();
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

        // Thay thế 4 instance placeholder tạo bởi Designer bằng 4 instance đã được DI Container tiêm Services
        _ucDashboard = ReplaceTabControl(tabDashboard, _ucDashboard, ucDashboard);
        _ucProjectBacklog = ReplaceTabControl(tabProjectBacklog, _ucProjectBacklog, ucProjectBacklog);
        _ucSprintKanban = ReplaceTabControl(tabSprintKanban, _ucSprintKanban, ucSprintKanban);
        _ucReleaseCosting = ReplaceTabControl(tabReleaseCosting, _ucReleaseCosting, ucReleaseCosting);

        WireEvents();
        WireCallbacks();
    }

    private static T ReplaceTabControl<T>(TabPage tab, T designerPlaceholder, T diInstance) where T : UserControl
    {
        tab.Controls.Remove(designerPlaceholder);
        designerPlaceholder.Dispose();
        diInstance.Dock = DockStyle.Fill;
        tab.Controls.Add(diInstance);
        return diInstance;
    }

    private void WireEvents()
    {
        _cboActiveProject.SelectedIndexChanged += async (_, _) =>
        {
            if (!_isBinding) await RefreshActiveProjectContextAsync();
        };

        _cboOperator.SelectedIndexChanged += async (_, _) =>
        {
            if (!_isBinding) await RefreshActiveProjectContextAsync();
        };

        btnRefresh.Click += async (_, _) => await RefreshActiveProjectContextAsync();

        _tabMain.SelectedIndexChanged += async (_, _) =>
        {
            if (!_isBinding) await RefreshCurrentTabOnlyAsync();
        };

        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;
    }

    /// <summary>
    /// Kết nối sự kiện Callback bất đồng bộ từ các UserControl con ngược lên MainForm:
    ///   - Khi TV1 tạo Dự án mới (Bootstrap) -> MainForm nạp lại ComboBox Dự án và chuyển sang dự án mới
    ///   - Khi TV1/TV2/TV3/TV4 thay đổi dữ liệu (WorkLog, Deploy, Rollback...) -> cập nhật ngay thanh Ngân sách & Badge PROD trên Header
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
        _isBinding = true;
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
        _prgHeaderBudget.Value = (int)Math.Clamp(Math.Round(kpi.BudgetUsagePercent), 0, 100);
        _lblProdBadge.Text = $"PROD: {kpi.LiveProdVersion}";
        _lblProdBadge.BackColor = kpi.LiveProdVersion.StartsWith("(") ? UiTheme.MutedSlate : UiTheme.SuccessGreen;
    }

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
