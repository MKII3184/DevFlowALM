using System.ComponentModel;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;
using DevFlowALM.GUI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI.Controls;

/// <summary>
/// ============================================================================
/// PHÂN HỆ THÀNH VIÊN 2 (TV2): SPRINT PLANNING, CAPACITY GUARD, KANBAN &amp; ROLLOVER
/// ============================================================================
/// Kiến trúc 3 tầng (Three-Layer) + Dependency Injection:
///   - Tiêm 2 Service tầng BUS qua Constructor Injection: ISprintExecutionService &amp; IProjectBacklogService.
///   - Không truy cập trực tiếp DAL hay EF Core từ tầng GUI.
///   - Gồm 4 nghiệp vụ trọng tâm:
///       1) Tạo Sprint mới (sinh sẵn bảng SprintAllocations cho các Dev Active) &amp; Kích hoạt Sprint (BR-06).
///       2) Phân bổ lô Product Backlog vào Sprint kèm Chốt chặn Chống quá tải Capacity Guard 100%
///          (Transaction #2 — BR-05: vượt tải lập tức Rollback toàn bộ lô).
///       3) Điều phối Kanban theo Máy trạng thái tuyến tính (State Machine BR-07) + Bảng Audit Trail.
///       4) Đóng Sprint &amp; Rollover tự động các hạng mục chưa Done (Transaction #3).
/// </summary>
public partial class UcSprintAndKanban : UserControl
{
    // 2 Interface tầng BUS được DI Container tự động tiêm vào lúc runtime
    private readonly ISprintExecutionService? _sprintService;
    private readonly IProjectBacklogService? _projectService;

    private int _projectId;
    private string _operatorName = "Scrum Master";

    // Cờ chống kích hoạt sự kiện lặp (SelectedIndexChanged / SelectionChanged) trong lúc đang nạp DataSource
    private bool _isBinding;

    // Callback báo ngược lên MainForm để đồng bộ lại Dashboard và các phân hệ khác khi có dữ liệu mới
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<Task>? OnDataChangedAsync { get; set; }

    // ---------------- Thanh điều khiển Sprint trên cùng ----------------
    private ComboBox _cboSprint = null!;
    private ComboBox _cboRolloverTarget = null!;
    private Button _btnActivateSprint = null!;
    private Button _btnCloseRollover = null!;

    // ---------------- Khu vực 1 (Trên-Trái): Quỹ giờ Capacity từng Developer ----------------
    private DataGridView _dgvCapacity = null!;
    private ProgressBar _prgDevLoad = null!;
    private Label _lblDevCapSummary = null!;
    private NumericUpDown _numEditMaxCap = null!;

    // ---------------- Khu vực 2 (Trên-Phải): Chọn nhiều Backlog để gán vào Sprint ----------------
    private CheckedListBox _clbBacklogItems = null!;
    private Label _lblAssignPreview = null!;
    private Button _btnAssignToSprint = null!;

    // ---------------- Khu vực 3 & 4 (Dưới): Bảng Kanban Sprint & Nhật ký Audit Trail ----------------
    private DataGridView _dgvSprintItems = null!;
    private ComboBox _cboNextStatus = null!;
    private TextBox _txtTransitionNote = null!;
    private DataGridView _dgvItemHistory = null!;

    private List<WorkItemDto> _unassignedBacklog = new();

    /// <summary>Constructor không tham số phục vụ WinForms Designer</summary>
    public UcSprintAndKanban()
    {
        InitializeComponent();
        BuildLayout();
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
        BuildLayout();
    }

    /// <summary>
    /// Xây dựng giao diện 4 khu vực bằng 3 SplitContainer lồng nhau an toàn (UiTheme.CreateSafeSplit):
    ///   - Dải Top: Chọn Sprint, Tạo Sprint, Kích hoạt, Chọn Đích Rollover, Đóng Sprint &amp; Rollover
    ///   - Nửa trên (49%): Trái = Capacity Grid + ProgressBar | Phải = CheckedListBox Backlog (Transaction #2)
    ///   - Nửa dưới (51%): Trái = Kanban State Machine | Phải = Audit Trail History
    /// </summary>
    private void BuildLayout()
    {
        SuspendLayout();
        Padding = new Padding(8);

        // ---------------- THANH ĐIỀU KHIỂN SPRINT TRÊN CÙNG ----------------
        var pnlTop = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(8, 7, 8, 4),
            WrapContents = false
        };

