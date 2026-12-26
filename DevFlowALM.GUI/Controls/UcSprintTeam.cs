using System.ComponentModel;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI.Controls;

/// <summary>TV2 — Tab 2: Quản lý Nhân sự Developer &amp; Chu kỳ Sprint (Rollback Transaction 2 bảng)</summary>
public partial class UcSprintTeam : UserControl
{
    private readonly ISprintTeamService? _service;
    private int _projectId;
    private int? _selectedDevId;
    private bool _selectedDevActive = true;
    private int? _selectedSprintId;
    private bool _isBinding;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<Task>? OnDataChangedAsync { get; set; }

    public UcSprintTeam()
    {
        InitializeComponent();
        SetupControls();
    }

    [ActivatorUtilitiesConstructor]
    public UcSprintTeam(ISprintTeamService service)
    {
        InitializeComponent();
        _service = service;
        SetupControls();
    }

    private void SetupControls()
    {
        cboDevRole.DataSource = Enum.GetValues<DevRole>();
        dtpStart.Value = DateTime.Today;
        dtpEnd.Value = DateTime.Today.AddDays(14);
        UiTheme.EnableDoubleBuffer(dgvDevs, dgvSprints);
    }

    public async Task LoadDataAsync(int projectId)
    {
        _projectId = projectId;
        if (_service == null || _projectId <= 0) return;

        _isBinding = true;
        try
        {
            dgvDevs.DataSource = await _service.GetDevelopersAsync(_projectId);
            dgvDevs.ClearSelection();
            ResetDevForm();

            dgvSprints.DataSource = await _service.GetSprintsByProjectAsync(_projectId);
            dgvSprints.ClearSelection();
            _selectedSprintId = null;
        }
        finally { _isBinding = false; }
    }

    // ==================== NHÂN SỰ DEVELOPER ====================
    private void DgvDevs_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding || dgvDevs.CurrentRow?.DataBoundItem is not DeveloperDto d) return;
        _selectedDevId = d.DeveloperId;
        _selectedDevActive = d.IsActive;
        txtEmpCode.Text = d.EmployeeCode;
        txtEmpCode.ReadOnly = true;
        txtDevName.Text = d.FullName;
        cboDevRole.SelectedItem = d.RoleTitle;
        numRate.Value = Math.Clamp(d.HourlyRate, numRate.Minimum, numRate.Maximum);
        numCap.Value = Math.Clamp(d.CapacityHours, numCap.Minimum, numCap.Maximum);
    }

    private void ResetDevForm()
    {
        _selectedDevId = null;
        _selectedDevActive = true;
        txtEmpCode.ReadOnly = false;
        txtEmpCode.Clear();
        txtDevName.Clear();
        cboDevRole.SelectedItem = DevRole.BackendDev;
        numRate.Value = 250000m;
        numCap.Value = 40m;
    }

    private void BtnDevNew_Click(object? sender, EventArgs e)
    {
        dgvDevs.ClearSelection();
        ResetDevForm();
    }

    private async void BtnDevAdd_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        await UiTheme.RunAsync(this, btnDevAdd, async () =>
        {
            await _service.CreateDeveloperAsync(new Developer
            {
                EmployeeCode = txtEmpCode.Text,
                FullName = txtDevName.Text,
                RoleTitle = (DevRole)cboDevRole.SelectedItem!,
                HourlyRate = numRate.Value,
                CapacityHours = numCap.Value
            });
            await LoadDataAsync(_projectId);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnDevSave_Click(object? sender, EventArgs e)
    {
        if (_service == null || !_selectedDevId.HasValue) return;
        await UiTheme.RunAsync(this, btnDevSave, async () =>
        {
            await _service.UpdateDeveloperAsync(new Developer
            {
                DeveloperId = _selectedDevId.Value,
                EmployeeCode = txtEmpCode.Text,
                FullName = txtDevName.Text,
                RoleTitle = (DevRole)cboDevRole.SelectedItem!,
                HourlyRate = numRate.Value,
                CapacityHours = numCap.Value,
                IsActive = _selectedDevActive
            });
            await LoadDataAsync(_projectId);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnDevToggle_Click(object? sender, EventArgs e)
    {
        if (_service == null || !_selectedDevId.HasValue) return;
        await UiTheme.RunAsync(this, btnDevToggle, async () =>
        {
            await _service.ToggleDeveloperActiveAsync(_selectedDevId.Value);
            await LoadDataAsync(_projectId);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    // ==================== CHU KỲ SPRINT ====================
    private void DgvSprints_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding || dgvSprints.CurrentRow?.DataBoundItem is not SprintDto s) return;
        _selectedSprintId = s.SprintId;
    }

    private async void BtnSprintAdd_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        await UiTheme.RunAsync(this, btnSprintAdd, async () =>
        {
            await _service.CreateSprintAsync(new Sprint
            {
                ProjectId = _projectId,
                SprintCode = txtSprintCode.Text,
                SprintName = txtSprintName.Text,
                StartDate = dtpStart.Value.Date,
                EndDate = dtpEnd.Value.Date
            });
            txtSprintCode.Clear();
            txtSprintName.Clear();
            await LoadDataAsync(_projectId);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnSprintActivate_Click(object? sender, EventArgs e)
    {
        if (_service == null || !_selectedSprintId.HasValue) return;
        await UiTheme.RunAsync(this, btnSprintActivate, async () =>
        {
            await _service.ActivateSprintAsync(_selectedSprintId.Value);
            await LoadDataAsync(_projectId);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnSprintClose_Click(object? sender, EventArgs e)
    {
        if (_service == null || !_selectedSprintId.HasValue) return;
        if (MessageBox.Show("Đóng Sprint này và tự động trả các việc chưa Done về Backlog?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        await UiTheme.RunAsync(this, btnSprintClose, async () =>
        {
            int rolled = await _service.CloseSprintAndRolloverAsync(_selectedSprintId.Value);
            MessageBox.Show($"Đã đóng Sprint! Số việc chưa xong trả về Backlog: {rolled}.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadDataAsync(_projectId);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }
}
