using System.ComponentModel;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.GUI.Controls;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI;

/// <summary>Cửa sổ chính siêu gọn: 1 Header chọn dự án + 4 Tab tương ứng đúng 4 thành viên</summary>
public partial class MainForm : Form
{
    private readonly IProjectBacklogService? _projectService;
    private readonly IReleaseReportService? _releaseService;
    private bool _isBinding;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool SuppressCloseConfirmation { get; set; }

    public MainForm()
    {
        InitializeComponent();
    }

    [ActivatorUtilitiesConstructor]
    public MainForm(
        IProjectBacklogService projectService,
        IReleaseReportService releaseService,
        UcProjectBacklog ucProjectBacklog,
        UcSprintTeam ucSprintTeam,
        UcTaskBoard ucTaskBoard,
        UcReleaseReport ucReleaseReport)
    {
        InitializeComponent();
        _projectService = projectService;
        _releaseService = releaseService;

        _ucProjectBacklog = Swap(tabTv1, _ucProjectBacklog, ucProjectBacklog);
        _ucSprintTeam = Swap(tabTv2, _ucSprintTeam, ucSprintTeam);
        _ucTaskBoard = Swap(tabTv3, _ucTaskBoard, ucTaskBoard);
        _ucReleaseReport = Swap(tabTv4, _ucReleaseReport, ucReleaseReport);

        _ucProjectBacklog.OnProjectsChangedAsync = async id =>
        {
            await LoadProjectsAsync(id);
            await RefreshAllAsync();
        };
        _ucProjectBacklog.OnDataChangedAsync = RefreshHeaderAndCurrentTabAsync;
        _ucSprintTeam.OnDataChangedAsync = RefreshHeaderAndCurrentTabAsync;
        _ucTaskBoard.OnDataChangedAsync = RefreshHeaderAndCurrentTabAsync;
        _ucReleaseReport.OnDataChangedAsync = RefreshHeaderAndCurrentTabAsync;
    }

    private static T Swap<T>(TabPage tab, T oldCtrl, T newCtrl) where T : UserControl
    {
        tab.Controls.Remove(oldCtrl);
        oldCtrl.Dispose();
        newCtrl.Dock = DockStyle.Fill;
        tab.Controls.Add(newCtrl);
        return newCtrl;
    }

    private int CurrentProjectId => cboProject.SelectedValue is int id ? id : 0;

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        if (_projectService == null) return;
        await UiTheme.RunAsync(this, null, async () =>
        {
            await LoadProjectsAsync(null);
            await RefreshAllAsync();
        });
    }

    private async void CboProject_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_isBinding) await RefreshAllAsync();
    }

    private async void BtnRefresh_Click(object? sender, EventArgs e)
    {
        await RefreshAllAsync();
    }

    private async void TabMain_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_isBinding) await RefreshHeaderAndCurrentTabAsync();
    }

    public async Task SelectTabForVerifyAsync(int tabIndex)
    {
        _isBinding = true;
        try { tabMain.SelectedIndex = tabIndex; }
        finally { _isBinding = false; }
        await RefreshHeaderAndCurrentTabAsync();
        PerformLayout();
        Refresh();
    }

    private async Task LoadProjectsAsync(int? selectId)
    {
        if (_projectService == null) return;
        _isBinding = true;
        try
        {
            var projects = await _projectService.GetProjectsAsync();
            cboProject.DataSource = projects;
            if (projects.Count > 0)
            {
                if (selectId.HasValue && projects.Any(p => p.ProjectId == selectId.Value))
                    cboProject.SelectedValue = selectId.Value;
                else
                    cboProject.SelectedIndex = 0;
            }
        }
        finally { _isBinding = false; }
    }

    private async Task RefreshAllAsync()
    {
        int id = CurrentProjectId;
        if (id <= 0 || _releaseService == null) return;
        await RefreshHeaderAsync(id);
        await _ucProjectBacklog.LoadDataAsync(id);
        await _ucSprintTeam.LoadDataAsync(id);
        await _ucTaskBoard.LoadDataAsync(id);
        await _ucReleaseReport.LoadDataAsync(id);
    }

    private async Task RefreshHeaderAndCurrentTabAsync()
    {
        int id = CurrentProjectId;
        if (id <= 0 || _releaseService == null) return;
        await RefreshHeaderAsync(id);
        switch (tabMain.SelectedIndex)
        {
            case 0: await _ucProjectBacklog.LoadDataAsync(id); break;
            case 1: await _ucSprintTeam.LoadDataAsync(id); break;
            case 2: await _ucTaskBoard.LoadDataAsync(id); break;
            case 3: await _ucReleaseReport.LoadDataAsync(id); break;
        }
    }

    private async Task RefreshHeaderAsync(int projectId)
    {
        if (_releaseService == null) return;
        var kpi = await _releaseService.GetProjectKpiAsync(projectId);
        lblBudget.Text = $"Ngân sách: {kpi.SpentBudget:N0} / {kpi.TotalBudget:N0} đ ({kpi.BudgetPercent:0.0}%)";
        prgBudget.Value = (int)Math.Clamp(Math.Round(kpi.BudgetPercent), 0, 100);
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (SuppressCloseConfirmation) return;
        if (MessageBox.Show("Bạn muốn thoát DevFlow ALM?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            e.Cancel = true;
    }
}
