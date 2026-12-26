using System.ComponentModel;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI.Controls;

/// <summary>TV4 — Tab 4: Đóng gói Release, Deploy Staging -> Production, Rollback &amp; KPI</summary>
public partial class UcReleaseReport : UserControl
{
    private readonly IReleaseReportService? _service;
    private int _projectId;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<Task>? OnDataChangedAsync { get; set; }

    public UcReleaseReport()
    {
        InitializeComponent();
        UiTheme.EnableDoubleBuffer(dgvReleases);
    }

    [ActivatorUtilitiesConstructor]
    public UcReleaseReport(IReleaseReportService service)
    {
        InitializeComponent();
        _service = service;
        UiTheme.EnableDoubleBuffer(dgvReleases);
    }

    public async Task LoadDataAsync(int projectId)
    {
        _projectId = projectId;
        if (_service == null || _projectId <= 0) return;

        var kpi = await _service.GetProjectKpiAsync(_projectId);
        lblKpiBudgetVal.Text = $"{kpi.SpentBudget:N0} đ";
        lblKpiBudgetSub.Text = $"Tổng: {kpi.TotalBudget:N0} đ ({kpi.BudgetPercent:0.0}%)";
        lblKpiTaskVal.Text = $"{kpi.DoneTasks} / {kpi.TotalTasks} Tasks";
        lblKpiTaskSub.Text = kpi.TotalTasks > 0 ? $"Hoàn thành {kpi.DoneTasks * 100 / kpi.TotalTasks}%" : "Chưa có task";
        lblKpiProdVal.Text = kpi.LiveProdVersion;
        lblKpiProdSub.Text = $"Tổng bản phát hành: {kpi.TotalReleases}";

        var doneItems = await _service.GetDoneUnpackagedItemsAsync(_projectId);
        clbDone.Items.Clear();
        foreach (var i in doneItems) clbDone.Items.Add(i, false);
        clbDone.DisplayMember = "PickLabel";

        dgvReleases.DataSource = await _service.GetReleasesAsync(_projectId);
    }

    private async void BtnPack_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        var ids = clbDone.CheckedItems.OfType<WorkItemDto>().Select(w => w.WorkItemId).ToList();

        await UiTheme.RunAsync(this, btnPack, async () =>
        {
            var rel = await _service.CreateReleaseAsync(_projectId, txtVersion.Text, txtTitle.Text, ids);
            MessageBox.Show($"Đã đóng gói bản '{rel.VersionTag}' ({rel.ItemCount} công việc)!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtVersion.Clear();
            txtTitle.Clear();
            await LoadDataAsync(_projectId);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnStaging_Click(object? sender, EventArgs e)
    {
        if (_service == null || dgvReleases.CurrentRow?.DataBoundItem is not ReleaseDto r) return;
        await UiTheme.RunAsync(this, btnStaging, async () =>
        {
            await _service.DeployToStagingAsync(r.ReleaseId);
            await LoadDataAsync(_projectId);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnProd_Click(object? sender, EventArgs e)
    {
        if (_service == null || dgvReleases.CurrentRow?.DataBoundItem is not ReleaseDto r) return;
        await UiTheme.RunAsync(this, btnProd, async () =>
        {
            await _service.DeployToProductionAsync(r.ReleaseId);
            MessageBox.Show($"Đã đưa bản '{r.VersionTag}' lên PRODUCTION!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadDataAsync(_projectId);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnRollback_Click(object? sender, EventArgs e)
    {
        if (_service == null || dgvReleases.CurrentRow?.DataBoundItem is not ReleaseDto r) return;
        if (MessageBox.Show($"Rollback bản '{r.VersionTag}' và mở lại công việc về InProgress?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        await UiTheme.RunAsync(this, btnRollback, async () =>
        {
            await _service.RollbackReleaseAsync(r.ReleaseId);
            MessageBox.Show($"Đã Rollback '{r.VersionTag}'!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadDataAsync(_projectId);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }
}
