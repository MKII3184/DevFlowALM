using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI.Controls;

/// <summary>
/// Màn hình Dashboard KPI Tổng quan Dự án (Phân hệ Thành viên 3).
/// Hiển thị tức thời 4 thẻ chỉ số KPI (Ngân sách, Tiến độ, Tải trung bình Sprint Active, Phiên bản Prod Live),
/// dải thẻ trạng thái 3 môi trường Server và 2 bảng đối chiếu Capacity + Lịch sử Deploy gần đây.
/// </summary>
public partial class UcDashboardOverview : UserControl
{
    private readonly IReleaseCostingService? _releaseService;
    private readonly ISprintExecutionService? _sprintService;

    private int _projectId;

    private Label _lblBudgetVal = null!;
    private Label _lblBudgetSub = null!;
    private ProgressBar _prgBudget = null!;

    private Label _lblProgressVal = null!;
    private Label _lblProgressSub = null!;
    private ProgressBar _prgCompletion = null!;

    private Label _lblSprintVal = null!;
    private Label _lblSprintSub = null!;

    private Label _lblProdVal = null!;
    private Label _lblProdSub = null!;

    private FlowLayoutPanel _flpEnvs = null!;
    private DataGridView _dgvRecentDeploys = null!;
    private DataGridView _dgvTeamCapacitySnapshot = null!;

    /// <summary>Constructor không tham số cho Visual Studio WinForms Designer</summary>
    public UcDashboardOverview()
    {
        InitializeComponent();
        BuildLayout();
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
        BuildLayout();
    }

