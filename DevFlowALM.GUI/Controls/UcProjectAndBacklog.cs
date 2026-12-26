using System.ComponentModel;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI.Controls;

/// <summary>
/// PHÂN HỆ THÀNH VIÊN 1 (TV1): QUẢN TRỊ DỰ ÁN, NHÂN SỰ DEVELOPER &amp; PRODUCT BACKLOG
/// Toàn bộ control tĩnh đã nằm trong UcProjectAndBacklog.Designer.cs để kéo–thả trực tiếp trên Visual Studio.
/// Tệp này chỉ chứa binding Enum, gắn sự kiện, và gọi nghiệp vụ tầng BUS (IProjectBacklogService).
/// </summary>
public partial class UcProjectAndBacklog : UserControl
{
    private readonly IProjectBacklogService? _service;

    private int _projectId;
    private string _operatorName = "Project Manager";
    private bool _isBinding;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<int?, Task>? OnProjectsListChangedAsync { get; set; }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<Task>? OnDataChangedAsync { get; set; }

    private int? _selectedWorkItemId;
    private int? _selectedProjectId;
    private ProjectStatus _selectedProjectStatus = ProjectStatus.Active;
    private int? _selectedDevId;
    private bool _selectedDevIsActive = true;

    /// <summary>Constructor không tham số dành riêng cho Visual Studio WinForms Designer</summary>
    public UcProjectAndBacklog()
    {
        InitializeComponent();
        ConfigureRuntimeControls();
        WireEvents();
    }

    /// <summary>Constructor chính dùng tại Runtime nhận IProjectBacklogService từ DI Container</summary>
    [ActivatorUtilitiesConstructor]
    public UcProjectAndBacklog(IProjectBacklogService service)
    {
        InitializeComponent();
        _service = service;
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
        _isBinding = true;
        try
        {
            _cboFilterType.Items.Clear();
            _cboFilterType.Items.Add("-- Tất cả --");
            foreach (var val in Enum.GetValues<WorkItemType>()) _cboFilterType.Items.Add(val);
            _cboFilterType.SelectedIndex = 0;

            _cboFilterStatus.Items.Clear();
            _cboFilterStatus.Items.Add("-- Tất cả --");
            foreach (var val in Enum.GetValues<WorkItemStatus>()) _cboFilterStatus.Items.Add(val);
            _cboFilterStatus.SelectedIndex = 0;

            _cboItemType.DataSource = Enum.GetValues<WorkItemType>();
            _cboItemPriority.DataSource = Enum.GetValues<PriorityLevel>();
            _cboDevRole.DataSource = Enum.GetValues<DevRole>();

            _dtpPrjStart.Value = DateTime.Today;
            _dtpPrjEnd.Value = DateTime.Today.AddMonths(4);

            UiTheme.EnableGridDoubleBuffer(_dgvBacklog);
            UiTheme.EnableGridDoubleBuffer(_dgvProjects);
            UiTheme.EnableGridDoubleBuffer(_dgvDevelopers);
            UiTheme.AttachSafeSplitRatio(splitBacklog, 0.66, 520, 360);
            UiTheme.AttachSafeSplitRatio(splitPrjDev, 0.50, 420, 420);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void WireEvents()
    {
        _cboFilterType.SelectedIndexChanged += async (_, _) => { if (!_isBinding) await LoadBacklogAsync(); };
        _cboFilterStatus.SelectedIndexChanged += async (_, _) => { if (!_isBinding) await LoadBacklogAsync(); };
        _chkBacklogOnly.CheckedChanged += async (_, _) => { if (!_isBinding) await LoadBacklogAsync(); };
        _txtSearchKeyword.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LoadBacklogAsync();
            }
        };
        btnSearch.Click += async (_, _) => await LoadBacklogAsync();
        btnResetFilter.Click += async (_, _) =>
        {
            _isBinding = true;
            _cboFilterType.SelectedIndex = 0;
            _cboFilterStatus.SelectedIndex = 0;
            _chkBacklogOnly.Checked = false;
            _txtSearchKeyword.Clear();
            _isBinding = false;
            await LoadBacklogAsync();
        };

        _dgvBacklog.SelectionChanged += DgvBacklog_SelectionChanged;
        _dgvBacklog.CellFormatting += DgvBacklog_CellFormatting;

        btnNewItem.Click += (_, _) =>
        {
            _dgvBacklog.ClearSelection();
            ResetWorkItemEditor();
        };
        _btnAddItem.Click += BtnAddItem_Click;
        _btnUpdateItem.Click += BtnUpdateItem_Click;
        _btnDeleteItem.Click += BtnDeleteItem_Click;

        _dgvProjects.SelectionChanged += DgvProjects_SelectionChanged;
        btnPrjNew.Click += (_, _) =>
        {
            _dgvProjects.ClearSelection();
            ResetProjectEditor();
        };
        _btnCreatePrj.Click += BtnCreatePrj_Click;
        _btnUpdatePrj.Click += BtnUpdatePrj_Click;

        _dgvDevelopers.SelectionChanged += DgvDevelopers_SelectionChanged;
        btnDevNew.Click += (_, _) =>
        {
            _dgvDevelopers.ClearSelection();
            ResetDevEditor();
        };
        btnDevAdd.Click += BtnDevAdd_Click;
        btnDevSave.Click += BtnDevSave_Click;
        btnDevToggle.Click += BtnDevToggle_Click;
    }

