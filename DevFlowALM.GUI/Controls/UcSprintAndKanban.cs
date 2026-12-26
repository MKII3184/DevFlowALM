using System.ComponentModel;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI.Controls;

/// <summary>
/// PHÂN HỆ THÀNH VIÊN 2 (TV2): SPRINT PLANNING, CAPACITY GUARD, KANBAN &amp; ROLLOVER
/// Toàn bộ control tĩnh đã nằm trong UcSprintAndKanban.Designer.cs để kéo–thả trực tiếp trên Visual Studio.
/// </summary>
public partial class UcSprintAndKanban : UserControl
{
    private readonly ISprintExecutionService? _sprintService;
    private readonly IProjectBacklogService? _projectService;

    private int _projectId;
    private string _operatorName = "Scrum Master";
    private bool _isBinding;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<Task>? OnDataChangedAsync { get; set; }

    private List<WorkItemDto> _unassignedBacklog = new();

    /// <summary>Constructor không tham số phục vụ WinForms Designer</summary>
    public UcSprintAndKanban()
    {
        InitializeComponent();
        ConfigureRuntimeControls();
        WireEvents();
    }

    /// <summary>Constructor chính nhận DI Container tiêm ISprintExecutionService &amp; IProjectBacklogService</summary>
    [ActivatorUtilitiesConstructor]
    public UcSprintAndKanban(
        ISprintExecutionService sprintService,
        IProjectBacklogService projectService)
    {
        InitializeComponent();
        _sprintService = sprintService;
        _projectService = projectService;
        ConfigureRuntimeControls();
        WireEvents();
    }

    private void ConfigureRuntimeControls()
    {
        _cboNextStatus.Items.Clear();
        _cboNextStatus.Items.AddRange(new object[]
        {
            WorkItemStatus.Todo,
            WorkItemStatus.InProgress,
            WorkItemStatus.CodeReview,
            WorkItemStatus.QAVerify,
            WorkItemStatus.Done
        });
        _cboNextStatus.SelectedIndex = 1;

        UiTheme.EnableGridDoubleBuffer(_dgvCapacity);
        UiTheme.EnableGridDoubleBuffer(_dgvSprintItems);
        UiTheme.EnableGridDoubleBuffer(_dgvItemHistory);
        UiTheme.AttachSafeSplitRatio(mainSplit, 0.49, 220, 220);
        UiTheme.AttachSafeSplitRatio(topSplit, 0.53, 420, 360);
        UiTheme.AttachSafeSplitRatio(bottomSplit, 0.58, 450, 320);
    }

    private void WireEvents()
    {
        _cboSprint.SelectedIndexChanged += async (_, _) => { if (!_isBinding) await LoadSelectedSprintDetailsAsync(); };
        btnNewSprint.Click += BtnNewSprint_Click;
        _btnActivateSprint.Click += BtnActivateSprint_Click;
        _btnCloseRollover.Click += BtnCloseRollover_Click;

        _dgvCapacity.CellFormatting += DgvCapacity_CellFormatting;
        _dgvCapacity.SelectionChanged += DgvCapacity_SelectionChanged;
        btnSaveCap.Click += BtnSaveCap_Click;

        // ItemCheck xảy ra TRƯỚC khi CheckedItems cập nhật nên dùng BeginInvoke để cộng giờ chính xác
        _clbBacklogItems.ItemCheck += (_, _) => BeginInvoke(new Action(UpdateAssignPreview));
        _btnAssignToSprint.Click += BtnAssignToSprint_Click;

        btnTransition.Click += BtnTransition_Click;
        _dgvSprintItems.SelectionChanged += DgvSprintItems_SelectionChanged;
    }

    public async Task LoadProjectContextAsync(int projectId, string operatorName)
    {
        _projectId = projectId;
        _operatorName = operatorName;
        if (_projectId <= 0 || _sprintService == null) return;

        int? prevSprintId = _cboSprint.SelectedValue is int sid ? sid : null;

        _isBinding = true;
        try
        {
            var sprints = await _sprintService.GetSprintsByProjectAsync(_projectId);
            _cboSprint.DataSource = sprints;

            if (sprints.Count > 0)
            {
                var toSelect = prevSprintId.HasValue && sprints.Any(s => s.SprintId == prevSprintId.Value)
                    ? prevSprintId.Value
                    : sprints.First().SprintId;
                _cboSprint.SelectedValue = toSelect;
            }

            var rolloverOptions = new List<RolloverTargetOption>
            {
                new(null, "Trả về Product Backlog")
            };
            rolloverOptions.AddRange(sprints
                .Where(s => s.Status == SprintStatus.Planned)
                .Select(s => new RolloverTargetOption(s.SprintId, $"Chuyển sang {s.SprintCode}")));
            _cboRolloverTarget.DataSource = rolloverOptions;
        }
        finally
        {
            _isBinding = false;
        }

        await LoadSelectedSprintDetailsAsync();
    }

