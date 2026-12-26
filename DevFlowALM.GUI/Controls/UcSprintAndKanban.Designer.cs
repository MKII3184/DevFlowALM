namespace DevFlowALM.GUI.Controls;

/// <summary>
/// Tệp Designer chuẩn Visual Studio WinForms của Phân hệ Thành viên 2 (UcSprintAndKanban).
/// Toàn bộ control tĩnh đều nằm trong InitializeComponent() để kéo–thả trực tiếp ở chế độ [Design].
/// </summary>
partial class UcSprintAndKanban
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent()
    {
        DataGridViewCellStyle capHeaderStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle capDefaultStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle capAltStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle itemHeaderStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle itemDefaultStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle itemAltStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle histHeaderStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle histDefaultStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle histAltStyle = new DataGridViewCellStyle();

        pnlTop = new FlowLayoutPanel();
        lblSprint = new Label();
        _cboSprint = new ComboBox();
        btnNewSprint = new Button();
        _btnActivateSprint = new Button();
        lblRolloverTarget = new Label();
        _cboRolloverTarget = new ComboBox();
        _btnCloseRollover = new Button();
        mainSplit = new SplitContainer();
        topSplit = new SplitContainer();
        grpCap = new GroupBox();
        _dgvCapacity = new DataGridView();
        colEmp = new DataGridViewTextBoxColumn();
        colDevName = new DataGridViewTextBoxColumn();
        colRole = new DataGridViewTextBoxColumn();
        colMax = new DataGridViewTextBoxColumn();
        colAlloc = new DataGridViewTextBoxColumn();
        colRem = new DataGridViewTextBoxColumn();
        colLoad = new DataGridViewTextBoxColumn();
        pnlCapBottom = new TableLayoutPanel();
        _lblDevCapSummary = new Label();
        _prgDevLoad = new ProgressBar();
        pnlCapEdit = new FlowLayoutPanel();
        lblEditCap = new Label();
        _numEditMaxCap = new NumericUpDown();
        btnSaveCap = new Button();
        grpAssign = new GroupBox();
        _clbBacklogItems = new CheckedListBox();
        pnlAssignFoot = new TableLayoutPanel();
        _lblAssignPreview = new Label();
        _btnAssignToSprint = new Button();
        bottomSplit = new SplitContainer();
        grpKanban = new GroupBox();
        _dgvSprintItems = new DataGridView();
        colKey = new DataGridViewTextBoxColumn();
        colTitle = new DataGridViewTextBoxColumn();
        colType = new DataGridViewTextBoxColumn();
        colDev = new DataGridViewTextBoxColumn();
        colEst = new DataGridViewTextBoxColumn();
        colAct = new DataGridViewTextBoxColumn();
        colSt = new DataGridViewTextBoxColumn();
        pnlTransition = new FlowLayoutPanel();
        lblNextStatus = new Label();
        _cboNextStatus = new ComboBox();
        _txtTransitionNote = new TextBox();
        btnTransition = new Button();
        grpHistory = new GroupBox();
        _dgvItemHistory = new DataGridView();
        colAt = new DataGridViewTextBoxColumn();
        colTrans = new DataGridViewTextBoxColumn();
        colBy = new DataGridViewTextBoxColumn();
        colNote = new DataGridViewTextBoxColumn();

        pnlTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)mainSplit).BeginInit();
        mainSplit.Panel1.SuspendLayout();
        mainSplit.Panel2.SuspendLayout();
        mainSplit.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)topSplit).BeginInit();
        topSplit.Panel1.SuspendLayout();
        topSplit.Panel2.SuspendLayout();
        topSplit.SuspendLayout();
        grpCap.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvCapacity).BeginInit();
        pnlCapBottom.SuspendLayout();
        pnlCapEdit.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numEditMaxCap).BeginInit();
        grpAssign.SuspendLayout();
        pnlAssignFoot.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)bottomSplit).BeginInit();
        bottomSplit.Panel1.SuspendLayout();
        bottomSplit.Panel2.SuspendLayout();
        bottomSplit.SuspendLayout();
        grpKanban.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvSprintItems).BeginInit();
        pnlTransition.SuspendLayout();
        grpHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvItemHistory).BeginInit();
        SuspendLayout();

        // pnlTop
        pnlTop.BackColor = Color.White;
        pnlTop.BorderStyle = BorderStyle.FixedSingle;
        pnlTop.Controls.Add(lblSprint);
        pnlTop.Controls.Add(_cboSprint);
        pnlTop.Controls.Add(btnNewSprint);
        pnlTop.Controls.Add(_btnActivateSprint);
        pnlTop.Controls.Add(lblRolloverTarget);
        pnlTop.Controls.Add(_cboRolloverTarget);
        pnlTop.Controls.Add(_btnCloseRollover);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(8, 8);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new Padding(8, 7, 8, 4);
        pnlTop.Size = new Size(1264, 48);
        pnlTop.TabIndex = 1;
        pnlTop.WrapContents = false;

        lblSprint.AutoSize = true;
        lblSprint.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold, GraphicsUnit.Point);
        lblSprint.Location = new Point(10, 14);
        lblSprint.Margin = new Padding(2, 7, 4, 0);
        lblSprint.Name = "lblSprint";
        lblSprint.Size = new Size(46, 15);
        lblSprint.TabIndex = 0;
        lblSprint.Text = "Sprint:";

        _cboSprint.DisplayMember = "DisplayLabel";
        _cboSprint.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboSprint.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        _cboSprint.FormattingEnabled = true;
        _cboSprint.Location = new Point(63, 10);
        _cboSprint.Name = "_cboSprint";
        _cboSprint.Size = new Size(250, 23);
        _cboSprint.TabIndex = 1;
        _cboSprint.ValueMember = "SprintId";
        _cboSprint.SelectedIndexChanged += CboSprint_SelectedIndexChanged;

        btnNewSprint.BackColor = Color.FromArgb(37, 99, 235);
        btnNewSprint.Cursor = Cursors.Hand;
        btnNewSprint.FlatAppearance.BorderSize = 0;
        btnNewSprint.FlatStyle = FlatStyle.Flat;
        btnNewSprint.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        btnNewSprint.ForeColor = Color.White;
        btnNewSprint.Location = new Point(322, 8);
        btnNewSprint.Margin = new Padding(6, 1, 4, 0);
        btnNewSprint.Name = "btnNewSprint";
        btnNewSprint.Size = new Size(146, 30);
        btnNewSprint.TabIndex = 2;
        btnNewSprint.Text = "+ Tạo Sprint mới";
        btnNewSprint.UseVisualStyleBackColor = false;
        btnNewSprint.Click += BtnNewSprint_Click;

        _btnActivateSprint.BackColor = Color.FromArgb(5, 150, 105);
        _btnActivateSprint.Cursor = Cursors.Hand;
        _btnActivateSprint.FlatAppearance.BorderSize = 0;
        _btnActivateSprint.FlatStyle = FlatStyle.Flat;
        _btnActivateSprint.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        _btnActivateSprint.ForeColor = Color.White;
        _btnActivateSprint.Location = new Point(474, 8);
        _btnActivateSprint.Margin = new Padding(2, 1, 10, 0);
        _btnActivateSprint.Name = "_btnActivateSprint";
        _btnActivateSprint.Size = new Size(94, 30);
        _btnActivateSprint.TabIndex = 3;
        _btnActivateSprint.Text = "Kích hoạt";
        _btnActivateSprint.UseVisualStyleBackColor = false;
        _btnActivateSprint.Click += BtnActivateSprint_Click;

        lblRolloverTarget.AutoSize = true;
        lblRolloverTarget.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblRolloverTarget.Location = new Point(582, 14);
        lblRolloverTarget.Margin = new Padding(4, 7, 4, 0);
        lblRolloverTarget.Name = "lblRolloverTarget";
        lblRolloverTarget.Size = new Size(92, 15);
        lblRolloverTarget.TabIndex = 4;
        lblRolloverTarget.Text = "Đích Rollover:";

        _cboRolloverTarget.DisplayMember = "Label";
        _cboRolloverTarget.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboRolloverTarget.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        _cboRolloverTarget.FormattingEnabled = true;
        _cboRolloverTarget.Location = new Point(681, 10);
        _cboRolloverTarget.Name = "_cboRolloverTarget";
        _cboRolloverTarget.Size = new Size(185, 23);
        _cboRolloverTarget.TabIndex = 5;
        _cboRolloverTarget.ValueMember = "SprintId";

        _btnCloseRollover.BackColor = Color.FromArgb(217, 119, 6);
        _btnCloseRollover.Cursor = Cursors.Hand;
        _btnCloseRollover.FlatAppearance.BorderSize = 0;
        _btnCloseRollover.FlatStyle = FlatStyle.Flat;
        _btnCloseRollover.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        _btnCloseRollover.ForeColor = Color.White;
        _btnCloseRollover.Location = new Point(875, 8);
        _btnCloseRollover.Margin = new Padding(6, 1, 4, 0);
        _btnCloseRollover.Name = "_btnCloseRollover";
        _btnCloseRollover.Size = new Size(192, 30);
        _btnCloseRollover.TabIndex = 6;
        _btnCloseRollover.Text = "Đóng Sprint && Rollover";
        _btnCloseRollover.UseVisualStyleBackColor = false;
        _btnCloseRollover.Click += BtnCloseRollover_Click;

        // mainSplit
        mainSplit.BackColor = Color.FromArgb(226, 232, 240);
        mainSplit.Dock = DockStyle.Fill;
        mainSplit.Location = new Point(8, 56);
        mainSplit.Margin = new Padding(0, 6, 0, 0);
        mainSplit.Name = "mainSplit";
        mainSplit.Orientation = Orientation.Horizontal;
        mainSplit.Panel1.BackColor = Color.FromArgb(248, 250, 252);
        mainSplit.Panel1.Controls.Add(topSplit);
        mainSplit.Panel1MinSize = 220;
        mainSplit.Panel2.BackColor = Color.FromArgb(248, 250, 252);
        mainSplit.Panel2.Controls.Add(bottomSplit);
        mainSplit.Panel2MinSize = 220;
        mainSplit.Size = new Size(1264, 616);
        mainSplit.SplitterDistance = 302;
        mainSplit.SplitterWidth = 6;
        mainSplit.TabIndex = 0;

        // topSplit
        topSplit.BackColor = Color.FromArgb(226, 232, 240);
        topSplit.Dock = DockStyle.Fill;
        topSplit.Location = new Point(0, 0);
        topSplit.Name = "topSplit";
        topSplit.Panel1.BackColor = Color.FromArgb(248, 250, 252);
        topSplit.Panel1.Controls.Add(grpCap);
        topSplit.Panel1MinSize = 420;
        topSplit.Panel2.BackColor = Color.FromArgb(248, 250, 252);
        topSplit.Panel2.Controls.Add(grpAssign);
        topSplit.Panel2MinSize = 360;
        topSplit.Size = new Size(1264, 302);
        topSplit.SplitterDistance = 670;
        topSplit.SplitterWidth = 6;
        topSplit.TabIndex = 0;

        // grpCap
        grpCap.BackColor = Color.White;
        grpCap.Controls.Add(_dgvCapacity);
        grpCap.Controls.Add(pnlCapBottom);
        grpCap.Dock = DockStyle.Fill;
        grpCap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpCap.Location = new Point(0, 0);
        grpCap.Name = "grpCap";
        grpCap.Padding = new Padding(6);
        grpCap.Size = new Size(670, 302);
        grpCap.TabIndex = 0;
        grpCap.TabStop = false;
        grpCap.Text = "Quỹ giờ Capacity từng Developer trong Sprint (Chọn Dev để gán Task)";

        // _dgvCapacity
        _dgvCapacity.AllowUserToAddRows = false;
        _dgvCapacity.AllowUserToDeleteRows = false;
        _dgvCapacity.AllowUserToResizeRows = false;
        capAltStyle.BackColor = Color.FromArgb(248, 250, 252);
        _dgvCapacity.AlternatingRowsDefaultCellStyle = capAltStyle;
        _dgvCapacity.AutoGenerateColumns = false;
        _dgvCapacity.BackgroundColor = Color.White;
        _dgvCapacity.BorderStyle = BorderStyle.FixedSingle;
        capHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        capHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
        capHeaderStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold, GraphicsUnit.Point);
        capHeaderStyle.ForeColor = Color.White;
        capHeaderStyle.Padding = new Padding(5, 0, 5, 0);
        capHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
        capHeaderStyle.SelectionForeColor = Color.White;
        _dgvCapacity.ColumnHeadersDefaultCellStyle = capHeaderStyle;
        _dgvCapacity.ColumnHeadersHeight = 34;
        _dgvCapacity.Columns.AddRange(new DataGridViewColumn[] { colEmp, colDevName, colRole, colMax, colAlloc, colRem, colLoad });
        capDefaultStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        capDefaultStyle.BackColor = Color.White;
        capDefaultStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        capDefaultStyle.ForeColor = Color.FromArgb(15, 23, 42);
        capDefaultStyle.Padding = new Padding(5, 2, 5, 2);
        capDefaultStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        capDefaultStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        _dgvCapacity.DefaultCellStyle = capDefaultStyle;
        _dgvCapacity.Dock = DockStyle.Fill;
        _dgvCapacity.EnableHeadersVisualStyles = false;
        _dgvCapacity.GridColor = Color.FromArgb(226, 232, 240);
        _dgvCapacity.Location = new Point(6, 23);
        _dgvCapacity.MultiSelect = false;
        _dgvCapacity.Name = "_dgvCapacity";
        _dgvCapacity.ReadOnly = true;
        _dgvCapacity.RowHeadersVisible = false;
        _dgvCapacity.RowTemplate.Height = 28;
        _dgvCapacity.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvCapacity.Size = new Size(658, 197);
        _dgvCapacity.TabIndex = 0;
        _dgvCapacity.CellFormatting += DgvCapacity_CellFormatting;
        _dgvCapacity.SelectionChanged += DgvCapacity_SelectionChanged;

        colEmp.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colEmp.DataPropertyName = "EmployeeCode";
        colEmp.HeaderText = "Mã NV";
        colEmp.Name = "colEmp";
        colEmp.ReadOnly = true;
        colEmp.Width = 68;

        colDevName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colDevName.DataPropertyName = "DeveloperName";
        colDevName.HeaderText = "Developer";
        colDevName.MinimumWidth = 120;
        colDevName.Name = "colDevName";
        colDevName.ReadOnly = true;

        colRole.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colRole.DataPropertyName = "RoleText";
        colRole.HeaderText = "Vai trò";
        colRole.Name = "colRole";
        colRole.ReadOnly = true;
        colRole.Width = 72;

        colMax.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colMax.DataPropertyName = "MaxCapacityHours";
        colMax.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" };
        colMax.HeaderText = "Tối đa (h)";
        colMax.Name = "colMax";
        colMax.ReadOnly = true;
        colMax.Width = 86;

        colAlloc.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colAlloc.DataPropertyName = "AllocatedHours";
        colAlloc.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" };
        colAlloc.HeaderText = "Đã giao (h)";
        colAlloc.Name = "colAlloc";
        colAlloc.ReadOnly = true;
        colAlloc.Width = 92;

        colRem.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colRem.DataPropertyName = "RemainingHours";
        colRem.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" };
        colRem.HeaderText = "Còn trống (h)";
        colRem.Name = "colRem";
        colRem.ReadOnly = true;
        colRem.Width = 104;

        colLoad.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colLoad.DataPropertyName = "LoadPercentage";
        colLoad.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.0'%'" };
        colLoad.HeaderText = "% Tải";
        colLoad.Name = "colLoad";
        colLoad.ReadOnly = true;
        colLoad.Width = 62;

        // pnlCapBottom
        pnlCapBottom.ColumnCount = 1;
        pnlCapBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlCapBottom.Controls.Add(_lblDevCapSummary, 0, 0);
        pnlCapBottom.Controls.Add(_prgDevLoad, 0, 1);
        pnlCapBottom.Controls.Add(pnlCapEdit, 0, 2);
        pnlCapBottom.Dock = DockStyle.Bottom;
        pnlCapBottom.Location = new Point(6, 220);
        pnlCapBottom.Name = "pnlCapBottom";
        pnlCapBottom.Padding = new Padding(2, 4, 2, 2);
        pnlCapBottom.RowCount = 3;
        pnlCapBottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        pnlCapBottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
        pnlCapBottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        pnlCapBottom.Size = new Size(658, 76);
        pnlCapBottom.TabIndex = 1;

        _lblDevCapSummary.Dock = DockStyle.Fill;
        _lblDevCapSummary.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold, GraphicsUnit.Point);
        _lblDevCapSummary.ForeColor = Color.FromArgb(15, 23, 42);
        _lblDevCapSummary.Location = new Point(5, 4);
        _lblDevCapSummary.Name = "_lblDevCapSummary";
        _lblDevCapSummary.Size = new Size(648, 22);
        _lblDevCapSummary.TabIndex = 0;
        _lblDevCapSummary.Text = "Chọn 1 Developer để xem mức tải...";
        _lblDevCapSummary.UseMnemonic = false;

        _prgDevLoad.Dock = DockStyle.Fill;
        _prgDevLoad.Location = new Point(2, 28);
        _prgDevLoad.Margin = new Padding(0, 2, 0, 2);
        _prgDevLoad.Name = "_prgDevLoad";
        _prgDevLoad.Size = new Size(654, 12);
        _prgDevLoad.TabIndex = 1;

        pnlCapEdit.Controls.Add(lblEditCap);
        pnlCapEdit.Controls.Add(_numEditMaxCap);
        pnlCapEdit.Controls.Add(btnSaveCap);
        pnlCapEdit.Dock = DockStyle.Fill;
        pnlCapEdit.Location = new Point(5, 45);
        pnlCapEdit.Name = "pnlCapEdit";
        pnlCapEdit.Size = new Size(648, 26);
        pnlCapEdit.TabIndex = 2;
        pnlCapEdit.WrapContents = false;

        lblEditCap.AutoSize = true;
        lblEditCap.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblEditCap.Location = new Point(0, 5);
        lblEditCap.Margin = new Padding(0, 5, 4, 0);
        lblEditCap.Name = "lblEditCap";
        lblEditCap.Size = new Size(155, 15);
        lblEditCap.TabIndex = 0;
        lblEditCap.Text = "Điều chỉnh Max Capacity (h):";

        _numEditMaxCap.DecimalPlaces = 1;
        _numEditMaxCap.Font = new Font("Segoe UI", 8.8F, FontStyle.Regular, GraphicsUnit.Point);
        _numEditMaxCap.Location = new Point(162, 3);
        _numEditMaxCap.Maximum = new decimal(new int[] { 160, 0, 0, 0 });
        _numEditMaxCap.Minimum = new decimal(new int[] { 4, 0, 0, 0 });
        _numEditMaxCap.Name = "_numEditMaxCap";
        _numEditMaxCap.Size = new Size(75, 23);
        _numEditMaxCap.TabIndex = 1;
        _numEditMaxCap.Value = new decimal(new int[] { 80, 0, 0, 0 });

        btnSaveCap.BackColor = Color.FromArgb(79, 70, 229);
        btnSaveCap.Cursor = Cursors.Hand;
        btnSaveCap.FlatAppearance.BorderSize = 0;
        btnSaveCap.FlatStyle = FlatStyle.Flat;
        btnSaveCap.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        btnSaveCap.ForeColor = Color.White;
        btnSaveCap.Location = new Point(246, 1);
        btnSaveCap.Margin = new Padding(6, 1, 0, 0);
        btnSaveCap.Name = "btnSaveCap";
        btnSaveCap.Size = new Size(154, 26);
        btnSaveCap.TabIndex = 2;
        btnSaveCap.Text = "Cập nhật quỹ giờ";
        btnSaveCap.UseVisualStyleBackColor = false;
        btnSaveCap.Click += BtnSaveCap_Click;

        // grpAssign
        grpAssign.BackColor = Color.White;
        grpAssign.Controls.Add(_clbBacklogItems);
        grpAssign.Controls.Add(pnlAssignFoot);
        grpAssign.Dock = DockStyle.Fill;
        grpAssign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpAssign.Location = new Point(0, 0);
        grpAssign.Name = "grpAssign";
        grpAssign.Padding = new Padding(8);
        grpAssign.Size = new Size(588, 302);
        grpAssign.TabIndex = 0;
        grpAssign.TabStop = false;
        grpAssign.Text = "Phân bổ Product Backlog vào Sprint (Transaction #2 — Chốt chặn Capacity Guard BR-05)";

        _clbBacklogItems.BorderStyle = BorderStyle.FixedSingle;
        _clbBacklogItems.CheckOnClick = true;
        _clbBacklogItems.DisplayMember = "DisplayPickLabel";
        _clbBacklogItems.Dock = DockStyle.Fill;
        _clbBacklogItems.Font = new Font("Segoe UI", 9.2F, FontStyle.Regular, GraphicsUnit.Point);
        _clbBacklogItems.FormattingEnabled = true;
        _clbBacklogItems.Location = new Point(8, 25);
        _clbBacklogItems.Name = "_clbBacklogItems";
        _clbBacklogItems.Size = new Size(572, 197);
        _clbBacklogItems.TabIndex = 0;
        _clbBacklogItems.ItemCheck += ClbBacklogItems_ItemCheck;

        pnlAssignFoot.ColumnCount = 1;
        pnlAssignFoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlAssignFoot.Controls.Add(_lblAssignPreview, 0, 0);
        pnlAssignFoot.Controls.Add(_btnAssignToSprint, 0, 1);
        pnlAssignFoot.Dock = DockStyle.Bottom;
        pnlAssignFoot.Location = new Point(8, 222);
        pnlAssignFoot.Name = "pnlAssignFoot";
        pnlAssignFoot.Padding = new Padding(0, 6, 0, 0);
        pnlAssignFoot.RowCount = 2;
        pnlAssignFoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        pnlAssignFoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        pnlAssignFoot.Size = new Size(572, 72);
        pnlAssignFoot.TabIndex = 1;

        _lblAssignPreview.Dock = DockStyle.Fill;
        _lblAssignPreview.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold, GraphicsUnit.Point);
        _lblAssignPreview.ForeColor = Color.FromArgb(37, 99, 235);
        _lblAssignPreview.Location = new Point(3, 6);
        _lblAssignPreview.Name = "_lblAssignPreview";
        _lblAssignPreview.Size = new Size(566, 28);
        _lblAssignPreview.TabIndex = 0;
        _lblAssignPreview.Text = "Tick chọn các hạng mục Backlog bên trên rồi bấm Phân bổ cho Developer đang chọn.";
        _lblAssignPreview.TextAlign = ContentAlignment.MiddleLeft;
        _lblAssignPreview.UseMnemonic = false;

        _btnAssignToSprint.BackColor = Color.FromArgb(37, 99, 235);
        _btnAssignToSprint.Cursor = Cursors.Hand;
        _btnAssignToSprint.Dock = DockStyle.Fill;
        _btnAssignToSprint.FlatAppearance.BorderSize = 0;
        _btnAssignToSprint.FlatStyle = FlatStyle.Flat;
        _btnAssignToSprint.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        _btnAssignToSprint.ForeColor = Color.White;
        _btnAssignToSprint.Location = new Point(3, 37);
        _btnAssignToSprint.Name = "_btnAssignToSprint";
        _btnAssignToSprint.Size = new Size(566, 32);
        _btnAssignToSprint.TabIndex = 1;
        _btnAssignToSprint.Text = "Phân bổ vào Sprint (Kiểm tra Capacity Guard)";
        _btnAssignToSprint.UseVisualStyleBackColor = false;
        _btnAssignToSprint.Click += BtnAssignToSprint_Click;

        // bottomSplit
        bottomSplit.BackColor = Color.FromArgb(226, 232, 240);
        bottomSplit.Dock = DockStyle.Fill;
        bottomSplit.Location = new Point(0, 0);
        bottomSplit.Name = "bottomSplit";
        bottomSplit.Panel1.BackColor = Color.FromArgb(248, 250, 252);
        bottomSplit.Panel1.Controls.Add(grpKanban);
        bottomSplit.Panel1MinSize = 450;
        bottomSplit.Panel2.BackColor = Color.FromArgb(248, 250, 252);
        bottomSplit.Panel2.Controls.Add(grpHistory);
        bottomSplit.Panel2MinSize = 320;
        bottomSplit.Size = new Size(1264, 308);
        bottomSplit.SplitterDistance = 733;
        bottomSplit.SplitterWidth = 6;
        bottomSplit.TabIndex = 0;

        // grpKanban
        grpKanban.BackColor = Color.White;
        grpKanban.Controls.Add(_dgvSprintItems);
        grpKanban.Controls.Add(pnlTransition);
        grpKanban.Dock = DockStyle.Fill;
        grpKanban.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpKanban.Location = new Point(0, 0);
        grpKanban.Name = "grpKanban";
        grpKanban.Padding = new Padding(6);
        grpKanban.Size = new Size(733, 308);
        grpKanban.TabIndex = 0;
        grpKanban.TabStop = false;
        grpKanban.Text = "Công việc trong Sprint && Điều phối Tiến độ Kanban (State Machine BR-07)";

        // pnlTransition
        pnlTransition.Controls.Add(lblNextStatus);
        pnlTransition.Controls.Add(_cboNextStatus);
        pnlTransition.Controls.Add(_txtTransitionNote);
        pnlTransition.Controls.Add(btnTransition);
        pnlTransition.Dock = DockStyle.Top;
        pnlTransition.Location = new Point(6, 23);
        pnlTransition.Name = "pnlTransition";
        pnlTransition.Padding = new Padding(2, 4, 2, 2);
        pnlTransition.Size = new Size(721, 40);
        pnlTransition.TabIndex = 1;
        pnlTransition.WrapContents = false;

        lblNextStatus.AutoSize = true;
        lblNextStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblNextStatus.Location = new Point(4, 10);
        lblNextStatus.Margin = new Padding(2, 6, 4, 0);
        lblNextStatus.Name = "lblNextStatus";
        lblNextStatus.Size = new Size(83, 15);
        lblNextStatus.TabIndex = 0;
        lblNextStatus.Text = "Chuyển sang:";

        _cboNextStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboNextStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        _cboNextStatus.FormattingEnabled = true;
        _cboNextStatus.Location = new Point(94, 7);
        _cboNextStatus.Name = "_cboNextStatus";
        _cboNextStatus.Size = new Size(118, 23);
        _cboNextStatus.TabIndex = 1;

        _txtTransitionNote.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        _txtTransitionNote.Location = new Point(218, 7);
        _txtTransitionNote.Name = "_txtTransitionNote";
        _txtTransitionNote.PlaceholderText = "Ghi chú chuyển trạng thái (PR#, QA note...)";
        _txtTransitionNote.Size = new Size(220, 23);
        _txtTransitionNote.TabIndex = 2;

        btnTransition.BackColor = Color.FromArgb(79, 70, 229);
        btnTransition.Cursor = Cursors.Hand;
        btnTransition.FlatAppearance.BorderSize = 0;
        btnTransition.FlatStyle = FlatStyle.Flat;
        btnTransition.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        btnTransition.ForeColor = Color.White;
        btnTransition.Location = new Point(444, 7);
        btnTransition.Name = "btnTransition";
        btnTransition.Size = new Size(162, 28);
        btnTransition.TabIndex = 3;
        btnTransition.Text = "Chuyển trạng thái";
        btnTransition.UseVisualStyleBackColor = false;
        btnTransition.Click += BtnTransition_Click;

        // _dgvSprintItems
        _dgvSprintItems.AllowUserToAddRows = false;
        _dgvSprintItems.AllowUserToDeleteRows = false;
        _dgvSprintItems.AllowUserToResizeRows = false;
        itemAltStyle.BackColor = Color.FromArgb(248, 250, 252);
        _dgvSprintItems.AlternatingRowsDefaultCellStyle = itemAltStyle;
        _dgvSprintItems.AutoGenerateColumns = false;
        _dgvSprintItems.BackgroundColor = Color.White;
        _dgvSprintItems.BorderStyle = BorderStyle.FixedSingle;
        itemHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        itemHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
        itemHeaderStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold, GraphicsUnit.Point);
        itemHeaderStyle.ForeColor = Color.White;
        itemHeaderStyle.Padding = new Padding(5, 0, 5, 0);
        itemHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
        itemHeaderStyle.SelectionForeColor = Color.White;
        _dgvSprintItems.ColumnHeadersDefaultCellStyle = itemHeaderStyle;
        _dgvSprintItems.ColumnHeadersHeight = 34;
        _dgvSprintItems.Columns.AddRange(new DataGridViewColumn[] { colKey, colTitle, colType, colDev, colEst, colAct, colSt });
        itemDefaultStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        itemDefaultStyle.BackColor = Color.White;
        itemDefaultStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        itemDefaultStyle.ForeColor = Color.FromArgb(15, 23, 42);
        itemDefaultStyle.Padding = new Padding(5, 2, 5, 2);
        itemDefaultStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        itemDefaultStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        _dgvSprintItems.DefaultCellStyle = itemDefaultStyle;
        _dgvSprintItems.Dock = DockStyle.Fill;
        _dgvSprintItems.EnableHeadersVisualStyles = false;
        _dgvSprintItems.GridColor = Color.FromArgb(226, 232, 240);
        _dgvSprintItems.Location = new Point(6, 63);
        _dgvSprintItems.MultiSelect = false;
        _dgvSprintItems.Name = "_dgvSprintItems";
        _dgvSprintItems.ReadOnly = true;
        _dgvSprintItems.RowHeadersVisible = false;
        _dgvSprintItems.RowTemplate.Height = 28;
        _dgvSprintItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvSprintItems.Size = new Size(721, 239);
        _dgvSprintItems.TabIndex = 0;
        _dgvSprintItems.SelectionChanged += DgvSprintItems_SelectionChanged;

        colKey.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colKey.DataPropertyName = "ItemKey";
        colKey.HeaderText = "Mã Task";
        colKey.Name = "colKey";
        colKey.ReadOnly = true;
        colKey.Width = 78;

        colTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colTitle.DataPropertyName = "Title";
        colTitle.HeaderText = "Tiêu đề công việc";
        colTitle.MinimumWidth = 160;
        colTitle.Name = "colTitle";
        colTitle.ReadOnly = true;

        colType.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colType.DataPropertyName = "TypeText";
        colType.HeaderText = "Loại";
        colType.Name = "colType";
        colType.ReadOnly = true;
        colType.Width = 57;

        colDev.DataPropertyName = "AssigneeName";
        colDev.HeaderText = "Assignee";
        colDev.Name = "colDev";
        colDev.ReadOnly = true;
        colDev.Width = 115;

        colEst.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colEst.DataPropertyName = "EstimatedHours";
        colEst.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" };
        colEst.HeaderText = "Ước (h)";
        colEst.Name = "colEst";
        colEst.ReadOnly = true;
        colEst.Width = 74;

        colAct.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colAct.DataPropertyName = "ActualHours";
        colAct.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" };
        colAct.HeaderText = "Thực (h)";
        colAct.Name = "colAct";
        colAct.ReadOnly = true;
        colAct.Width = 76;

        colSt.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colSt.DataPropertyName = "StatusText";
        colSt.HeaderText = "Trạng thái";
        colSt.Name = "colSt";
        colSt.ReadOnly = true;
        colSt.Width = 91;

        // grpHistory
        grpHistory.BackColor = Color.White;
        grpHistory.Controls.Add(_dgvItemHistory);
        grpHistory.Dock = DockStyle.Fill;
        grpHistory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpHistory.Location = new Point(0, 0);
        grpHistory.Name = "grpHistory";
        grpHistory.Padding = new Padding(6);
        grpHistory.Size = new Size(525, 308);
        grpHistory.TabIndex = 0;
        grpHistory.TabStop = false;
        grpHistory.Text = "Lịch sử Chuyển trạng thái (Audit Trail)";

        // _dgvItemHistory
        _dgvItemHistory.AllowUserToAddRows = false;
        _dgvItemHistory.AllowUserToDeleteRows = false;
        _dgvItemHistory.AllowUserToResizeRows = false;
        histAltStyle.BackColor = Color.FromArgb(248, 250, 252);
        _dgvItemHistory.AlternatingRowsDefaultCellStyle = histAltStyle;
        _dgvItemHistory.AutoGenerateColumns = false;
        _dgvItemHistory.BackgroundColor = Color.White;
        _dgvItemHistory.BorderStyle = BorderStyle.FixedSingle;
        histHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        histHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
        histHeaderStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold, GraphicsUnit.Point);
        histHeaderStyle.ForeColor = Color.White;
        histHeaderStyle.Padding = new Padding(5, 0, 5, 0);
        histHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
        histHeaderStyle.SelectionForeColor = Color.White;
        _dgvItemHistory.ColumnHeadersDefaultCellStyle = histHeaderStyle;
        _dgvItemHistory.ColumnHeadersHeight = 34;
        _dgvItemHistory.Columns.AddRange(new DataGridViewColumn[] { colAt, colTrans, colBy, colNote });
        histDefaultStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        histDefaultStyle.BackColor = Color.White;
        histDefaultStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        histDefaultStyle.ForeColor = Color.FromArgb(15, 23, 42);
        histDefaultStyle.Padding = new Padding(5, 2, 5, 2);
        histDefaultStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        histDefaultStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        _dgvItemHistory.DefaultCellStyle = histDefaultStyle;
        _dgvItemHistory.Dock = DockStyle.Fill;
        _dgvItemHistory.EnableHeadersVisualStyles = false;
        _dgvItemHistory.GridColor = Color.FromArgb(226, 232, 240);
        _dgvItemHistory.Location = new Point(6, 23);
        _dgvItemHistory.MultiSelect = false;
        _dgvItemHistory.Name = "_dgvItemHistory";
        _dgvItemHistory.ReadOnly = true;
        _dgvItemHistory.RowHeadersVisible = false;
        _dgvItemHistory.RowTemplate.Height = 28;
        _dgvItemHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvItemHistory.Size = new Size(513, 279);
        _dgvItemHistory.TabIndex = 0;

        colAt.DataPropertyName = "ChangedAt";
        colAt.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM HH:mm" };
        colAt.HeaderText = "Thời gian";
        colAt.Name = "colAt";
        colAt.ReadOnly = true;
        colAt.Width = 104;

        colTrans.DataPropertyName = "TransitionText";
        colTrans.HeaderText = "Chuyển đổi";
        colTrans.Name = "colTrans";
        colTrans.ReadOnly = true;
        colTrans.Width = 132;

        colBy.DataPropertyName = "ChangedBy";
        colBy.HeaderText = "Người thực hiện";
        colBy.Name = "colBy";
        colBy.ReadOnly = true;
        colBy.Width = 112;

        colNote.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colNote.DataPropertyName = "Note";
        colNote.HeaderText = "Ghi chú";
        colNote.MinimumWidth = 140;
        colNote.Name = "colNote";
        colNote.ReadOnly = true;

        // UcSprintAndKanban
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(mainSplit);
        Controls.Add(pnlTop);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        Name = "UcSprintAndKanban";
        Padding = new Padding(8);
        Size = new Size(1280, 680);

        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        mainSplit.Panel1.ResumeLayout(false);
        mainSplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)mainSplit).EndInit();
        mainSplit.ResumeLayout(false);
        topSplit.Panel1.ResumeLayout(false);
        topSplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)topSplit).EndInit();
        topSplit.ResumeLayout(false);
        grpCap.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvCapacity).EndInit();
        pnlCapBottom.ResumeLayout(false);
        pnlCapEdit.ResumeLayout(false);
        pnlCapEdit.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_numEditMaxCap).EndInit();
        grpAssign.ResumeLayout(false);
        pnlAssignFoot.ResumeLayout(false);
        bottomSplit.Panel1.ResumeLayout(false);
        bottomSplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)bottomSplit).EndInit();
        bottomSplit.ResumeLayout(false);
        grpKanban.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvSprintItems).EndInit();
        pnlTransition.ResumeLayout(false);
        pnlTransition.PerformLayout();
        grpHistory.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvItemHistory).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private FlowLayoutPanel pnlTop;
    private Label lblSprint;
    private ComboBox _cboSprint;
    private Button btnNewSprint;
    private Button _btnActivateSprint;
    private Label lblRolloverTarget;
    private ComboBox _cboRolloverTarget;
    private Button _btnCloseRollover;
    private SplitContainer mainSplit;
    private SplitContainer topSplit;
    private GroupBox grpCap;
    private DataGridView _dgvCapacity;
    private DataGridViewTextBoxColumn colEmp;
    private DataGridViewTextBoxColumn colDevName;
    private DataGridViewTextBoxColumn colRole;
    private DataGridViewTextBoxColumn colMax;
    private DataGridViewTextBoxColumn colAlloc;
    private DataGridViewTextBoxColumn colRem;
    private DataGridViewTextBoxColumn colLoad;
    private TableLayoutPanel pnlCapBottom;
    private Label _lblDevCapSummary;
    private ProgressBar _prgDevLoad;
    private FlowLayoutPanel pnlCapEdit;
    private Label lblEditCap;
    private NumericUpDown _numEditMaxCap;
    private Button btnSaveCap;
    private GroupBox grpAssign;
    private CheckedListBox _clbBacklogItems;
    private TableLayoutPanel pnlAssignFoot;
    private Label _lblAssignPreview;
    private Button _btnAssignToSprint;
    private SplitContainer bottomSplit;
    private GroupBox grpKanban;
    private DataGridView _dgvSprintItems;
    private DataGridViewTextBoxColumn colKey;
    private DataGridViewTextBoxColumn colTitle;
    private DataGridViewTextBoxColumn colType;
    private DataGridViewTextBoxColumn colDev;
    private DataGridViewTextBoxColumn colEst;
    private DataGridViewTextBoxColumn colAct;
    private DataGridViewTextBoxColumn colSt;
    private FlowLayoutPanel pnlTransition;
    private Label lblNextStatus;
    private ComboBox _cboNextStatus;
    private TextBox _txtTransitionNote;
    private Button btnTransition;
    private GroupBox grpHistory;
    private DataGridView _dgvItemHistory;
    private DataGridViewTextBoxColumn colAt;
    private DataGridViewTextBoxColumn colTrans;
    private DataGridViewTextBoxColumn colBy;
    private DataGridViewTextBoxColumn colNote;
}
