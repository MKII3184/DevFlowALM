using System.ComponentModel;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI.Controls;

/// <summary>TV1 — Tab 1: Quản lý Dự án (Tx 2 bảng) &amp; Product Backlog (CRUD + Lọc LINQ)</summary>
public partial class UcProjectBacklog : UserControl
{
    private readonly IProjectBacklogService? _service;
    private int _projectId;
    private int? _selectedProjectId;
    private int? _selectedTaskId;
    private bool _isBinding;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<int?, Task>? OnProjectsChangedAsync { get; set; }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<Task>? OnDataChangedAsync { get; set; }

    public UcProjectBacklog()
    {
        InitializeComponent();
        SetupControls();
    }

    [ActivatorUtilitiesConstructor]
    public UcProjectBacklog(IProjectBacklogService service)
    {
        InitializeComponent();
        _service = service;
        SetupControls();
    }

    private void SetupControls()
    {
        _isBinding = true;
        try
        {
            cboFilterStatus.Items.Add("-- Tất cả --");
            foreach (var s in Enum.GetValues<WorkItemStatus>()) cboFilterStatus.Items.Add(s);
            cboFilterStatus.SelectedIndex = 0;

            cboTaskType.DataSource = Enum.GetValues<WorkItemType>();
            cboTaskPriority.DataSource = Enum.GetValues<PriorityLevel>();
            UiTheme.EnableDoubleBuffer(dgvProjects, dgvBacklog);
        }
        finally { _isBinding = false; }
    }

    public async Task LoadDataAsync(int projectId)
    {
        _projectId = projectId;
        if (_service == null) return;

        _isBinding = true;
        try
        {
            dgvProjects.DataSource = await _service.GetProjectsAsync();
            dgvProjects.ClearSelection();
            ResetProjectForm();
        }
        finally { _isBinding = false; }

        await LoadBacklogAsync();
    }

    private async Task LoadBacklogAsync()
    {
        if (_service == null || _projectId <= 0) return;
        WorkItemStatus? status = cboFilterStatus.SelectedItem is WorkItemStatus s ? s : null;

        _isBinding = true;
        try
        {
            dgvBacklog.DataSource = await _service.GetWorkItemsAsync(_projectId, status, txtSearch.Text);
            dgvBacklog.ClearSelection();
            ResetTaskForm();
        }
        finally { _isBinding = false; }
    }