    private async Task LoadSelectedSprintDetailsAsync()
    {
        if (_projectId <= 0 || _projectService == null || _sprintService == null) return;

        _unassignedBacklog = await _projectService.GetWorkItemsAsync(_projectId, backlogOnly: true);
        _clbBacklogItems.Items.Clear();
        foreach (var item in _unassignedBacklog)
        {
            _clbBacklogItems.Items.Add(item, false);
        }
        _clbBacklogItems.DisplayMember = "DisplayPickLabel";

        if (_cboSprint.SelectedItem is not SprintDto sprint)
        {
            _dgvCapacity.DataSource = new List<SprintCapacityDto>();
            _dgvSprintItems.DataSource = new List<WorkItemDto>();
            _dgvItemHistory.DataSource = new List<WorkItemHistoryDto>();
            _btnActivateSprint.Enabled = false;
            _btnCloseRollover.Enabled = false;
            _btnAssignToSprint.Enabled = false;
            DgvCapacity_SelectionChanged(null, EventArgs.Empty);
            UpdateAssignPreview();
            return;
        }

        _btnActivateSprint.Enabled = sprint.Status == SprintStatus.Planned;
        _btnCloseRollover.Enabled = sprint.Status == SprintStatus.Active;
        _btnAssignToSprint.Enabled = sprint.Status != SprintStatus.Closed;

        _isBinding = true;
        try
        {
            var caps = await _sprintService.GetSprintCapacitiesAsync(sprint.SprintId);
            _dgvCapacity.DataSource = caps;

            var sprintItems = await _projectService.GetWorkItemsAsync(_projectId, sprintId: sprint.SprintId);
            _dgvSprintItems.DataSource = sprintItems;
        }
        finally
        {
            _isBinding = false;
        }

        DgvCapacity_SelectionChanged(null, EventArgs.Empty);
        UpdateAssignPreview();
        await LoadSelectedItemHistoryAsync();
    }

