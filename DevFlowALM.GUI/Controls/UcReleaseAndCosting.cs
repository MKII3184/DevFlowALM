using System.ComponentModel;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI.Controls;

/// <summary>
/// PHÂN HỆ THÀNH VIÊN 3 &amp; 4:
///   - TV3 (Sub-tab 2): Worklog Timesheet &amp; Khấu trừ Ngân sách (Transaction #4 — 5 bảng)
///   - TV4 (Sub-tab 1): Đóng gói Release Package (Transaction #5a), Triển khai Server Quality Gate
///     &amp; Rollback Khẩn cấp (Transactions #5b/5c)
/// Toàn bộ control tĩnh đã nằm trong UcReleaseAndCosting.Designer.cs để kéo–thả trực tiếp trên Visual Studio;
/// chỉ 3 thẻ Server DEV/STAGING/PROD được sinh động từ CSDL trong RenderServerCards().
/// </summary>
public partial class UcReleaseAndCosting : UserControl
{
    private readonly IReleaseCostingService? _releaseService;
    private readonly IProjectBacklogService? _projectService;

    private int _projectId;
    private string _operatorName = "DevOps Engineer";
    private bool _isBinding;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<Task>? OnDataChangedAsync { get; set; }

    /// <summary>Constructor không tham số dành cho WinForms Designer</summary>
    public UcReleaseAndCosting()
    {
        InitializeComponent();
        ConfigureRuntimeControls();
        WireEvents();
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
        ConfigureRuntimeControls();
        WireEvents();
    }

    public void SelectSubTab(int index)
    {
        if (index >= 0 && index < _subTabs.TabPages.Count)
            _subTabs.SelectedIndex = index;
    }

    private void ConfigureRuntimeControls()
    {
        _txtBuildNumber.PlaceholderText = $"build-{DateTime.Now:yyyyMMdd}.1";
        _dtpWorkDate.Value = DateTime.Today;

        UiTheme.EnableGridDoubleBuffer(_dgvReleases);
        UiTheme.EnableGridDoubleBuffer(_dgvDeployHistory);
        UiTheme.EnableGridDoubleBuffer(_dgvWorkLogs);
        UiTheme.AttachSafeSplitRatio(mainSplit, 0.45, 220, 260);
        UiTheme.AttachSafeSplitRatio(topSplit, 0.42, 380, 450);
        UiTheme.AttachSafeSplitRatio(bottomSplit, 0.55, 450, 360);
        UiTheme.AttachSafeSplitRatio(splitWorklog, 0.36, 380, 460);
    }

    private void WireEvents()
    {
        btnCreateRelease.Click += BtnCreateRelease_Click;
        _dgvReleases.SelectionChanged += DgvReleases_SelectionChanged;

        _cboWorklogDev.SelectedIndexChanged += (_, _) => UpdateCostPreview();
        _numWorkHours.ValueChanged += (_, _) => UpdateCostPreview();
        btnLogWork.Click += BtnLogWork_Click;
    }

    public async Task LoadProjectContextAsync(int projectId, string operatorName)
    {
        _projectId = projectId;
        _operatorName = operatorName;
        if (_projectId <= 0 || _projectService == null || _releaseService == null) return;

        _isBinding = true;
        try
        {
            var allItems = await _projectService.GetWorkItemsAsync(_projectId);
            var loggableItems = allItems
                .Where(w => w.Status != WorkItemStatus.Backlog && w.Status != WorkItemStatus.Released)
                .ToList();
            _cboWorklogTask.DataSource = loggableItems;

            var activeDevs = await _projectService.GetDevelopersAsync(activeOnly: true);
            _cboWorklogDev.DataSource = activeDevs;

            _dgvWorkLogs.DataSource = await _releaseService.GetWorkLogsByProjectAsync(_projectId);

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

    private void RenderServerCards(List<EnvironmentStatusDto> envs)
    {
        _flpServerCards.SuspendLayout();
        var oldControls = _flpServerCards.Controls.Cast<Control>().ToArray();
        _flpServerCards.Controls.Clear();
        foreach (var old in oldControls) old.Dispose();

        foreach (var env in envs)
        {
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
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 6F));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));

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
            btnDeploy.Tag = env;
            btnDeploy.Click += BtnCardDeploy_Click;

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