    // ==================== KHU VỰC DỰ ÁN ====================
    private void DgvProjects_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding || dgvProjects.CurrentRow?.DataBoundItem is not ProjectDto p) return;
        _selectedProjectId = p.ProjectId;
        txtPrjCode.Text = p.ProjectCode;
        txtPrjCode.ReadOnly = true;
        txtPrjName.Text = p.ProjectName;
        txtPrjClient.Text = p.ClientName;
        numPrjBudget.Value = Math.Clamp(p.TotalBudget, numPrjBudget.Minimum, numPrjBudget.Maximum);
        chkSampleTask.Enabled = false;
    }

    private void ResetProjectForm()
    {
        _selectedProjectId = null;
        txtPrjCode.ReadOnly = false;
        txtPrjCode.Clear();
        txtPrjName.Clear();
        txtPrjClient.Clear();
        numPrjBudget.Value = 100_000_000m;
        chkSampleTask.Enabled = true;
        chkSampleTask.Checked = true;
    }

    private void BtnPrjNew_Click(object? sender, EventArgs e)
    {
        dgvProjects.ClearSelection();
        ResetProjectForm();
    }

    private async void BtnPrjAdd_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        await UiTheme.RunAsync(this, btnPrjAdd, async () =>
        {
            var created = await _service.CreateProjectAsync(new Project
            {
                ProjectCode = txtPrjCode.Text,
                ProjectName = txtPrjName.Text,
                ClientName = txtPrjClient.Text,
                TotalBudget = numPrjBudget.Value
            }, chkSampleTask.Checked);

            MessageBox.Show($"Đã tạo dự án '{created.ProjectCode}'!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (OnProjectsChangedAsync != null) await OnProjectsChangedAsync(created.ProjectId);
        });
    }

    private async void BtnPrjSave_Click(object? sender, EventArgs e)
    {
        if (_service == null || !_selectedProjectId.HasValue) return;
        int id = _selectedProjectId.Value;
        await UiTheme.RunAsync(this, btnPrjSave, async () =>
        {
            await _service.UpdateProjectAsync(new Project
            {
                ProjectId = id,
                ProjectCode = txtPrjCode.Text,
                ProjectName = txtPrjName.Text,
                ClientName = txtPrjClient.Text,
                TotalBudget = numPrjBudget.Value
            });
            MessageBox.Show("Đã cập nhật dự án!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (OnProjectsChangedAsync != null) await OnProjectsChangedAsync(id);
        });
    }

    private async void BtnPrjDelete_Click(object? sender, EventArgs e)
    {
        if (_service == null || !_selectedProjectId.HasValue) return;
        if (MessageBox.Show($"Xóa dự án '{txtPrjCode.Text}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        await UiTheme.RunAsync(this, btnPrjDelete, async () =>
        {
            await _service.DeleteProjectAsync(_selectedProjectId.Value);
            if (OnProjectsChangedAsync != null) await OnProjectsChangedAsync(null);
        });
    }

    // ==================== KHU VỰC BACKLOG ====================
    private async void CboFilterStatus_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_isBinding) await LoadBacklogAsync();
    }

    private async void BtnSearch_Click(object? sender, EventArgs e) => await LoadBacklogAsync();

    private void DgvBacklog_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding || dgvBacklog.CurrentRow?.DataBoundItem is not WorkItemDto w) return;
        _selectedTaskId = w.WorkItemId;
        txtTaskKey.Text = w.ItemKey;
        txtTaskKey.ReadOnly = true;
        txtTaskTitle.Text = w.Title;
        cboTaskType.SelectedItem = w.ItemType;
        cboTaskPriority.SelectedItem = w.Priority;
        numTaskHours.Value = Math.Clamp(w.EstimatedHours, 0.5m, 200m);
    }

    private void ResetTaskForm()
    {
        _selectedTaskId = null;
        txtTaskKey.ReadOnly = false;
        txtTaskKey.Clear();
        txtTaskTitle.Clear();
        cboTaskType.SelectedItem = WorkItemType.Feature;
        cboTaskPriority.SelectedItem = PriorityLevel.Medium;
        numTaskHours.Value = 8m;
    }

    private void BtnTaskNew_Click(object? sender, EventArgs e)
    {
        dgvBacklog.ClearSelection();
        ResetTaskForm();
    }

    private async void BtnTaskAdd_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        await UiTheme.RunAsync(this, btnTaskAdd, async () =>
        {
            await _service.CreateWorkItemAsync(new WorkItem
            {
                ProjectId = _projectId,
                ItemKey = txtTaskKey.Text,
                Title = txtTaskTitle.Text,
                ItemType = (WorkItemType)cboTaskType.SelectedItem!,
                Priority = (PriorityLevel)cboTaskPriority.SelectedItem!,
                EstimatedHours = numTaskHours.Value
            });
            await LoadBacklogAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnTaskSave_Click(object? sender, EventArgs e)
    {
        if (_service == null || !_selectedTaskId.HasValue) return;
        await UiTheme.RunAsync(this, btnTaskSave, async () =>
        {
            await _service.UpdateWorkItemAsync(new WorkItem
            {
                WorkItemId = _selectedTaskId.Value,
                ProjectId = _projectId,
                ItemKey = txtTaskKey.Text,
                Title = txtTaskTitle.Text,
                ItemType = (WorkItemType)cboTaskType.SelectedItem!,
                Priority = (PriorityLevel)cboTaskPriority.SelectedItem!,
                EstimatedHours = numTaskHours.Value
            });
            await LoadBacklogAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnTaskDelete_Click(object? sender, EventArgs e)
    {
        if (_service == null || !_selectedTaskId.HasValue) return;
        if (MessageBox.Show($"Xóa công việc '{txtTaskKey.Text}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        await UiTheme.RunAsync(this, btnTaskDelete, async () =>
        {
            await _service.DeleteBacklogItemAsync(_selectedTaskId.Value);
            await LoadBacklogAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }
}