    private void DgvCapacity_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (_dgvCapacity.Rows[e.RowIndex].DataBoundItem is SprintCapacityDto cap)
        {
            if (cap.LoadPercentage >= 95m)
            {
                e.CellStyle!.BackColor = Color.FromArgb(254, 226, 226);
                e.CellStyle.ForeColor = UiTheme.DangerRed;
            }
            else if (cap.LoadPercentage >= 75m)
            {
                e.CellStyle!.BackColor = Color.FromArgb(254, 243, 199);
                e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
            }
        }
    }

    private void DgvCapacity_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding) return;
        if (_dgvCapacity.CurrentRow?.DataBoundItem is SprintCapacityDto cap)
        {
            _lblDevCapSummary.Text = $"{cap.DeveloperName}: Đã giao {cap.AllocatedHours:0.#}h / {cap.MaxCapacityHours:0.#}h (Còn trống {cap.RemainingHours:0.#}h — {cap.LoadPercentage:0.0}%)";
            _prgDevLoad.Value = (int)Math.Clamp(Math.Round(cap.LoadPercentage), 0, 100);
            _numEditMaxCap.Value = Math.Clamp(cap.MaxCapacityHours, 4m, 160m);
            UpdateAssignPreview();
        }
        else
        {
            _lblDevCapSummary.Text = "Chưa có dữ liệu Capacity trong Sprint này...";
            _prgDevLoad.Value = 0;
        }
    }

    private void UpdateAssignPreview()
    {
        decimal selectedHours = 0m;
        int count = 0;
        foreach (var checkedObj in _clbBacklogItems.CheckedItems)
        {
            if (checkedObj is WorkItemDto dto)
            {
                selectedHours += dto.EstimatedHours;
                count++;
            }
        }

        if (_dgvCapacity.CurrentRow?.DataBoundItem is SprintCapacityDto cap)
        {
            decimal projected = cap.AllocatedHours + selectedHours;
            bool willOverload = projected > cap.MaxCapacityHours;
            _lblAssignPreview.Text = $"Đang chọn {count} Task (+{selectedHours:0.#}h) cho {cap.DeveloperName} → Dự kiến: {projected:0.#}h / {cap.MaxCapacityHours:0.#}h"
                                     + (willOverload ? " [VƯỢT TẢI - SẼ ROLLBACK!]" : " [HỢP LỆ]");
            _lblAssignPreview.ForeColor = willOverload ? UiTheme.DangerRed : UiTheme.SuccessGreen;
        }
        else
        {
            _lblAssignPreview.Text = $"Đang chọn {count} Task (+{selectedHours:0.#}h). Hãy chọn 1 Developer ở bảng bên trái.";
            _lblAssignPreview.ForeColor = UiTheme.PrimaryBlue;
        }
    }

    private async void BtnAssignToSprint_Click(object? sender, EventArgs e)
    {
        if (_sprintService == null) return;
        if (_cboSprint.SelectedItem is not SprintDto sprint) return;
        if (_dgvCapacity.CurrentRow?.DataBoundItem is not SprintCapacityDto cap)
        {
            MessageBox.Show("Vui lòng chọn một Developer ở bảng Capacity bên trái!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var selectedIds = _clbBacklogItems.CheckedItems.OfType<WorkItemDto>().Select(w => w.WorkItemId).ToList();
        if (selectedIds.Count == 0)
        {
            MessageBox.Show("Vui lòng tick chọn ít nhất 1 hạng mục trong danh sách Product Backlog!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await RunGuardedAsync(sender as Button, async () =>
        {
            await _sprintService.AssignBacklogItemsToSprintAsync(sprint.SprintId, cap.DeveloperId, selectedIds, _operatorName);
            MessageBox.Show(
                $"Phân bổ thành công {selectedIds.Count} hạng mục vào {sprint.SprintCode} cho {cap.DeveloperName}!",
                "Commit Transaction thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            await LoadSelectedSprintDetailsAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        }, restoreButtonOnSuccess: false);
    }

    private async void BtnSaveCap_Click(object? sender, EventArgs e)
    {
        if (_sprintService == null) return;
        if (_cboSprint.SelectedItem is not SprintDto sprint) return;
        if (_dgvCapacity.CurrentRow?.DataBoundItem is not SprintCapacityDto cap) return;

        await RunGuardedAsync(sender as Button, async () =>
        {
            await _sprintService.UpsertSprintCapacityAsync(sprint.SprintId, cap.DeveloperId, _numEditMaxCap.Value);
            MessageBox.Show($"Đã cập nhật quỹ giờ Capacity của {cap.DeveloperName} thành {_numEditMaxCap.Value:0.#}h!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadSelectedSprintDetailsAsync();
        });
    }

    private async void DgvSprintItems_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding) return;
        await LoadSelectedItemHistoryAsync();
    }

    private async Task LoadSelectedItemHistoryAsync()
    {
        if (_sprintService == null) return;
        if (_dgvSprintItems.CurrentRow?.DataBoundItem is WorkItemDto dto)
        {
            _dgvItemHistory.DataSource = await _sprintService.GetWorkItemHistoriesAsync(dto.WorkItemId);
            WorkItemStatus suggested = dto.Status switch
            {
                WorkItemStatus.Todo => WorkItemStatus.InProgress,
                WorkItemStatus.InProgress => WorkItemStatus.CodeReview,
                WorkItemStatus.CodeReview => WorkItemStatus.QAVerify,
                WorkItemStatus.QAVerify => WorkItemStatus.Done,
                _ => WorkItemStatus.Done
            };
            _cboNextStatus.SelectedItem = suggested;
        }
        else
        {
            _dgvItemHistory.DataSource = new List<WorkItemHistoryDto>();
        }
    }

    private async void BtnTransition_Click(object? sender, EventArgs e)
    {
        if (_sprintService == null) return;
        if (_dgvSprintItems.CurrentRow?.DataBoundItem is not WorkItemDto dto)
        {
            MessageBox.Show("Hãy chọn 1 hạng mục trong bảng Sprint!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_cboNextStatus.SelectedItem is not WorkItemStatus nextStatus) return;

        await RunGuardedAsync(sender as Button, async () =>
        {
            await _sprintService.TransitionWorkItemStatusAsync(dto.WorkItemId, nextStatus, _operatorName, _txtTransitionNote.Text);
            _txtTransitionNote.Clear();
            await LoadSelectedSprintDetailsAsync();
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        });
    }

    private async void BtnActivateSprint_Click(object? sender, EventArgs e)
    {
        if (_sprintService == null) return;
        if (_cboSprint.SelectedItem is not SprintDto sprint) return;
        await RunGuardedAsync(sender as Button, async () =>
        {
            await _sprintService.ActivateSprintAsync(sprint.SprintId);
            MessageBox.Show($"Đã kích hoạt Sprint '{sprint.SprintCode}' sang trạng thái Active!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadProjectContextAsync(_projectId, _operatorName);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        }, restoreButtonOnSuccess: false);
    }

    private async void BtnCloseRollover_Click(object? sender, EventArgs e)
    {
        if (_sprintService == null) return;
        if (_cboSprint.SelectedItem is not SprintDto sprint) return;
        var targetOption = _cboRolloverTarget.SelectedItem as RolloverTargetOption;

        string targetDesc = targetOption?.Label ?? "Trả về Product Backlog";
        if (MessageBox.Show(
            $"Xác nhận đóng Sprint '{sprint.SprintCode}'?\nToàn bộ các hạng mục chưa đạt Done sẽ được tự động Rollover theo tùy chọn: [{targetDesc}].",
            "Xác nhận Đóng Sprint & Rollover Transaction", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        await RunGuardedAsync(sender as Button, async () =>
        {
            int rolledCount = await _sprintService.CloseSprintWithRolloverAsync(sprint.SprintId, targetOption?.SprintId, _operatorName);
            MessageBox.Show(
                $"Đã đóng thành công Sprint '{sprint.SprintCode}'!\nSố hạng mục chưa hoàn thành đã được Rollover: {rolledCount} items ({targetDesc}).",
                "Rollover Transaction hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);

            await LoadProjectContextAsync(_projectId, _operatorName);
            if (OnDataChangedAsync != null) await OnDataChangedAsync();
        }, restoreButtonOnSuccess: false);
    }

    private async void BtnNewSprint_Click(object? sender, EventArgs e)
    {
        if (_sprintService == null) return;
        using var dlg = new Form
        {
            Text = "Tạo Sprint Mới & Khởi tạo Capacity Team",
            ClientSize = new Size(460, 260),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            AutoScaleMode = AutoScaleMode.Dpi,
            Font = new Font("Segoe UI", 9.5f)
        };

        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6, Padding = new Padding(14) };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int r = 0; r < 5; r++) grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));

        var txtCode = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "VD: CLOUD-SP04" };
        var txtName = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Sprint 04 - Performance Tuning" };
        var txtGoal = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Mục tiêu chính của Sprint..." };
        var dtpStart = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today };
        var dtpEnd = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today.AddDays(14) };

        grid.Controls.Add(new Label { Text = "Mã Sprint:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        grid.Controls.Add(txtCode, 1, 0);
        grid.Controls.Add(new Label { Text = "Tên Sprint:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        grid.Controls.Add(txtName, 1, 1);
        grid.Controls.Add(new Label { Text = "Sprint Goal:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        grid.Controls.Add(txtGoal, 1, 2);
        grid.Controls.Add(new Label { Text = "Ngày bắt đầu:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
        grid.Controls.Add(dtpStart, 1, 3);
        grid.Controls.Add(new Label { Text = "Ngày kết thúc:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 4);
        grid.Controls.Add(dtpEnd, 1, 4);

        var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 6, 0, 0) };
        var btnCancel = UiTheme.CreateStyledButton("Hủy", UiTheme.MutedSlate, 90, 34);
        btnCancel.DialogResult = DialogResult.Cancel;
        var btnOk = UiTheme.CreateStyledButton("Tạo Sprint (Planned)", UiTheme.SuccessGreen, 165, 34);
        btnOk.DialogResult = DialogResult.OK;
        btnPanel.Controls.AddRange(new Control[] { btnCancel, btnOk });

        grid.Controls.Add(btnPanel, 1, 5);
        dlg.Controls.Add(grid);
        dlg.AcceptButton = btnOk;
        dlg.CancelButton = btnCancel;

        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        await RunGuardedAsync(sender as Button, async () =>
        {
            var newSprint = new Sprint
            {
                ProjectId = _projectId,
                SprintCode = txtCode.Text,
                SprintName = txtName.Text,
                SprintGoal = txtGoal.Text,
                StartDate = dtpStart.Value.Date,
                EndDate = dtpEnd.Value.Date,
                Status = SprintStatus.Planned
            };

            await _sprintService.CreateSprintWithAllocationsAsync(newSprint);
            MessageBox.Show($"Đã tạo Sprint '{newSprint.SprintCode}' và khởi tạo sẵn bảng Capacity cho đội ngũ!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadProjectContextAsync(_projectId, _operatorName);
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

    private sealed record RolloverTargetOption(int? SprintId, string Label);
}