    private void BuildLayout()
    {
        SuspendLayout();
        Padding = new Padding(12);

        // Bố cục dọc 3 hàng dùng TableLayoutPanel: Hàng 0 (KPI 148px), Hàng 1 (Server Cards 162px), Hàng 2 (2 Grids 100%)
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 148F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 162F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Hàng 0: 4 thẻ KPI chia đều 25% mỗi cột
        var kpiRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 8)
        };
        for (int i = 0; i < 4; i++) kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        kpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Lưu ý WinForms: ký tự '&' đơn trong Label/GroupBox bị hiểu là phím tắt mnemonic -> dùng "&&" để hiện dấu '&'
        kpiRow.Controls.Add(BuildKpiCard("NGÂN SÁCH ĐÃ SỬ DỤNG", UiTheme.SuccessGreen, true, out _lblBudgetVal, out _lblBudgetSub, out _prgBudget), 0, 0);
        kpiRow.Controls.Add(BuildKpiCard("TIẾN ĐỘ HOÀN THÀNH WORK ITEMS", UiTheme.PrimaryBlue, true, out _lblProgressVal, out _lblProgressSub, out _prgCompletion), 1, 0);
        kpiRow.Controls.Add(BuildKpiCard("SPRINT ACTIVE && TẢI TEAM", UiTheme.IndigoAccent, false, out _lblSprintVal, out _lblSprintSub, out _), 2, 0);
        kpiRow.Controls.Add(BuildKpiCard("PHIÊN BẢN PRODUCTION LIVE", UiTheme.WarningAmber, false, out _lblProdVal, out _lblProdSub, out _), 3, 0);

        // Hàng 1: Dải thẻ trạng thái Hạ tầng Server (FlowLayoutPanel tự sắp xếp thẻ theo hàng ngang)
        var grpEnv = new GroupBox
        {
            Text = "Trạng thái Hạ tầng Máy chủ Dự án (DEV / STAGING / PRODUCTION)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = UiTheme.NavyHeader,
            BackColor = Color.White,
            Padding = new Padding(8)
        };
        _flpEnvs = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = false,
            BackColor = UiTheme.SlateSurface,
            Padding = new Padding(4)
        };
        grpEnv.Controls.Add(_flpEnvs);

        // Hàng 2: SplitContainer chia 48% bên trái (Capacity Team) / 52% bên phải (Lịch sử Deploy gần đây)
        var bottomSplit = UiTheme.CreateSafeSplit(Orientation.Vertical, 0.48, 320, 320);
        bottomSplit.Margin = new Padding(0, 8, 0, 0);

        var grpCap = new GroupBox
        {
            Text = "Phân bổ Capacity Đội ngũ (Sprint Active)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(6)
        };
        _dgvTeamCapacitySnapshot = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleGrid(_dgvTeamCapacitySnapshot);
        _dgvTeamCapacitySnapshot.Columns.AddRange(
            UiTheme.CreateColumn("colDev", "Developer", "DeveloperName", 150, DataGridViewAutoSizeColumnMode.Fill, minWidth: 130),
            UiTheme.CreateColumn("colRole", "Vai trò", "RoleText", 118, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colAlloc", "Đã giao (h)", "AllocatedHours", 92, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.#"),
            UiTheme.CreateColumn("colMax", "Tối đa (h)", "MaxCapacityHours", 86, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.#"),
            UiTheme.CreateColumn("colPct", "% Tải", "LoadPercentage", 70, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.0'%'")
        );
        grpCap.Controls.Add(_dgvTeamCapacitySnapshot);

        var grpDep = new GroupBox
        {
            Text = "Lịch sử Triển khai && Rollback Gần đây",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(6)
        };
        _dgvRecentDeploys = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleGrid(_dgvRecentDeploys);
        _dgvRecentDeploys.Columns.AddRange(
            UiTheme.CreateColumn("colTime", "Thời gian", "DeployedAt", 132, DataGridViewAutoSizeColumnMode.AllCells, format: "dd/MM/yyyy HH:mm"),
            UiTheme.CreateColumn("colEnv", "Môi trường", "EnvironmentName", 155, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colAct", "Hành động", "ActionTypeText", 88, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colVer", "Phiên bản", "VersionTag", 86, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colBy", "Thực hiện", "DeployedBy", 115, DataGridViewAutoSizeColumnMode.Fill, minWidth: 100)
        );
        grpDep.Controls.Add(_dgvRecentDeploys);

        bottomSplit.Panel1.Controls.Add(grpCap);
        bottomSplit.Panel2.Controls.Add(grpDep);

        root.Controls.Add(kpiRow, 0, 0);
        root.Controls.Add(grpEnv, 0, 1);
        root.Controls.Add(bottomSplit, 0, 2);

        Controls.Add(root);
        ResumeLayout(true);
    }

    /// <summary>Hàm dựng thẻ KPI có dải màu nhấn trên đỉnh, số liệu chính, mô tả phụ và ProgressBar tùy chọn</summary>
    private static Panel BuildKpiCard(
        string title,
        Color accent,
        bool showProgress,
        out Label valueLbl,
        out Label subLbl,
        out ProgressBar progress)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(5),
            BorderStyle = BorderStyle.FixedSingle
        };

        var inner = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(10, 6, 10, 8)
        };
        inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 5F));
        inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        inner.RowStyles.Add(new RowStyle(SizeType.Absolute, showProgress ? 16F : 4F));

        var topStrip = new Panel { Dock = DockStyle.Fill, BackColor = accent, Margin = new Padding(0) };
        var lblTitle = new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.3f, FontStyle.Bold),
            ForeColor = UiTheme.MutedSlate,
            TextAlign = ContentAlignment.BottomLeft
        };
        valueLbl = new Label
        {
            Text = "...",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
            ForeColor = UiTheme.NavyHeader,
            TextAlign = ContentAlignment.MiddleLeft
        };
        subLbl = new Label
        {
            Text = "",
            Dock = DockStyle.Fill,
            UseMnemonic = false, // Tắt mnemonic để tên Sprint chứa dấu '&' (VD: "Rate Limiter & Billing") hiển thị nguyên vẹn
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = UiTheme.MutedSlate,
            TextAlign = ContentAlignment.TopLeft
        };
        progress = new ProgressBar
        {
            Dock = DockStyle.Fill,
            Minimum = 0,
            Maximum = 100,
            Visible = showProgress
        };

        inner.Controls.Add(topStrip, 0, 0);
        inner.Controls.Add(lblTitle, 0, 1);
        inner.Controls.Add(valueLbl, 0, 2);
        inner.Controls.Add(subLbl, 0, 3);
        inner.Controls.Add(progress, 0, 4);

        card.Controls.Add(inner);
        return card;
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

        // Sinh động các thẻ trạng thái Server Environment vào FlowLayoutPanel
        _flpEnvs.SuspendLayout();
        _flpEnvs.Controls.Clear();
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
                ForeColor = UiTheme.NavyHeader
            }, 0, 0);

            content.Controls.Add(new Label
            {
                Text = $"Phiên bản: {env.CurrentVersionTag}   |   Health: {env.HealthText}",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                ForeColor = badgeColor
            }, 0, 1);

            content.Controls.Add(new Label
            {
                Text = $"URL: {env.ServerUrl}\nCập nhật: {(env.LastDeployedAt.HasValue ? env.LastDeployedAt.Value.ToString("dd/MM/yyyy HH:mm") : "Chưa triển khai")}",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.3f),
                ForeColor = UiTheme.MutedSlate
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