    public async Task LoadProjectContextAsync(int projectId, string operatorName)
    {
        _projectId = projectId;
        _operatorName = operatorName;
        if (_service == null) return;
        await LoadBacklogAsync();
        await LoadProjectsAndDevelopersAsync();
    }

    private async Task LoadBacklogAsync()
    {
        if (_projectId <= 0 || _service == null) return;

        WorkItemType? typeFilter = _cboFilterType.SelectedItem is WorkItemType t ? t : null;
        WorkItemStatus? statusFilter = _cboFilterStatus.SelectedItem is WorkItemStatus s ? s : null;
        bool backlogOnly = _chkBacklogOnly.Checked;
        string? keyword = _txtSearchKeyword.Text;

        _isBinding = true;
        try
        {
            var items = await _service.GetWorkItemsAsync(_projectId, null, typeFilter, statusFilter, backlogOnly, keyword);
            _dgvBacklog.DataSource = items;
            _dgvBacklog.ClearSelection();
            ResetWorkItemEditor();
        }
        finally
        {
            _isBinding = false;
        }
    }

    private async Task LoadProjectsAndDevelopersAsync()
    {
        if (_service == null) return;
        _isBinding = true;
        try
        {
            _dgvProjects.DataSource = await _service.GetProjectsAsync();
            _dgvProjects.ClearSelection();
            ResetProjectEditor();

            _dgvDevelopers.DataSource = await _service.GetDevelopersAsync();
            _dgvDevelopers.ClearSelection();
            ResetDevEditor();
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void DgvBacklog_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding) return;
        if (_dgvBacklog.CurrentRow?.DataBoundItem is WorkItemDto dto)
        {
            _selectedWorkItemId = dto.WorkItemId;
            _txtItemKey.Text = dto.ItemKey;
            _txtItemKey.ReadOnly = true;
            _txtItemTitle.Text = dto.Title;
            _txtItemDesc.Text = dto.Description;
            _cboItemType.SelectedItem = dto.ItemType;
            _cboItemPriority.SelectedItem = dto.Priority;
            _numStoryPoints.Value = Math.Clamp(dto.StoryPoints, 1, 21);
            _numEstHours.Value = Math.Clamp(dto.EstimatedHours, 0.5m, 200m);

            _btnAddItem.Enabled = false;
            _btnUpdateItem.Enabled = dto.Status != WorkItemStatus.Released;
            _btnDeleteItem.Enabled = dto.Status == WorkItemStatus.Backlog;
        }
    }

