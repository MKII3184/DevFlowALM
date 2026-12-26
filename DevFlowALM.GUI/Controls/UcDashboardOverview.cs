using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI.Controls;

/// <summary>
/// Màn hình Dashboard KPI Tổng quan Dự án (Phân hệ Thành viên 3).
/// Toàn bộ control tĩnh đã nằm trong UcDashboardOverview.Designer.cs để kéo–thả trực tiếp trên Visual Studio;
/// tệp này chỉ giữ logic nạp dữ liệu bất đồng bộ và sinh động 3 thẻ trạng thái Server từ MySQL.
/// </summary>
public partial class UcDashboardOverview : UserControl
{
    private readonly IReleaseCostingService? _releaseService;
    private readonly ISprintExecutionService? _sprintService;

    private int _projectId;

    /// <summary>Constructor không tham số cho Visual Studio WinForms Designer</summary>
    public UcDashboardOverview()
    {
        InitializeComponent();
        ConfigureRuntimeHelpers();
    }

    /// <summary>Constructor DI nhận 2 Interface tầng BUS lúc chạy ứng dụng</summary>
    [ActivatorUtilitiesConstructor]
    public UcDashboardOverview(
        IReleaseCostingService releaseService,
        ISprintExecutionService sprintService)
    {
        InitializeComponent();
        _releaseService = releaseService;
        _sprintService = sprintService;
        ConfigureRuntimeHelpers();
    }

    private void ConfigureRuntimeHelpers()
    {
        UiTheme.EnableGridDoubleBuffer(_dgvTeamCapacitySnapshot);
        UiTheme.EnableGridDoubleBuffer(_dgvRecentDeploys);
        UiTheme.AttachSafeSplitRatio(splitBottom, 0.48, 320, 320);
    }

    /// <summary>Tải bất đồng bộ toàn bộ dữ liệu KPI, môi trường Server và bảng tổng hợp theo ProjectId đang chọn</summary>
    public async Task LoadProjectContextAsync(int projectId)
    {
        _projectId = projectId;
        if (_projectId <= 0 || _releaseService == null || _sprintService == null) return;

        var kpi = await _releaseService.GetProjectDashboardKpiAsync(_projectId);
        var envs = await _releaseService.GetEnvironmentsByProjectAsync(_projectId);
        var deploys = await _releaseService.GetDeploymentHistoryAsync(_projectId);
        var sprints = await _sprintService.GetSprintsByProjectAsync(_projectId);

        _lblBudgetVal.Text = $"{kpi.SpentBudget:N0} đ";
        _lblBudgetSub.Text = $"Tổng: {kpi.TotalBudget:N0} đ ({kpi.BudgetUsagePercent:0.0}%)\nĐã log: {kpi.LoggedHours:0.#}h / {kpi.PlannedHours:0.#}h";
        _prgBudget.Value = (int)Math.Clamp(Math.Round(kpi.BudgetUsagePercent), 0, 100);

        _lblProgressVal.Text = $"{kpi.CompletedItemsCount} / {kpi.TotalItemsCount} Items";
        _lblProgressSub.Text = $"Hoàn thành: {kpi.CompletionRatePercent:0.0}%\nBacklog: {kpi.BacklogItemsCount} | Đang làm: {kpi.InProgressItemsCount}";
        _prgCompletion.Value = (int)Math.Clamp(Math.Round(kpi.CompletionRatePercent), 0, 100);

        _lblSprintVal.Text = $"{kpi.TeamAvgLoadPercent:0.0}% Tải TB";
        _lblSprintSub.Text = kpi.ActiveSprintName;

        _lblProdVal.Text = kpi.LiveProdVersion;
        _lblProdSub.Text = $"Tổng Deploy: {kpi.TotalDeployments} lần\nSự cố Rollback: {kpi.TotalRollbacks} lần";

        // Sinh động các thẻ trạng thái Server Environment vào FlowLayoutPanel (giải phóng thẻ cũ tránh rò GDI)
        _flpEnvs.SuspendLayout();
        var oldCards = _flpEnvs.Controls.Cast<Control>().ToArray();
        _flpEnvs.Controls.Clear();
        foreach (var old in oldCards) old.Dispose();

        foreach (var env in envs)
        {
            Color badgeColor = env.HealthStatus switch
            {
                ServerHealthStatus.Healthy => UiTheme.SuccessGreen,
                ServerHealthStatus.RolledBack => UiTheme.WarningAmber,
                ServerHealthStatus.Degraded => UiTheme.DangerRed,
                _ => UiTheme.PrimaryBlue
            };

            var card = new Panel
            {
                Width = 370,
                Height = 104,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(6)
            };

            var bar = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = badgeColor };
            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(8, 6, 8, 6)
            };
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            content.Controls.Add(new Label
            {
                Text = $"[{env.TierText.ToUpperInvariant()}] {env.EnvName}",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.3f, FontStyle.Bold),
                ForeColor = UiTheme.NavyHeader,
                UseMnemonic = false
            }, 0, 0);

            content.Controls.Add(new Label
            {
                Text = $"Phiên bản: {env.CurrentVersionTag}   |   Health: {env.HealthText}",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                ForeColor = badgeColor,
                UseMnemonic = false
            }, 0, 1);

            content.Controls.Add(new Label
            {
                Text = $"URL: {env.ServerUrl}\nCập nhật: {(env.LastDeployedAt.HasValue ? env.LastDeployedAt.Value.ToString("dd/MM/yyyy HH:mm") : "Chưa triển khai")}",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.3f),
                ForeColor = UiTheme.MutedSlate,
                UseMnemonic = false
            }, 0, 2);

            card.Controls.Add(content);
            card.Controls.Add(bar);
            _flpEnvs.Controls.Add(card);
        }
        _flpEnvs.ResumeLayout(true);

        _dgvRecentDeploys.DataSource = deploys.Take(12).ToList();

        var activeSprint = sprints.FirstOrDefault(s => s.Status == SprintStatus.Active);
        if (activeSprint != null)
        {
            var caps = await _sprintService.GetSprintCapacitiesAsync(activeSprint.SprintId);
            _dgvTeamCapacitySnapshot.DataSource = caps;
        }
        else
        {
            _dgvTeamCapacitySnapshot.DataSource = new List<SprintCapacityDto>();
        }
    }
}
