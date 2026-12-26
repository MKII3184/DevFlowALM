using System.ComponentModel;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI.Controls;

/// <summary>TV3 — Tab 3: Giao việc (Capacity Guard), Đổi trạng thái Kanban &amp; Chấm công trừ Ngân sách</summary>
public partial class UcTaskBoard : UserControl
{
    private readonly ITaskBoardService? _taskService;
    private readonly ISprintTeamService? _teamService;
    private int _projectId;
    private bool _isBinding;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<Task>? OnDataChangedAsync { get; set; }

    public UcTaskBoard()
    {
        InitializeComponent();
        SetupControls();
    }

    [ActivatorUtilitiesConstructor]
    public UcTaskBoard(ITaskBoardService taskService, ISprintTeamService teamService)
    {
        InitializeComponent();
        _taskService = taskService;
        _teamService = teamService;
        SetupControls();
    }

    private void SetupControls()
    {
        cboStatus.Items.AddRange(new object[] { WorkItemStatus.Todo, WorkItemStatus.InProgress, WorkItemStatus.Done });
        cboStatus.SelectedIndex = 1;
        dtpWorkDate.Value = DateTime.Today;
        UiTheme.EnableDoubleBuffer(dgvTasks, dgvLogs);
    }

    public async Task LoadDataAsync(int projectId)
    {
        _projectId = projectId;
        if (_taskService == null || _teamService == null || _projectId <= 0) return;

        int? prevSprint = cboSprint.SelectedValue is int sid ? sid : null;
        _isBinding = true;
        try
        {
            var sprints = await _teamService.GetSprintsByProjectAsync(_projectId);
            cboSprint.DataSource = sprints;
            if (sprints.Count > 0)
            {
                cboSprint.SelectedValue = prevSprint.HasValue && sprints.Any(s => s.SprintId == prevSprint.Value)
                    ? prevSprint.Value
                    : sprints.First().SprintId;
            }

            var devs = await _teamService.GetDevelopersAsync(_projectId, activeOnly: true);
            cboDev.DataSource = devs;

            dgvLogs.DataSource = await _taskService.GetWorkLogsAsync(_projectId);
        }
        finally { _isBinding = false; }

        await LoadSprintDetailsAsync();
        UpdateCostPreview();
    }

    private async Task LoadSprintDetailsAsync()
    {
        if (_taskService == null || _projectId <= 0) return;

        var backlog = await _taskService.GetBacklogItemsAsync(_projectId);
        clbBacklog.Items.Clear();
        foreach (var b in backlog) clbBacklog.Items.Add(b, false);
        clbBacklog.DisplayMember = "PickLabel";

        if (cboSprint.SelectedItem is SprintDto sp)
            dgvTasks.DataSource = await _taskService.GetSprintTasksAsync(sp.SprintId);
        else
            dgvTasks.DataSource = new List<WorkItemDto>();
    }

    private async void CboSprint_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_isBinding) await LoadSprintDetailsAsync();
    }

    private void CboDev_SelectedIndexChanged(object? sender, EventArgs e) => UpdateCostPreview();
    private void NumHours_ValueChanged(object? sender, EventArgs e) => UpdateCostPreview();

    private void UpdateCostPreview()
    {
        if (cboDev.SelectedItem is DeveloperDto d)
            lblCostPreview.Text = $"Dự kiến: {numHours.Value * d.HourlyRate:N0} VNĐ";
        else
            lblCostPreview.Text = "Dự kiến: 0 VNĐ";
    }

    private async void BtnAssign_Click(object? sender, EventArgs e)
    {
        if (_taskService == null) return;
        if (cboSprint.SelectedItem is not SprintDto sp) return;
        if (cboDev.SelectedItem is not DeveloperDto dev) return;
        var ids = clbBacklog.CheckedItems.OfType<WorkItemDto>().Select(w => w.WorkItemId).ToList();

        await UiTheme.RunAsync(this, btnAssign, async () =>
        {
            await _taskService.AssignTasksToSprintAsync(sp.SprintId, dev.DeveloperId, ids);
            MessageBox.Show($"Đã giao {ids.Count} việc vào {sp.SprintCode} cho {dev.FullName}!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadDataAsync(_projectId);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnChangeStatus_Click(object? sender, EventArgs e)
    {
        if (_taskService == null) return;
        if (dgvTasks.CurrentRow?.DataBoundItem is not WorkItemDto w) return;
        if (cboStatus.SelectedItem is not WorkItemStatus st) return;

        await UiTheme.RunAsync(this, btnChangeStatus, async () =>
        {
            await _taskService.ChangeTaskStatusAsync(w.WorkItemId, st);
            await LoadSprintDetailsAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnLogWork_Click(object? sender, EventArgs e)
    {
        if (_taskService == null) return;
        if (dgvTasks.CurrentRow?.DataBoundItem is not WorkItemDto w)
        {
            MessageBox.Show("Hãy chọn 1 công việc trong bảng giữa để chấm công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (cboDev.SelectedItem is not DeveloperDto dev) return;

        await UiTheme.RunAsync(this, btnLogWork, async () =>
        {
            var created = await _taskService.LogWorkAsync(w.WorkItemId, dev.DeveloperId, dtpWorkDate.Value.Date, numHours.Value, txtNote.Text);
            MessageBox.Show($"Đã ghi {created.HoursSpent:0.#}h (-{created.CostAmount:N0} VNĐ) cho [{created.ItemKey}]!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtNote.Clear();
            await LoadDataAsync(_projectId);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }
}