        pnlTop.Controls.Add(new Label { Text = "Sprint:", AutoSize = true, Margin = new Padding(2, 7, 4, 0), Font = new Font("Segoe UI", 9.2f, FontStyle.Bold) });
        _cboSprint = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 250,
            Font = new Font("Segoe UI", 9f),
            DisplayMember = "DisplayLabel", // Hiển thị chuỗi ghép: "[CLOUD-SP02] Sprint 02 (Active)"
            ValueMember = "SprintId"
        };
        _cboSprint.SelectedIndexChanged += async (_, _) => { if (!_isBinding) await LoadSelectedSprintDetailsAsync(); };
        pnlTop.Controls.Add(_cboSprint);

        var btnNewSprint = UiTheme.CreateStyledButton("+ Tạo Sprint mới", UiTheme.PrimaryBlue, 146, 30);
        btnNewSprint.Margin = new Padding(6, 1, 4, 0);
        btnNewSprint.Click += BtnNewSprint_Click;
        pnlTop.Controls.Add(btnNewSprint);

        _btnActivateSprint = UiTheme.CreateStyledButton("Kích hoạt", UiTheme.SuccessGreen, 94, 30);
        _btnActivateSprint.Margin = new Padding(2, 1, 10, 0);
        _btnActivateSprint.Click += BtnActivateSprint_Click;
        pnlTop.Controls.Add(_btnActivateSprint);

        pnlTop.Controls.Add(new Label { Text = "Đích Rollover:", AutoSize = true, Margin = new Padding(4, 7, 4, 0), Font = new Font("Segoe UI", 9f, FontStyle.Bold) });
        _cboRolloverTarget = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 185,
            Font = new Font("Segoe UI", 9f),
            DisplayMember = "Label",
            ValueMember = "SprintId"
        };
        pnlTop.Controls.Add(_cboRolloverTarget);

        // Dùng "&&" trong Button.Text để hiển thị đúng ký tự '&' trên WinForms
        _btnCloseRollover = UiTheme.CreateStyledButton("Đóng Sprint && Rollover", UiTheme.WarningAmber, 192, 30);
        _btnCloseRollover.Margin = new Padding(6, 1, 4, 0);
        _btnCloseRollover.Click += BtnCloseRollover_Click;
        pnlTop.Controls.Add(_btnCloseRollover);

        // ---------------- CHIA DỌC NỬA TRÊN (49%) & NỬA DƯỚI (51%) ----------------
        var mainSplit = UiTheme.CreateSafeSplit(Orientation.Horizontal, 0.49, 220, 220);
        mainSplit.Margin = new Padding(0, 6, 0, 0);

        // ---------------- NỬA TRÊN: CAPACITY (TRÁI) & BACKLOG ASSIGNMENT (PHẢI) ----------------
        var topSplit = UiTheme.CreateSafeSplit(Orientation.Vertical, 0.53, 420, 360);

        // Trái-Trên: Lưới Capacity + Thanh ProgressBar mức tải + Chỉnh Max Capacity
        var grpCap = new GroupBox
        {
            Text = "Quỹ giờ Capacity từng Developer trong Sprint (Chọn Dev để gán Task)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(6)
        };

        _dgvCapacity = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleGrid(_dgvCapacity);
        _dgvCapacity.Columns.AddRange(
            UiTheme.CreateColumn("colEmp", "Mã NV", "EmployeeCode", 72, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colDevName", "Developer", "DeveloperName", 145, DataGridViewAutoSizeColumnMode.Fill, minWidth: 120),
            UiTheme.CreateColumn("colRole", "Vai trò", "RoleText", 92, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colMax", "Tối đa (h)", "MaxCapacityHours", 78, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.#"),
            UiTheme.CreateColumn("colAlloc", "Đã giao (h)", "AllocatedHours", 82, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.#"),
            UiTheme.CreateColumn("colRem", "Còn trống (h)", "RemainingHours", 92, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.#"),
            UiTheme.CreateColumn("colLoad", "% Tải", "LoadPercentage", 66, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.0'%'")
        );
        // CellFormatting cảnh báo màu Vàng (>=75%) / Đỏ (>=95%); SelectionChanged cập nhật ProgressBar & Preview
        _dgvCapacity.CellFormatting += DgvCapacity_CellFormatting;
        _dgvCapacity.SelectionChanged += DgvCapacity_SelectionChanged;

        var pnlCapBottom = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 76,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(2, 4, 2, 2)
        };
        pnlCapBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlCapBottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        pnlCapBottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
        pnlCapBottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));

        _lblDevCapSummary = new Label
        {
            Text = "Chọn 1 Developer để xem mức tải...",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
            ForeColor = UiTheme.NavyHeader,
            UseMnemonic = false
        };
        _prgDevLoad = new ProgressBar { Dock = DockStyle.Fill, Minimum = 0, Maximum = 100, Margin = new Padding(0, 2, 0, 2) };

        var pnlCapEdit = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
        pnlCapEdit.Controls.Add(new Label { Text = "Điều chỉnh Max Capacity (h):", AutoSize = true, Margin = new Padding(0, 5, 4, 0), Font = new Font("Segoe UI", 8.5f) });
        _numEditMaxCap = new NumericUpDown { Width = 75, Minimum = 4m, Maximum = 160m, DecimalPlaces = 1, Value = 80m, Font = new Font("Segoe UI", 8.8f) };
        var btnSaveCap = UiTheme.CreateStyledButton("Cập nhật quỹ giờ", UiTheme.IndigoAccent, 154, 26);
        btnSaveCap.Margin = new Padding(6, 1, 0, 0);
        btnSaveCap.Click += BtnSaveCap_Click;
        pnlCapEdit.Controls.AddRange(new Control[] { _numEditMaxCap, btnSaveCap });

        pnlCapBottom.Controls.Add(_lblDevCapSummary, 0, 0);
        pnlCapBottom.Controls.Add(_prgDevLoad, 0, 1);
        pnlCapBottom.Controls.Add(pnlCapEdit, 0, 2);

        grpCap.Controls.Add(_dgvCapacity);
        grpCap.Controls.Add(pnlCapBottom);

        // Phải-Trên: CheckedListBox chọn nhiều hạng mục Backlog để phân bổ hàng loạt (Transaction #2)
        var grpAssign = new GroupBox
        {
            Text = "Phân bổ Product Backlog vào Sprint (Transaction #2 — Chốt chặn Capacity Guard BR-05)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(8)
        };

        _clbBacklogItems = new CheckedListBox
        {
            Dock = DockStyle.Fill,
            CheckOnClick = true, // Click 1 lần tick ngay lập tức (thay vì phải click 2 lần như mặc định)
            Font = new Font("Segoe UI", 9.2f),
            BorderStyle = BorderStyle.FixedSingle
        };
        // Lưu ý quan trọng WinForms (hay hỏi vấn đáp):
        // Sự kiện ItemCheck bắn TRƯỚC khi trạng thái CheckedItems được cập nhật xong!
        // Do đó phải dùng BeginInvoke(...) để đẩy UpdateAssignPreview() chạy ngay sau khi UI cập nhật xong CheckedItems.
        _clbBacklogItems.ItemCheck += (_, _) => BeginInvoke(new Action(UpdateAssignPreview));

        var pnlAssignFoot = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 72,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(0, 6, 0, 0)
        };
        pnlAssignFoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlAssignFoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        pnlAssignFoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));

        _lblAssignPreview = new Label
        {
            Text = "Tick chọn các hạng mục Backlog bên trên rồi bấm Phân bổ cho Developer đang chọn.",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
            ForeColor = UiTheme.PrimaryBlue,
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false
        };

        _btnAssignToSprint = UiTheme.CreateStyledButton("Phân bổ vào Sprint (Kiểm tra Capacity Guard)", UiTheme.PrimaryBlue);
        _btnAssignToSprint.Dock = DockStyle.Fill;
        _btnAssignToSprint.Click += BtnAssignToSprint_Click;

        pnlAssignFoot.Controls.Add(_lblAssignPreview, 0, 0);
        pnlAssignFoot.Controls.Add(_btnAssignToSprint, 0, 1);

        grpAssign.Controls.Add(_clbBacklogItems);
        grpAssign.Controls.Add(pnlAssignFoot);

        topSplit.Panel1.Controls.Add(grpCap);
        topSplit.Panel2.Controls.Add(grpAssign);

        // ---------------- NỬA DƯỚI: KANBAN STATE MACHINE (TRÁI) & AUDIT TRAIL (PHẢI) ----------------
        var bottomSplit = UiTheme.CreateSafeSplit(Orientation.Vertical, 0.58, 450, 320);

        var grpKanban = new GroupBox
        {
            Text = "Công việc trong Sprint && Điều phối Tiến độ Kanban (State Machine BR-07)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(6)
        };

        var pnlTransition = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 40,
            Padding = new Padding(2, 4, 2, 2),
            WrapContents = false
        };
        pnlTransition.Controls.Add(new Label { Text = "Chuyển sang:", AutoSize = true, Margin = new Padding(2, 6, 4, 0), Font = new Font("Segoe UI", 9f, FontStyle.Bold) });
        _cboNextStatus = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 118,
            Font = new Font("Segoe UI", 9f)
        };
        _cboNextStatus.Items.AddRange(new object[]
        {
            WorkItemStatus.Todo,
            WorkItemStatus.InProgress,
            WorkItemStatus.CodeReview,
            WorkItemStatus.QAVerify,
            WorkItemStatus.Done
        });
        _cboNextStatus.SelectedIndex = 1;

        _txtTransitionNote = new TextBox
        {
            Width = 220,
            Font = new Font("Segoe UI", 9f),
            PlaceholderText = "Ghi chú chuyển trạng thái (PR#, QA note...)"
        };

        var btnTransition = UiTheme.CreateStyledButton("Chuyển trạng thái", UiTheme.IndigoAccent, 162, 28);
        btnTransition.Click += BtnTransition_Click;

        pnlTransition.Controls.AddRange(new Control[] { _cboNextStatus, _txtTransitionNote, btnTransition });

        _dgvSprintItems = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleGrid(_dgvSprintItems);
        _dgvSprintItems.Columns.AddRange(
            UiTheme.CreateColumn("colKey", "Mã Task", "ItemKey", 80, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colTitle", "Tiêu đề công việc", "Title", 200, DataGridViewAutoSizeColumnMode.Fill, minWidth: 160),
            UiTheme.CreateColumn("colType", "Loại", "TypeText", 72, DataGridViewAutoSizeColumnMode.AllCells),
            UiTheme.CreateColumn("colDev", "Assignee", "AssigneeName", 115, DataGridViewAutoSizeColumnMode.None),
            UiTheme.CreateColumn("colEst", "Ước (h)", "EstimatedHours", 64, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.#"),
            UiTheme.CreateColumn("colAct", "Thực (h)", "ActualHours", 64, DataGridViewAutoSizeColumnMode.AllCells, align: DataGridViewContentAlignment.MiddleRight, format: "0.#"),
            UiTheme.CreateColumn("colSt", "Trạng thái", "StatusText", 90, DataGridViewAutoSizeColumnMode.AllCells)
        );
        // Chọn 1 Task trong Sprint -> tự động tải lịch sử chuyển trạng thái Audit Trail ở bảng bên phải
        _dgvSprintItems.SelectionChanged += DgvSprintItems_SelectionChanged;

        grpKanban.Controls.Add(_dgvSprintItems);
        grpKanban.Controls.Add(pnlTransition);

        var grpHistory = new GroupBox
        {
            Text = "Lịch sử Chuyển trạng thái (Audit Trail)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.White,
            Padding = new Padding(6)
        };
        _dgvItemHistory = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleGrid(_dgvItemHistory);
        _dgvItemHistory.Columns.AddRange(
            UiTheme.CreateColumn("colAt", "Thời gian", "ChangedAt", 104, format: "dd/MM HH:mm"),
            UiTheme.CreateColumn("colTrans", "Chuyển đổi", "TransitionText", 132),
            UiTheme.CreateColumn("colBy", "Người thực hiện", "ChangedBy", 112),
            UiTheme.CreateColumn("colNote", "Ghi chú", "Note", 140, DataGridViewAutoSizeColumnMode.Fill, minWidth: 140)
        );
        grpHistory.Controls.Add(_dgvItemHistory);

        bottomSplit.Panel1.Controls.Add(grpKanban);
        bottomSplit.Panel2.Controls.Add(grpHistory);

        mainSplit.Panel1.Controls.Add(topSplit);
        mainSplit.Panel2.Controls.Add(bottomSplit);

        Controls.Add(mainSplit);
        Controls.Add(pnlTop);
        ResumeLayout(true);
    }

    /// <summary>Tải danh sách Sprint &amp; các tùy chọn Đích Rollover của Dự án hiện tại</summary>
    public async Task LoadProjectContextAsync(int projectId, string operatorName)
    {
        _projectId = projectId;
        _operatorName = operatorName;
        if (_projectId <= 0 || _sprintService == null) return;

        // Ghi nhớ Sprint đang chọn để sau khi reload vẫn giữ nguyên vị trí nhìn của người dùng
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

            // Tạo danh sách đích Rollover: mặc định trả về Product Backlog (null) hoặc chuyển sang các Sprint Planned khác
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

    /// <summary>Tải đồng bộ 3 vùng dữ liệu theo Sprint đang chọn: Backlog chưa gán, Capacity Team &amp; Kanban Items</summary>
    private async Task LoadSelectedSprintDetailsAsync()
    {
        if (_projectId <= 0 || _projectService == null || _sprintService == null) return;

        // Nạp danh sách Product Backlog chưa thuộc Sprint nào vào CheckedListBox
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

        // Bật/tắt các nút hành động đúng vòng đời Sprint (Planned -> Active -> Closed)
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

    /// <summary>
    /// Sự kiện CellFormatting của lưới Capacity:
    /// Tô màu cảnh báo trực quan mức tải của Developer: >= 95% (Đỏ nhạt - nguy cơ quá tải), >= 75% (Vàng hổ phách).
    /// </summary>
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

    /// <summary>
    /// Sự kiện SelectionChanged của lưới Capacity:
    /// Cập nhật dòng tóm tắt, thanh ProgressBar (dùng Math.Clamp 0..100 tránh lỗi vượt biên), và ô chỉnh Max Capacity.
    /// </summary>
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

    /// <summary>
    /// Tính trước tổng giờ dự kiến khi người dùng tick các Task trong CheckedListBox
    /// và cảnh báo đỏ ngay trên UI nếu vượt quá MaxCapacityHours (BR-05).
    /// Lưu ý: Đây chỉ là cảnh báo hỗ trợ UX; chốt chặn ACID thật sự nằm ở Transaction tầng BUS!
    /// </summary>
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

    /// <summary>
    /// Xử lý nút "Phân bổ vào Sprint" (Transaction #2 — Capacity Guard BR-05):
    /// Gọi BUS duyệt từng WorkItem trong Transaction; nếu tổng giờ vượt 100% quỹ giờ thì Rollback nguyên lô.
    /// </summary>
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

    /// <summary>Xử lý nút "Cập nhật quỹ giờ" — điều chỉnh MaxCapacityHours cho Developer trong Sprint hiện tại</summary>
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

    /// <summary>Sự kiện SelectionChanged của lưới Kanban: nạp lịch sử Audit Trail tương ứng của Task đang chọn</summary>
    private async void DgvSprintItems_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding) return;
        await LoadSelectedItemHistoryAsync();
    }

    /// <summary>Tải bảng lịch sử chuyển trạng thái và tự động gợi ý bước trạng thái kế tiếp hợp lệ trong ComboBox</summary>
    private async Task LoadSelectedItemHistoryAsync()
    {
        if (_sprintService == null) return;
        if (_dgvSprintItems.CurrentRow?.DataBoundItem is WorkItemDto dto)
        {
            _dgvItemHistory.DataSource = await _sprintService.GetWorkItemHistoriesAsync(dto.WorkItemId);
            // Gợi ý sẵn bước tiếp theo đúng quy trình Kanban: Todo -> InProgress -> CodeReview -> QAVerify -> Done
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

    /// <summary>Xử lý nút "Chuyển trạng thái" — kiểm tra luật chuyển bước State Machine BR-07 &amp; ghi Audit Trail</summary>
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

    /// <summary>Xử lý nút "Kích hoạt" — chuyển Sprint Planned sang Active (BR-06: mỗi dự án chỉ có 1 Sprint Active)</summary>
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

    /// <summary>
    /// Xử lý nút "Đóng Sprint &amp; Rollover" (Transaction #3):
    /// Đóng Sprint hiện tại, đồng thời tự động đẩy toàn bộ Task chưa Done sang Sprint đích hoặc trả về Product Backlog
    /// và cập nhật lại bảng SprintAllocations + ghi Audit Trail trong cùng 1 giao dịch ACID.
    /// </summary>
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

    /// <summary>
    /// Xử lý nút "+ Tạo Sprint mới":
    /// Mở hộp thoại Modal (ShowDialog) thu thập thông tin Sprint; thiết lập AcceptButton (phím Enter) &amp; CancelButton (phím Esc),
    /// sau đó gọi BUS tạo Sprint kèm sinh tự động bảng SprintAllocations cho toàn bộ Developer Active.
    /// </summary>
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
        dlg.AcceptButton = btnOk;     // Bấm Enter tự xác nhận tạo Sprint
        dlg.CancelButton = btnCancel; // Bấm Esc tự đóng hộp thoại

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

    /// <summary>
    /// Hàm bọc bảo vệ tác vụ bất đồng bộ: khóa nút tránh bấm đúp, hiển thị lỗi nghiệp vụ từ BUS,
    /// và bảo toàn trạng thái Enabled mới nhất khi tác vụ reload tự điều khiển nút.
    /// </summary>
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