    private void DgvBacklog_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        string colName = _dgvBacklog.Columns[e.ColumnIndex].Name;
        if (colName == "colPri" && e.Value != null)
        {
            string val = e.Value.ToString() ?? string.Empty;
            if (val == "Critical")
            {
                e.CellStyle!.ForeColor = UiTheme.DangerRed;
                e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            }
            else if (val == "High")
            {
                e.CellStyle!.ForeColor = UiTheme.WarningAmber;
                e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            }
        }
        else if (colName == "colStatus" && e.Value != null)
        {
            string val = e.Value.ToString() ?? string.Empty;
            if (val is "Done" or "Released")
            {
                e.CellStyle!.ForeColor = UiTheme.SuccessGreen;
                e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            }
            else if (val == "InProgress")
            {
                e.CellStyle!.ForeColor = UiTheme.PrimaryBlue;
            }
        }
    }

    private void ResetWorkItemEditor()
    {
        _selectedWorkItemId = null;
        _txtItemKey.ReadOnly = false;
        _txtItemKey.Clear();
        _txtItemTitle.Clear();
        _txtItemDesc.Clear();
        _cboItemType.SelectedItem = WorkItemType.Feature;
        _cboItemPriority.SelectedItem = PriorityLevel.Medium;
        _numStoryPoints.Value = 5;
        _numEstHours.Value = 8m;
        _btnAddItem.Enabled = true;
        _btnUpdateItem.Enabled = false;
        _btnDeleteItem.Enabled = false;
    }

    private async void BtnAddItem_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        await RunGuardedAsync(sender as Button, async () =>
        {
            var item = new WorkItem
            {
                ProjectId = _projectId,
                ItemKey = _txtItemKey.Text,
                Title = _txtItemTitle.Text,
                Description = _txtItemDesc.Text,
                ItemType = (WorkItemType)_cboItemType.SelectedItem!,
                Priority = (PriorityLevel)_cboItemPriority.SelectedItem!,
                StoryPoints = (int)_numStoryPoints.Value,
                EstimatedHours = _numEstHours.Value
            };

            await _service.CreateWorkItemAsync(item, _operatorName);
            MessageBox.Show($"Đã thêm hạng mục '{item.ItemKey}' vào Product Backlog!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadBacklogAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        }, restoreButtonOnSuccess: false);
    }

    private async void BtnUpdateItem_Click(object? sender, EventArgs e)
    {
        if (!_selectedWorkItemId.HasValue || _service == null) return;
        await RunGuardedAsync(sender as Button, async () =>
        {
            var item = new WorkItem
            {
                WorkItemId = _selectedWorkItemId.Value,
                ProjectId = _projectId,
                ItemKey = _txtItemKey.Text,
                Title = _txtItemTitle.Text,
                Description = _txtItemDesc.Text,
                ItemType = (WorkItemType)_cboItemType.SelectedItem!,
                Priority = (PriorityLevel)_cboItemPriority.SelectedItem!,
                StoryPoints = (int)_numStoryPoints.Value,
                EstimatedHours = _numEstHours.Value
            };

            await _service.UpdateWorkItemAsync(item);
            MessageBox.Show("Đã cập nhật hạng mục công việc!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadBacklogAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        }, restoreButtonOnSuccess: false);
    }

    private async void BtnDeleteItem_Click(object? sender, EventArgs e)
    {
        if (!_selectedWorkItemId.HasValue || _service == null) return;
        if (MessageBox.Show($"Xác nhận xóa hạng mục '{_txtItemKey.Text}' khỏi Product Backlog?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        await RunGuardedAsync(sender as Button, async () =>
        {
            await _service.DeleteBacklogItemAsync(_selectedWorkItemId.Value);
            MessageBox.Show("Đã xóa hạng mục khỏi Backlog!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadBacklogAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        }, restoreButtonOnSuccess: false);
    }

    private void DgvProjects_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding) return;
        if (_dgvProjects.CurrentRow?.DataBoundItem is ProjectSummaryDto p)
        {
            _selectedProjectId = p.ProjectId;
            _selectedProjectStatus = p.Status;
            _txtPrjCode.Text = p.ProjectCode;
            _txtPrjCode.ReadOnly = true;
            _txtPrjName.Text = p.ProjectName;
            _txtPrjClient.Text = p.ClientName;
            _numPrjBudget.Value = Math.Clamp(p.TotalBudget, _numPrjBudget.Minimum, _numPrjBudget.Maximum);
            _numPrjHours.Value = Math.Clamp(p.PlannedHours, _numPrjHours.Minimum, _numPrjHours.Maximum);
            _dtpPrjStart.Value = p.StartDate == default ? DateTime.Today : p.StartDate;
            _dtpPrjEnd.Value = p.TargetEndDate == default ? DateTime.Today.AddMonths(4) : p.TargetEndDate;

            _chkBootstrapSeed.Enabled = false;
            _btnCreatePrj.Enabled = false;
            _btnUpdatePrj.Enabled = true;
        }
    }

    private void ResetProjectEditor()
    {
        _selectedProjectId = null;
        _selectedProjectStatus = ProjectStatus.Active;
        _txtPrjCode.ReadOnly = false;
        _txtPrjCode.Clear();
        _txtPrjName.Clear();
        _txtPrjClient.Clear();
        _numPrjBudget.Value = 250000000m;
        _numPrjHours.Value = 600m;
        _dtpPrjStart.Value = DateTime.Today;
        _dtpPrjEnd.Value = DateTime.Today.AddMonths(4);
        _chkBootstrapSeed.Enabled = true;
        _chkBootstrapSeed.Checked = true;
        _btnCreatePrj.Enabled = true;
        _btnUpdatePrj.Enabled = false;
    }

    private async void BtnCreatePrj_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        await RunGuardedAsync(sender as Button, async () =>
        {
            var prj = new Project
            {
                ProjectCode = _txtPrjCode.Text,
                ProjectName = _txtPrjName.Text,
                ClientName = _txtPrjClient.Text,
                TotalBudget = _numPrjBudget.Value,
                PlannedHours = _numPrjHours.Value,
                StartDate = _dtpPrjStart.Value.Date,
                TargetEndDate = _dtpPrjEnd.Value.Date,
                Status = ProjectStatus.Active
            };

            var created = await _service.CreateProjectBootstrapAsync(prj, _chkBootstrapSeed.Checked, _operatorName);
            MessageBox.Show(
                $"Khởi tạo Dự án '{created.ProjectCode}' thành công qua Bootstrap Transaction!\n" +
                $"Đã sinh đồng bộ 3 môi trường Server (DEV / STAGING / PRODUCTION)" +
                (_chkBootstrapSeed.Checked ? " và 2 hạng mục Starter Backlog." : "."),
                "Bootstrap Transaction thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            await LoadProjectsAndDevelopersAsync();
            if (OnProjectsListChangedAsync != null) await OnProjectsListChangedAsync(created.ProjectId);
        }, restoreButtonOnSuccess: false);
    }

    private async void BtnUpdatePrj_Click(object? sender, EventArgs e)
    {
        if (!_selectedProjectId.HasValue || _service == null)
        {
            MessageBox.Show("Hãy chọn một dự án trong danh sách để chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int updatedProjectId = _selectedProjectId.Value;
        await RunGuardedAsync(sender as Button, async () =>
        {
            var prj = new Project
            {
                ProjectId = updatedProjectId,
                ProjectCode = _txtPrjCode.Text,
                ProjectName = _txtPrjName.Text,
                ClientName = _txtPrjClient.Text,
                TotalBudget = _numPrjBudget.Value,
                PlannedHours = _numPrjHours.Value,
                StartDate = _dtpPrjStart.Value.Date,
                TargetEndDate = _dtpPrjEnd.Value.Date,
                Status = _selectedProjectStatus
            };

            await _service.UpdateProjectAsync(prj);
            MessageBox.Show($"Đã cập nhật thông tin Dự án '{prj.ProjectCode}'!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            await LoadProjectsAndDevelopersAsync();
            if (OnProjectsListChangedAsync != null) await OnProjectsListChangedAsync(updatedProjectId);
        }, restoreButtonOnSuccess: false);
    }

    private void DgvDevelopers_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding) return;
        if (_dgvDevelopers.CurrentRow?.DataBoundItem is DeveloperDto d)
        {
            _selectedDevId = d.DeveloperId;
            _selectedDevIsActive = d.IsActive;
            _txtEmpCode.Text = d.EmployeeCode;
            _txtEmpCode.ReadOnly = true;
            _txtDevName.Text = d.FullName;
            _txtDevEmail.Text = d.Email;
            _cboDevRole.SelectedItem = d.RoleTitle;
            _txtDevSkills.Text = d.SkillStack;
            _numDevRate.Value = Math.Clamp(d.HourlyRate, 50000m, 5000000m);
            _numDevCap.Value = Math.Clamp(d.DefaultSprintCapacityHours, 8m, 160m);
        }
    }

    private void ResetDevEditor()
    {
        _selectedDevId = null;
        _selectedDevIsActive = true;
        _txtEmpCode.ReadOnly = false;
        _txtEmpCode.Clear();
        _txtDevName.Clear();
        _txtDevEmail.Clear();
        _txtDevSkills.Clear();
        _cboDevRole.SelectedItem = DevRole.BackendDev;
        _numDevRate.Value = 220000m;
        _numDevCap.Value = 80m;
    }

    private async void BtnDevAdd_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        await RunGuardedAsync(sender as Button, async () =>
        {
            var dev = new Developer
            {
                EmployeeCode = _txtEmpCode.Text,
                FullName = _txtDevName.Text,
                Email = _txtDevEmail.Text,
                RoleTitle = (DevRole)_cboDevRole.SelectedItem!,
                SkillStack = _txtDevSkills.Text,
                HourlyRate = _numDevRate.Value,
                DefaultSprintCapacityHours = _numDevCap.Value,
                IsActive = true
            };
            await _service.CreateDeveloperAsync(dev);
            MessageBox.Show($"Đã thêm nhân sự '{dev.FullName}'!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadProjectsAndDevelopersAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnDevSave_Click(object? sender, EventArgs e)
    {
        if (!_selectedDevId.HasValue || _service == null)
        {
            MessageBox.Show("Hãy chọn một nhân sự trong danh sách để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        await RunGuardedAsync(sender as Button, async () =>
        {
            var dev = new Developer
            {
                DeveloperId = _selectedDevId.Value,
                EmployeeCode = _txtEmpCode.Text,
                FullName = _txtDevName.Text,
                Email = _txtDevEmail.Text,
                RoleTitle = (DevRole)_cboDevRole.SelectedItem!,
                SkillStack = _txtDevSkills.Text,
                HourlyRate = _numDevRate.Value,
                DefaultSprintCapacityHours = _numDevCap.Value,
                IsActive = _selectedDevIsActive
            };
            await _service.UpdateDeveloperAsync(dev);
            MessageBox.Show("Cập nhật hồ sơ nhân sự thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadProjectsAndDevelopersAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnDevToggle_Click(object? sender, EventArgs e)
    {
        if (!_selectedDevId.HasValue || _service == null)
        {
            MessageBox.Show("Hãy chọn một nhân sự trong danh sách để đổi trạng thái!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        await RunGuardedAsync(sender as Button, async () =>
        {
            await _service.ToggleDeveloperActiveAsync(_selectedDevId.Value);
            await LoadProjectsAndDevelopersAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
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
