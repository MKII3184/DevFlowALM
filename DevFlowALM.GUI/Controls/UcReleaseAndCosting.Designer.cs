namespace DevFlowALM.GUI.Controls;

/// <summary>
/// Tệp Designer chuẩn Visual Studio WinForms của Phân hệ Thành viên 3 (Worklog) & Thành viên 4 (Release/Deploy).
/// Toàn bộ control tĩnh đều nằm trong InitializeComponent() để kéo–thả trực tiếp ở chế độ [Design].
/// </summary>
partial class UcReleaseAndCosting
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
        DataGridViewCellStyle relHeaderStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle relDefaultStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle relAltStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle depHeaderStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle depDefaultStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle depAltStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle wlHeaderStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle wlDefaultStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle wlAltStyle = new DataGridViewCellStyle();

        _subTabs = new TabControl();
        tabRelease = new TabPage();
        mainSplit = new SplitContainer();
        topSplit = new SplitContainer();
        grpPack = new GroupBox();
        _clbDoneItems = new CheckedListBox();
        pnlPackBottom = new TableLayoutPanel();
        lblVersion = new Label();
        _txtVersionTag = new TextBox();
        lblBuild = new Label();
        _txtBuildNumber = new TextBox();
        lblReleaseTitle = new Label();
        _txtReleaseTitle = new TextBox();
        btnCreateRelease = new Button();
        grpReleases = new GroupBox();
        _dgvReleases = new DataGridView();
        colVer = new DataGridViewTextBoxColumn();
        colRelTitle = new DataGridViewTextBoxColumn();
        colBuild = new DataGridViewTextBoxColumn();
        colCnt = new DataGridViewTextBoxColumn();
        colStg = new DataGridViewTextBoxColumn();
        colRelSt = new DataGridViewTextBoxColumn();
        _txtReleaseNotes = new TextBox();
        bottomSplit = new SplitContainer();
        grpServers = new GroupBox();
        _flpServerCards = new FlowLayoutPanel();
        _chkHotfixBypass = new CheckBox();
        grpHistory = new GroupBox();
        _dgvDeployHistory = new DataGridView();
        colTime = new DataGridViewTextBoxColumn();
        colEnv = new DataGridViewTextBoxColumn();
        colAct = new DataGridViewTextBoxColumn();
        colHistVer = new DataGridViewTextBoxColumn();
        colPrev = new DataGridViewTextBoxColumn();
        colLog = new DataGridViewTextBoxColumn();

        tabWorklog = new TabPage();
        splitWorklog = new SplitContainer();
        grpLog = new GroupBox();
        tlpWorklogForm = new TableLayoutPanel();
        lblWorklogTask = new Label();
        _cboWorklogTask = new ComboBox();
        lblWorklogDev = new Label();
        _cboWorklogDev = new ComboBox();
        lblWorkDate = new Label();
        _dtpWorkDate = new DateTimePicker();
        lblWorkHours = new Label();
        _numWorkHours = new NumericUpDown();
        lblWorkNote = new Label();
        _txtWorkNote = new TextBox();
        lblCostTitle = new Label();
        _lblCostPreview = new Label();
        btnLogWork = new Button();
        grpWorklogGrid = new GroupBox();
        _dgvWorkLogs = new DataGridView();
        colWlDate = new DataGridViewTextBoxColumn();
        colWlKey = new DataGridViewTextBoxColumn();
        colWlDev = new DataGridViewTextBoxColumn();
        colWlHrs = new DataGridViewTextBoxColumn();
        colWlRate = new DataGridViewTextBoxColumn();
        colWlCost = new DataGridViewTextBoxColumn();
        colWlNote = new DataGridViewTextBoxColumn();

        _subTabs.SuspendLayout();
        tabRelease.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)mainSplit).BeginInit();
        mainSplit.Panel1.SuspendLayout();
        mainSplit.Panel2.SuspendLayout();
        mainSplit.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)topSplit).BeginInit();
        topSplit.Panel1.SuspendLayout();
        topSplit.Panel2.SuspendLayout();
        topSplit.SuspendLayout();
        grpPack.SuspendLayout();
        pnlPackBottom.SuspendLayout();
        grpReleases.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvReleases).BeginInit();
        ((System.ComponentModel.ISupportInitialize)bottomSplit).BeginInit();
        bottomSplit.Panel1.SuspendLayout();
        bottomSplit.Panel2.SuspendLayout();
        bottomSplit.SuspendLayout();
        grpServers.SuspendLayout();
        grpHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvDeployHistory).BeginInit();
        tabWorklog.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitWorklog).BeginInit();
        splitWorklog.Panel1.SuspendLayout();
        splitWorklog.Panel2.SuspendLayout();
        splitWorklog.SuspendLayout();
        grpLog.SuspendLayout();
        tlpWorklogForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numWorkHours).BeginInit();
        grpWorklogGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvWorkLogs).BeginInit();
        SuspendLayout();

        // _subTabs
        _subTabs.Controls.Add(tabRelease);
        _subTabs.Controls.Add(tabWorklog);
        _subTabs.Dock = DockStyle.Fill;
        _subTabs.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        _subTabs.Location = new Point(8, 8);
        _subTabs.Name = "_subTabs";
        _subTabs.SelectedIndex = 0;
        _subTabs.Size = new Size(1264, 664);
        _subTabs.TabIndex = 0;

        // tabRelease
        tabRelease.BackColor = Color.FromArgb(248, 250, 252);
        tabRelease.Controls.Add(mainSplit);
        tabRelease.Location = new Point(4, 26);
        tabRelease.Name = "tabRelease";
        tabRelease.Padding = new Padding(8);
        tabRelease.Size = new Size(1256, 634);
        tabRelease.TabIndex = 0;
        tabRelease.Text = "1. Đóng gói Release, Triển khai Server (Quality Gate) & Rollback";

        // mainSplit
        mainSplit.BackColor = Color.FromArgb(226, 232, 240);
        mainSplit.Dock = DockStyle.Fill;
        mainSplit.Location = new Point(8, 8);
        mainSplit.Name = "mainSplit";
        mainSplit.Orientation = Orientation.Horizontal;
        mainSplit.Panel1.BackColor = Color.FromArgb(248, 250, 252);
        mainSplit.Panel1.Controls.Add(topSplit);
        mainSplit.Panel1MinSize = 220;
        mainSplit.Panel2.BackColor = Color.FromArgb(248, 250, 252);
        mainSplit.Panel2.Controls.Add(bottomSplit);
        mainSplit.Panel2MinSize = 260;
        mainSplit.Size = new Size(1240, 618);
        mainSplit.SplitterDistance = 278;
        mainSplit.SplitterWidth = 6;
        mainSplit.TabIndex = 0;

        // topSplit
        topSplit.BackColor = Color.FromArgb(226, 232, 240);
        topSplit.Dock = DockStyle.Fill;
        topSplit.Location = new Point(0, 0);
        topSplit.Name = "topSplit";
        topSplit.Panel1.BackColor = Color.FromArgb(248, 250, 252);
        topSplit.Panel1.Controls.Add(grpPack);
        topSplit.Panel1MinSize = 380;
        topSplit.Panel2.BackColor = Color.FromArgb(248, 250, 252);
        topSplit.Panel2.Controls.Add(grpReleases);
        topSplit.Panel2MinSize = 450;
        topSplit.Size = new Size(1240, 278);
        topSplit.SplitterDistance = 520;
        topSplit.SplitterWidth = 6;
        topSplit.TabIndex = 0;

        // grpPack
        grpPack.BackColor = Color.White;
        grpPack.Controls.Add(_clbDoneItems);
        grpPack.Controls.Add(pnlPackBottom);
        grpPack.Dock = DockStyle.Fill;
        grpPack.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpPack.Location = new Point(0, 0);
        grpPack.Name = "grpPack";
        grpPack.Padding = new Padding(8);
        grpPack.Size = new Size(520, 278);
        grpPack.TabIndex = 0;
        grpPack.TabStop = false;
        grpPack.Text = "Đóng gói Bản phát hành từ các Task đạt Done (Transaction #5a)";

        _clbDoneItems.BorderStyle = BorderStyle.FixedSingle;
        _clbDoneItems.CheckOnClick = true;
        _clbDoneItems.DisplayMember = "DisplayPickLabel";
        _clbDoneItems.Dock = DockStyle.Fill;
        _clbDoneItems.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        _clbDoneItems.FormattingEnabled = true;
        _clbDoneItems.Location = new Point(8, 25);
        _clbDoneItems.Name = "_clbDoneItems";
        _clbDoneItems.Size = new Size(504, 131);
        _clbDoneItems.TabIndex = 0;

        pnlPackBottom.ColumnCount = 4;
        pnlPackBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
        pnlPackBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
        pnlPackBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 55F));
        pnlPackBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
        pnlPackBottom.Controls.Add(lblVersion, 0, 0);
        pnlPackBottom.Controls.Add(_txtVersionTag, 1, 0);
        pnlPackBottom.Controls.Add(lblBuild, 2, 0);
        pnlPackBottom.Controls.Add(_txtBuildNumber, 3, 0);
        pnlPackBottom.Controls.Add(lblReleaseTitle, 0, 1);
        pnlPackBottom.Controls.Add(_txtReleaseTitle, 1, 1);
        pnlPackBottom.Controls.Add(btnCreateRelease, 0, 2);
        pnlPackBottom.Dock = DockStyle.Bottom;
        pnlPackBottom.Location = new Point(8, 156);
        pnlPackBottom.Name = "pnlPackBottom";
        pnlPackBottom.Padding = new Padding(0, 6, 0, 0);
        pnlPackBottom.RowCount = 3;
        pnlPackBottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        pnlPackBottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        pnlPackBottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        pnlPackBottom.Size = new Size(504, 114);
        pnlPackBottom.TabIndex = 1;

        lblVersion.Anchor = AnchorStyles.Left;
        lblVersion.AutoSize = true;
        lblVersion.Font = new Font("Segoe UI", 8.8F, FontStyle.Regular, GraphicsUnit.Point);
        lblVersion.Location = new Point(3, 15);
        lblVersion.Name = "lblVersion";
        lblVersion.Size = new Size(49, 15);
        lblVersion.TabIndex = 0;
        lblVersion.Text = "Version:";

        _txtVersionTag.Dock = DockStyle.Fill;
        _txtVersionTag.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        _txtVersionTag.Location = new Point(70, 10);
        _txtVersionTag.Margin = new Padding(2, 4, 6, 4);
        _txtVersionTag.Name = "_txtVersionTag";
        _txtVersionTag.PlaceholderText = "v1.1.0";
        _txtVersionTag.Size = new Size(161, 24);
        _txtVersionTag.TabIndex = 1;

        lblBuild.Anchor = AnchorStyles.Left;
        lblBuild.AutoSize = true;
        lblBuild.Font = new Font("Segoe UI", 8.8F, FontStyle.Regular, GraphicsUnit.Point);
        lblBuild.Location = new Point(240, 15);
        lblBuild.Name = "lblBuild";
        lblBuild.Size = new Size(37, 15);
        lblBuild.TabIndex = 2;
        lblBuild.Text = "Build:";

        _txtBuildNumber.Dock = DockStyle.Fill;
        _txtBuildNumber.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        _txtBuildNumber.Location = new Point(294, 10);
        _txtBuildNumber.Margin = new Padding(2, 4, 2, 4);
        _txtBuildNumber.Name = "_txtBuildNumber";
        _txtBuildNumber.PlaceholderText = "build-YYYYMMDD.1";
        _txtBuildNumber.Size = new Size(208, 24);
        _txtBuildNumber.TabIndex = 3;

        lblReleaseTitle.Anchor = AnchorStyles.Left;
        lblReleaseTitle.AutoSize = true;
        lblReleaseTitle.Font = new Font("Segoe UI", 8.8F, FontStyle.Regular, GraphicsUnit.Point);
        lblReleaseTitle.Location = new Point(3, 49);
        lblReleaseTitle.Name = "lblReleaseTitle";
        lblReleaseTitle.Size = new Size(46, 15);
        lblReleaseTitle.TabIndex = 4;
        lblReleaseTitle.Text = "Tiêu đề:";

        pnlPackBottom.SetColumnSpan(_txtReleaseTitle, 3);
        _txtReleaseTitle.Dock = DockStyle.Fill;
        _txtReleaseTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        _txtReleaseTitle.Location = new Point(70, 44);
        _txtReleaseTitle.Margin = new Padding(2, 4, 2, 4);
        _txtReleaseTitle.Name = "_txtReleaseTitle";
        _txtReleaseTitle.PlaceholderText = "Tiêu đề gói phát hành...";
        _txtReleaseTitle.Size = new Size(432, 24);
        _txtReleaseTitle.TabIndex = 5;

        btnCreateRelease.BackColor = Color.FromArgb(79, 70, 229);
        pnlPackBottom.SetColumnSpan(btnCreateRelease, 4);
        btnCreateRelease.Cursor = Cursors.Hand;
        btnCreateRelease.Dock = DockStyle.Fill;
        btnCreateRelease.FlatAppearance.BorderSize = 0;
        btnCreateRelease.FlatStyle = FlatStyle.Flat;
        btnCreateRelease.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        btnCreateRelease.ForeColor = Color.White;
        btnCreateRelease.Location = new Point(0, 77);
        btnCreateRelease.Margin = new Padding(0, 3, 0, 1);
        btnCreateRelease.Name = "btnCreateRelease";
        btnCreateRelease.Size = new Size(504, 36);
        btnCreateRelease.TabIndex = 6;
        btnCreateRelease.Text = "Đóng gói Release Package && Tự sinh Release Notes";
        btnCreateRelease.UseVisualStyleBackColor = false;
        btnCreateRelease.Click += BtnCreateRelease_Click;

        // grpReleases
        grpReleases.BackColor = Color.White;
        grpReleases.Controls.Add(_dgvReleases);
        grpReleases.Controls.Add(_txtReleaseNotes);
        grpReleases.Dock = DockStyle.Fill;
        grpReleases.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpReleases.Location = new Point(0, 0);
        grpReleases.Name = "grpReleases";
        grpReleases.Padding = new Padding(8);
        grpReleases.Size = new Size(714, 278);
        grpReleases.TabIndex = 0;
        grpReleases.TabStop = false;
        grpReleases.Text = "Danh sách Bản phát hành (Chọn 1 bản để Deploy xuống thẻ Server bên dưới)";

        // _dgvReleases
        _dgvReleases.AllowUserToAddRows = false;
        _dgvReleases.AllowUserToDeleteRows = false;
        _dgvReleases.AllowUserToResizeRows = false;
        relAltStyle.BackColor = Color.FromArgb(248, 250, 252);
        _dgvReleases.AlternatingRowsDefaultCellStyle = relAltStyle;
        _dgvReleases.AutoGenerateColumns = false;
        _dgvReleases.BackgroundColor = Color.White;
        _dgvReleases.BorderStyle = BorderStyle.FixedSingle;
        relHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        relHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
        relHeaderStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold, GraphicsUnit.Point);
        relHeaderStyle.ForeColor = Color.White;
        relHeaderStyle.Padding = new Padding(5, 0, 5, 0);
        relHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
        relHeaderStyle.SelectionForeColor = Color.White;
        _dgvReleases.ColumnHeadersDefaultCellStyle = relHeaderStyle;
        _dgvReleases.ColumnHeadersHeight = 34;
        _dgvReleases.Columns.AddRange(new DataGridViewColumn[] { colVer, colRelTitle, colBuild, colCnt, colStg, colRelSt });
        relDefaultStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        relDefaultStyle.BackColor = Color.White;
        relDefaultStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        relDefaultStyle.ForeColor = Color.FromArgb(15, 23, 42);
        relDefaultStyle.Padding = new Padding(5, 2, 5, 2);
        relDefaultStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        relDefaultStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        _dgvReleases.DefaultCellStyle = relDefaultStyle;
        _dgvReleases.Dock = DockStyle.Fill;
        _dgvReleases.EnableHeadersVisualStyles = false;
        _dgvReleases.GridColor = Color.FromArgb(226, 232, 240);
        _dgvReleases.Location = new Point(8, 25);
        _dgvReleases.MultiSelect = false;
        _dgvReleases.Name = "_dgvReleases";
        _dgvReleases.ReadOnly = true;
        _dgvReleases.RowHeadersVisible = false;
        _dgvReleases.RowTemplate.Height = 28;
        _dgvReleases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvReleases.Size = new Size(698, 171);
        _dgvReleases.TabIndex = 0;
        _dgvReleases.SelectionChanged += DgvReleases_SelectionChanged;

        colVer.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colVer.DataPropertyName = "VersionTag";
        colVer.HeaderText = "Version";
        colVer.Name = "colVer";
        colVer.ReadOnly = true;
        colVer.Width = 75;

        colRelTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRelTitle.DataPropertyName = "ReleaseTitle";
        colRelTitle.HeaderText = "Tiêu đề phát hành";
        colRelTitle.MinimumWidth = 150;
        colRelTitle.Name = "colTitle";
        colRelTitle.ReadOnly = true;

        colBuild.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colBuild.DataPropertyName = "BuildNumber";
        colBuild.HeaderText = "Build #";
        colBuild.Name = "colBuild";
        colBuild.ReadOnly = true;
        colBuild.Width = 73;

        colCnt.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colCnt.DataPropertyName = "IncludedItemsCount";
        colCnt.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter };
        colCnt.HeaderText = "Items";
        colCnt.Name = "colCnt";
        colCnt.ReadOnly = true;
        colCnt.Width = 63;

        colStg.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colStg.DataPropertyName = "PassedStaging";
        colStg.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter };
        colStg.HeaderText = "Qua STG?";
        colStg.Name = "colStg";
        colStg.ReadOnly = true;
        colStg.Width = 85;

        colRelSt.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colRelSt.DataPropertyName = "StatusText";
        colRelSt.HeaderText = "Trạng thái";
        colRelSt.Name = "colSt";
        colRelSt.ReadOnly = true;
        colRelSt.Width = 91;

        _txtReleaseNotes.BackColor = Color.FromArgb(248, 250, 252);
        _txtReleaseNotes.Dock = DockStyle.Bottom;
        _txtReleaseNotes.Font = new Font("Consolas", 8.8F, FontStyle.Regular, GraphicsUnit.Point);
        _txtReleaseNotes.Location = new Point(8, 196);
        _txtReleaseNotes.Multiline = true;
        _txtReleaseNotes.Name = "_txtReleaseNotes";
        _txtReleaseNotes.ReadOnly = true;
        _txtReleaseNotes.ScrollBars = ScrollBars.Vertical;
        _txtReleaseNotes.Size = new Size(698, 74);
        _txtReleaseNotes.TabIndex = 1;

        // bottomSplit
        bottomSplit.BackColor = Color.FromArgb(226, 232, 240);
        bottomSplit.Dock = DockStyle.Fill;
        bottomSplit.Location = new Point(0, 0);
        bottomSplit.Name = "bottomSplit";
        bottomSplit.Panel1.BackColor = Color.FromArgb(248, 250, 252);
        bottomSplit.Panel1.Controls.Add(grpServers);
        bottomSplit.Panel1MinSize = 450;
        bottomSplit.Panel2.BackColor = Color.FromArgb(248, 250, 252);
        bottomSplit.Panel2.Controls.Add(grpHistory);
        bottomSplit.Panel2MinSize = 360;
        bottomSplit.Size = new Size(1240, 334);
        bottomSplit.SplitterDistance = 682;
        bottomSplit.SplitterWidth = 6;
        bottomSplit.TabIndex = 0;

        // grpServers
        grpServers.BackColor = Color.White;
        grpServers.Controls.Add(_flpServerCards);
        grpServers.Controls.Add(_chkHotfixBypass);
        grpServers.Dock = DockStyle.Fill;
        grpServers.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpServers.Location = new Point(0, 0);
        grpServers.Name = "grpServers";
        grpServers.Padding = new Padding(8);
        grpServers.Size = new Size(682, 334);
        grpServers.TabIndex = 0;
        grpServers.TabStop = false;
        grpServers.Text = "Triển khai Server Environments (Quality Gate BR-11 && Emergency Rollback BR-12)";

        _chkHotfixBypass.Dock = DockStyle.Top;
        _chkHotfixBypass.Font = new Font("Segoe UI", 8.6F, FontStyle.Bold, GraphicsUnit.Point);
        _chkHotfixBypass.ForeColor = Color.FromArgb(220, 38, 38);
        _chkHotfixBypass.Location = new Point(8, 25);
        _chkHotfixBypass.Name = "_chkHotfixBypass";
        _chkHotfixBypass.Size = new Size(666, 26);
        _chkHotfixBypass.TabIndex = 1;
        _chkHotfixBypass.Text = "Cho phép Emergency Hotfix Bypass (chỉ bỏ qua Staging Gate khi gói có chứa hạng mục Hotfix)";
        _chkHotfixBypass.UseVisualStyleBackColor = true;

        _flpServerCards.AutoScroll = true;
        _flpServerCards.BackColor = Color.FromArgb(248, 250, 252);
        _flpServerCards.Dock = DockStyle.Fill;
        _flpServerCards.Location = new Point(8, 51);
        _flpServerCards.Name = "_flpServerCards";
        _flpServerCards.Padding = new Padding(4);
        _flpServerCards.Size = new Size(666, 275);
        _flpServerCards.TabIndex = 0;

        // grpHistory
        grpHistory.BackColor = Color.White;
        grpHistory.Controls.Add(_dgvDeployHistory);
        grpHistory.Dock = DockStyle.Fill;
        grpHistory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpHistory.Location = new Point(0, 0);
        grpHistory.Name = "grpHistory";
        grpHistory.Padding = new Padding(8);
        grpHistory.Size = new Size(552, 334);
        grpHistory.TabIndex = 0;
        grpHistory.TabStop = false;
        grpHistory.Text = "Nhật ký Triển khai && Rollback (DeploymentRecords)";

        // _dgvDeployHistory
        _dgvDeployHistory.AllowUserToAddRows = false;
        _dgvDeployHistory.AllowUserToDeleteRows = false;
        _dgvDeployHistory.AllowUserToResizeRows = false;
        depAltStyle.BackColor = Color.FromArgb(248, 250, 252);
        _dgvDeployHistory.AlternatingRowsDefaultCellStyle = depAltStyle;
        _dgvDeployHistory.AutoGenerateColumns = false;
        _dgvDeployHistory.BackgroundColor = Color.White;
        _dgvDeployHistory.BorderStyle = BorderStyle.FixedSingle;
        depHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        depHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
        depHeaderStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold, GraphicsUnit.Point);
        depHeaderStyle.ForeColor = Color.White;
        depHeaderStyle.Padding = new Padding(5, 0, 5, 0);
        depHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
        depHeaderStyle.SelectionForeColor = Color.White;
        _dgvDeployHistory.ColumnHeadersDefaultCellStyle = depHeaderStyle;
        _dgvDeployHistory.ColumnHeadersHeight = 34;
        _dgvDeployHistory.Columns.AddRange(new DataGridViewColumn[] { colTime, colEnv, colAct, colHistVer, colPrev, colLog });
        depDefaultStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        depDefaultStyle.BackColor = Color.White;
        depDefaultStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        depDefaultStyle.ForeColor = Color.FromArgb(15, 23, 42);
        depDefaultStyle.Padding = new Padding(5, 2, 5, 2);
        depDefaultStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        depDefaultStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        _dgvDeployHistory.DefaultCellStyle = depDefaultStyle;
        _dgvDeployHistory.Dock = DockStyle.Fill;
        _dgvDeployHistory.EnableHeadersVisualStyles = false;
        _dgvDeployHistory.GridColor = Color.FromArgb(226, 232, 240);
        _dgvDeployHistory.Location = new Point(8, 25);
        _dgvDeployHistory.MultiSelect = false;
        _dgvDeployHistory.Name = "_dgvDeployHistory";
        _dgvDeployHistory.ReadOnly = true;
        _dgvDeployHistory.RowHeadersVisible = false;
        _dgvDeployHistory.RowTemplate.Height = 28;
        _dgvDeployHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvDeployHistory.Size = new Size(536, 301);
        _dgvDeployHistory.TabIndex = 0;

        colTime.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colTime.DataPropertyName = "DeployedAt";
        colTime.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM HH:mm" };
        colTime.HeaderText = "Thời gian";
        colTime.Name = "colTime";
        colTime.ReadOnly = true;
        colTime.Width = 90;

        colEnv.DataPropertyName = "EnvironmentName";
        colEnv.HeaderText = "Server";
        colEnv.Name = "colEnv";
        colEnv.ReadOnly = true;
        colEnv.Width = 120;

        colAct.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colAct.DataPropertyName = "ActionTypeText";
        colAct.HeaderText = "Loại";
        colAct.Name = "colAct";
        colAct.ReadOnly = true;
        colAct.Width = 57;

        colHistVer.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colHistVer.DataPropertyName = "VersionTag";
        colHistVer.HeaderText = "Bản mới";
        colHistVer.Name = "colVer";
        colHistVer.ReadOnly = true;
        colHistVer.Width = 80;

        colPrev.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colPrev.DataPropertyName = "PreviousVersionTag";
        colPrev.HeaderText = "Bản cũ";
        colPrev.Name = "colPrev";
        colPrev.ReadOnly = true;
        colPrev.Width = 71;

        colLog.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colLog.DataPropertyName = "DeploymentLog";
        colLog.HeaderText = "Chi tiết Log";
        colLog.MinimumWidth = 150;
        colLog.Name = "colLog";
        colLog.ReadOnly = true;

        // tabWorklog
        tabWorklog.BackColor = Color.FromArgb(248, 250, 252);
        tabWorklog.Controls.Add(splitWorklog);
        tabWorklog.Location = new Point(4, 26);
        tabWorklog.Name = "tabWorklog";
        tabWorklog.Padding = new Padding(8);
        tabWorklog.Size = new Size(1256, 634);
        tabWorklog.TabIndex = 1;
        tabWorklog.Text = "2. Ghi nhận Giờ công Worklog & Khấu trừ Ngân sách Dự án";

        // splitWorklog
        splitWorklog.BackColor = Color.FromArgb(226, 232, 240);
        splitWorklog.Dock = DockStyle.Fill;
        splitWorklog.Location = new Point(8, 8);
        splitWorklog.Name = "splitWorklog";
        splitWorklog.Panel1.BackColor = Color.FromArgb(248, 250, 252);
        splitWorklog.Panel1.Controls.Add(grpLog);
        splitWorklog.Panel1MinSize = 380;
        splitWorklog.Panel2.BackColor = Color.FromArgb(248, 250, 252);
        splitWorklog.Panel2.Controls.Add(grpWorklogGrid);
        splitWorklog.Panel2MinSize = 460;
        splitWorklog.Size = new Size(1240, 618);
        splitWorklog.SplitterDistance = 446;
        splitWorklog.SplitterWidth = 6;
        splitWorklog.TabIndex = 0;

        // grpLog
        grpLog.BackColor = Color.White;
        grpLog.Controls.Add(tlpWorklogForm);
        grpLog.Dock = DockStyle.Fill;
        grpLog.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpLog.Location = new Point(0, 0);
        grpLog.Name = "grpLog";
        grpLog.Padding = new Padding(12);
        grpLog.Size = new Size(446, 618);
        grpLog.TabIndex = 0;
        grpLog.TabStop = false;
        grpLog.Text = "Ghi nhận Giờ công && Khấu trừ Ngân sách (Transaction #4 — 5 bảng)";

        tlpWorklogForm.ColumnCount = 2;
        tlpWorklogForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tlpWorklogForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpWorklogForm.Controls.Add(lblWorklogTask, 0, 0);
        tlpWorklogForm.Controls.Add(_cboWorklogTask, 1, 0);
        tlpWorklogForm.Controls.Add(lblWorklogDev, 0, 1);
        tlpWorklogForm.Controls.Add(_cboWorklogDev, 1, 1);
        tlpWorklogForm.Controls.Add(lblWorkDate, 0, 2);
        tlpWorklogForm.Controls.Add(_dtpWorkDate, 1, 2);
        tlpWorklogForm.Controls.Add(lblWorkHours, 0, 3);
        tlpWorklogForm.Controls.Add(_numWorkHours, 1, 3);
        tlpWorklogForm.Controls.Add(lblWorkNote, 0, 4);
        tlpWorklogForm.Controls.Add(_txtWorkNote, 1, 4);
        tlpWorklogForm.Controls.Add(lblCostTitle, 0, 5);
        tlpWorklogForm.Controls.Add(_lblCostPreview, 1, 5);
        tlpWorklogForm.Controls.Add(btnLogWork, 0, 6);
        tlpWorklogForm.Dock = DockStyle.Fill;
        tlpWorklogForm.Location = new Point(12, 29);
        tlpWorklogForm.Name = "tlpWorklogForm";
        tlpWorklogForm.RowCount = 7;
        tlpWorklogForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        tlpWorklogForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        tlpWorklogForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        tlpWorklogForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        tlpWorklogForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpWorklogForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tlpWorklogForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tlpWorklogForm.Size = new Size(422, 577);
        tlpWorklogForm.TabIndex = 0;

        lblWorklogTask.Anchor = AnchorStyles.Left;
        lblWorklogTask.AutoSize = true;
        lblWorklogTask.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblWorklogTask.Location = new Point(3, 10);
        lblWorklogTask.Name = "lblWorklogTask";
        lblWorklogTask.Size = new Size(92, 15);
        lblWorklogTask.TabIndex = 0;
        lblWorklogTask.Text = "Hạng mục Task:";

        _cboWorklogTask.DisplayMember = "DisplayPickLabel";
        _cboWorklogTask.Dock = DockStyle.Fill;
        _cboWorklogTask.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboWorklogTask.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        _cboWorklogTask.FormattingEnabled = true;
        _cboWorklogTask.Location = new Point(133, 4);
        _cboWorklogTask.Margin = new Padding(3, 4, 3, 4);
        _cboWorklogTask.Name = "_cboWorklogTask";
        _cboWorklogTask.Size = new Size(286, 23);
        _cboWorklogTask.TabIndex = 1;
        _cboWorklogTask.ValueMember = "WorkItemId";

        lblWorklogDev.Anchor = AnchorStyles.Left;
        lblWorklogDev.AutoSize = true;
        lblWorklogDev.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblWorklogDev.Location = new Point(3, 46);
        lblWorklogDev.Name = "lblWorklogDev";
        lblWorklogDev.Size = new Size(63, 15);
        lblWorklogDev.TabIndex = 2;
        lblWorklogDev.Text = "Developer:";

        _cboWorklogDev.DisplayMember = "DisplayLabel";
        _cboWorklogDev.Dock = DockStyle.Fill;
        _cboWorklogDev.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboWorklogDev.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        _cboWorklogDev.FormattingEnabled = true;
        _cboWorklogDev.Location = new Point(133, 40);
        _cboWorklogDev.Margin = new Padding(3, 4, 3, 4);
        _cboWorklogDev.Name = "_cboWorklogDev";
        _cboWorklogDev.Size = new Size(286, 23);
        _cboWorklogDev.TabIndex = 3;
        _cboWorklogDev.ValueMember = "DeveloperId";
        _cboWorklogDev.SelectedIndexChanged += CboWorklogDev_SelectedIndexChanged;

        lblWorkDate.Anchor = AnchorStyles.Left;
        lblWorkDate.AutoSize = true;
        lblWorkDate.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblWorkDate.Location = new Point(3, 82);
        lblWorkDate.Name = "lblWorkDate";
        lblWorkDate.Size = new Size(85, 15);
        lblWorkDate.TabIndex = 4;
        lblWorkDate.Text = "Ngày làm việc:";

        _dtpWorkDate.CustomFormat = "dd/MM/yyyy";
        _dtpWorkDate.Dock = DockStyle.Fill;
        _dtpWorkDate.Font = new Font("Segoe UI", 9.2F, FontStyle.Regular, GraphicsUnit.Point);
        _dtpWorkDate.Format = DateTimePickerFormat.Custom;
        _dtpWorkDate.Location = new Point(133, 76);
        _dtpWorkDate.Margin = new Padding(3, 4, 3, 4);
        _dtpWorkDate.Name = "_dtpWorkDate";
        _dtpWorkDate.Size = new Size(286, 24);
        _dtpWorkDate.TabIndex = 5;

        lblWorkHours.Anchor = AnchorStyles.Left;
        lblWorkHours.AutoSize = true;
        lblWorkHours.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblWorkHours.Location = new Point(3, 118);
        lblWorkHours.Name = "lblWorkHours";
        lblWorkHours.Size = new Size(64, 15);
        lblWorkHours.TabIndex = 6;
        lblWorkHours.Text = "Số giờ (h):";

        _numWorkHours.DecimalPlaces = 1;
        _numWorkHours.Dock = DockStyle.Fill;
        _numWorkHours.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        _numWorkHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        _numWorkHours.Location = new Point(133, 112);
        _numWorkHours.Margin = new Padding(3, 4, 3, 4);
        _numWorkHours.Maximum = new decimal(new int[] { 16, 0, 0, 0 });
        _numWorkHours.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
        _numWorkHours.Name = "_numWorkHours";
        _numWorkHours.Size = new Size(286, 24);
        _numWorkHours.TabIndex = 7;
        _numWorkHours.Value = new decimal(new int[] { 4, 0, 0, 0 });
        _numWorkHours.ValueChanged += NumWorkHours_ValueChanged;

        lblWorkNote.Anchor = AnchorStyles.Left;
        lblWorkNote.AutoSize = true;
        lblWorkNote.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblWorkNote.Location = new Point(3, 310);
        lblWorkNote.Name = "lblWorkNote";
        lblWorkNote.Size = new Size(59, 15);
        lblWorkNote.TabIndex = 8;
        lblWorkNote.Text = "Nội dung:";

        _txtWorkNote.Dock = DockStyle.Fill;
        _txtWorkNote.Font = new Font("Segoe UI", 9.2F, FontStyle.Regular, GraphicsUnit.Point);
        _txtWorkNote.Location = new Point(133, 148);
        _txtWorkNote.Margin = new Padding(3, 4, 3, 6);
        _txtWorkNote.Multiline = true;
        _txtWorkNote.Name = "_txtWorkNote";
        _txtWorkNote.PlaceholderText = "Mô tả công việc thực hiện...";
        _txtWorkNote.ScrollBars = ScrollBars.Vertical;
        _txtWorkNote.Size = new Size(286, 337);
        _txtWorkNote.TabIndex = 9;

        lblCostTitle.Anchor = AnchorStyles.Left;
        lblCostTitle.AutoSize = true;
        lblCostTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblCostTitle.Location = new Point(3, 504);
        lblCostTitle.Name = "lblCostTitle";
        lblCostTitle.Size = new Size(105, 15);
        lblCostTitle.TabIndex = 10;
        lblCostTitle.Text = "Chi phí phát sinh:";

        _lblCostPreview.Dock = DockStyle.Fill;
        _lblCostPreview.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        _lblCostPreview.ForeColor = Color.FromArgb(5, 150, 105);
        _lblCostPreview.Location = new Point(133, 491);
        _lblCostPreview.Name = "_lblCostPreview";
        _lblCostPreview.Size = new Size(286, 42);
        _lblCostPreview.TabIndex = 11;
        _lblCostPreview.Text = "Chi phí dự kiến: 0 VNĐ";
        _lblCostPreview.TextAlign = ContentAlignment.MiddleLeft;
        _lblCostPreview.UseMnemonic = false;

        btnLogWork.BackColor = Color.FromArgb(5, 150, 105);
        tlpWorklogForm.SetColumnSpan(btnLogWork, 2);
        btnLogWork.Cursor = Cursors.Hand;
        btnLogWork.Dock = DockStyle.Fill;
        btnLogWork.FlatAppearance.BorderSize = 0;
        btnLogWork.FlatStyle = FlatStyle.Flat;
        btnLogWork.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        btnLogWork.ForeColor = Color.White;
        btnLogWork.Location = new Point(0, 537);
        btnLogWork.Margin = new Padding(0, 4, 0, 2);
        btnLogWork.Name = "btnLogWork";
        btnLogWork.Size = new Size(422, 38);
        btnLogWork.TabIndex = 12;
        btnLogWork.Text = "Lưu Worklog && Trừ Ngân sách (Transaction)";
        btnLogWork.UseVisualStyleBackColor = false;
        btnLogWork.Click += BtnLogWork_Click;

        // grpWorklogGrid
        grpWorklogGrid.BackColor = Color.White;
        grpWorklogGrid.Controls.Add(_dgvWorkLogs);
        grpWorklogGrid.Dock = DockStyle.Fill;
        grpWorklogGrid.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpWorklogGrid.Location = new Point(0, 0);
        grpWorklogGrid.Name = "grpWorklogGrid";
        grpWorklogGrid.Padding = new Padding(8);
        grpWorklogGrid.Size = new Size(788, 618);
        grpWorklogGrid.TabIndex = 0;
        grpWorklogGrid.TabStop = false;
        grpWorklogGrid.Text = "Nhật ký Giờ công && Chi phí Nhân sự của Dự án";

        // _dgvWorkLogs
        _dgvWorkLogs.AllowUserToAddRows = false;
        _dgvWorkLogs.AllowUserToDeleteRows = false;
        _dgvWorkLogs.AllowUserToResizeRows = false;
        wlAltStyle.BackColor = Color.FromArgb(248, 250, 252);
        _dgvWorkLogs.AlternatingRowsDefaultCellStyle = wlAltStyle;
        _dgvWorkLogs.AutoGenerateColumns = false;
        _dgvWorkLogs.BackgroundColor = Color.White;
        _dgvWorkLogs.BorderStyle = BorderStyle.FixedSingle;
        wlHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        wlHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
        wlHeaderStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold, GraphicsUnit.Point);
        wlHeaderStyle.ForeColor = Color.White;
        wlHeaderStyle.Padding = new Padding(5, 0, 5, 0);
        wlHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
        wlHeaderStyle.SelectionForeColor = Color.White;
        _dgvWorkLogs.ColumnHeadersDefaultCellStyle = wlHeaderStyle;
        _dgvWorkLogs.ColumnHeadersHeight = 34;
        _dgvWorkLogs.Columns.AddRange(new DataGridViewColumn[] { colWlDate, colWlKey, colWlDev, colWlHrs, colWlRate, colWlCost, colWlNote });
        wlDefaultStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        wlDefaultStyle.BackColor = Color.White;
        wlDefaultStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        wlDefaultStyle.ForeColor = Color.FromArgb(15, 23, 42);
        wlDefaultStyle.Padding = new Padding(5, 2, 5, 2);
        wlDefaultStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        wlDefaultStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        _dgvWorkLogs.DefaultCellStyle = wlDefaultStyle;
        _dgvWorkLogs.Dock = DockStyle.Fill;
        _dgvWorkLogs.EnableHeadersVisualStyles = false;
        _dgvWorkLogs.GridColor = Color.FromArgb(226, 232, 240);
        _dgvWorkLogs.Location = new Point(8, 25);
        _dgvWorkLogs.MultiSelect = false;
        _dgvWorkLogs.Name = "_dgvWorkLogs";
        _dgvWorkLogs.ReadOnly = true;
        _dgvWorkLogs.RowHeadersVisible = false;
        _dgvWorkLogs.RowTemplate.Height = 28;
        _dgvWorkLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvWorkLogs.Size = new Size(772, 585);
        _dgvWorkLogs.TabIndex = 0;

        colWlDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colWlDate.DataPropertyName = "WorkDate";
        colWlDate.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" };
        colWlDate.HeaderText = "Ngày";
        colWlDate.Name = "colDate";
        colWlDate.ReadOnly = true;
        colWlDate.Width = 63;

        colWlKey.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colWlKey.DataPropertyName = "ItemKey";
        colWlKey.HeaderText = "Mã Task";
        colWlKey.Name = "colKey";
        colWlKey.ReadOnly = true;
        colWlKey.Width = 78;

        colWlDev.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colWlDev.DataPropertyName = "DeveloperName";
        colWlDev.HeaderText = "Developer";
        colWlDev.Name = "colDev";
        colWlDev.ReadOnly = true;
        colWlDev.Width = 91;

        colWlHrs.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colWlHrs.DataPropertyName = "HoursSpent";
        colWlHrs.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" };
        colWlHrs.HeaderText = "Số giờ";
        colWlHrs.Name = "colHrs";
        colWlHrs.ReadOnly = true;
        colWlHrs.Width = 68;

        colWlRate.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colWlRate.DataPropertyName = "HourlyRateSnapshot";
        colWlRate.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" };
        colWlRate.HeaderText = "Đơn giá/h";
        colWlRate.Name = "colRate";
        colWlRate.ReadOnly = true;
        colWlRate.Width = 88;

        colWlCost.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colWlCost.DataPropertyName = "CostAmount";
        colWlCost.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" };
        colWlCost.HeaderText = "Thành tiền (đ)";
        colWlCost.Name = "colCost";
        colWlCost.ReadOnly = true;
        colWlCost.Width = 109;

        colWlNote.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colWlNote.DataPropertyName = "WorkNote";
        colWlNote.HeaderText = "Ghi chú công việc";
        colWlNote.MinimumWidth = 160;
        colWlNote.Name = "colNote";
        colWlNote.ReadOnly = true;

        // UcReleaseAndCosting
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(_subTabs);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        Name = "UcReleaseAndCosting";
        Padding = new Padding(8);
        Size = new Size(1280, 680);

        _subTabs.ResumeLayout(false);
        tabRelease.ResumeLayout(false);
        mainSplit.Panel1.ResumeLayout(false);
        mainSplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)mainSplit).EndInit();
        mainSplit.ResumeLayout(false);
        topSplit.Panel1.ResumeLayout(false);
        topSplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)topSplit).EndInit();
        topSplit.ResumeLayout(false);
        grpPack.ResumeLayout(false);
        pnlPackBottom.ResumeLayout(false);
        pnlPackBottom.PerformLayout();
        grpReleases.ResumeLayout(false);
        grpReleases.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvReleases).EndInit();
        bottomSplit.Panel1.ResumeLayout(false);
        bottomSplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)bottomSplit).EndInit();
        bottomSplit.ResumeLayout(false);
        grpServers.ResumeLayout(false);
        grpHistory.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvDeployHistory).EndInit();
        tabWorklog.ResumeLayout(false);
        splitWorklog.Panel1.ResumeLayout(false);
        splitWorklog.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitWorklog).EndInit();
        splitWorklog.ResumeLayout(false);
        grpLog.ResumeLayout(false);
        tlpWorklogForm.ResumeLayout(false);
        tlpWorklogForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_numWorkHours).EndInit();
        grpWorklogGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvWorkLogs).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TabControl _subTabs;
    private TabPage tabRelease;
    private SplitContainer mainSplit;
    private SplitContainer topSplit;
    private GroupBox grpPack;
    private CheckedListBox _clbDoneItems;
    private TableLayoutPanel pnlPackBottom;
    private Label lblVersion;
    private TextBox _txtVersionTag;
    private Label lblBuild;
    private TextBox _txtBuildNumber;
    private Label lblReleaseTitle;
    private TextBox _txtReleaseTitle;
    private Button btnCreateRelease;
    private GroupBox grpReleases;
    private DataGridView _dgvReleases;
    private DataGridViewTextBoxColumn colVer;
    private DataGridViewTextBoxColumn colRelTitle;
    private DataGridViewTextBoxColumn colBuild;
    private DataGridViewTextBoxColumn colCnt;
    private DataGridViewTextBoxColumn colStg;
    private DataGridViewTextBoxColumn colRelSt;
    private TextBox _txtReleaseNotes;
    private SplitContainer bottomSplit;
    private GroupBox grpServers;
    private FlowLayoutPanel _flpServerCards;
    private CheckBox _chkHotfixBypass;
    private GroupBox grpHistory;
    private DataGridView _dgvDeployHistory;
    private DataGridViewTextBoxColumn colTime;
    private DataGridViewTextBoxColumn colEnv;
    private DataGridViewTextBoxColumn colAct;
    private DataGridViewTextBoxColumn colHistVer;
    private DataGridViewTextBoxColumn colPrev;
    private DataGridViewTextBoxColumn colLog;

    private TabPage tabWorklog;
    private SplitContainer splitWorklog;
    private GroupBox grpLog;
    private TableLayoutPanel tlpWorklogForm;
    private Label lblWorklogTask;
    private ComboBox _cboWorklogTask;
    private Label lblWorklogDev;
    private ComboBox _cboWorklogDev;
    private Label lblWorkDate;
    private DateTimePicker _dtpWorkDate;
    private Label lblWorkHours;
    private NumericUpDown _numWorkHours;
    private Label lblWorkNote;
    private TextBox _txtWorkNote;
    private Label lblCostTitle;
    private Label _lblCostPreview;
    private Button btnLogWork;
    private GroupBox grpWorklogGrid;
    private DataGridView _dgvWorkLogs;
    private DataGridViewTextBoxColumn colWlDate;
    private DataGridViewTextBoxColumn colWlKey;
    private DataGridViewTextBoxColumn colWlDev;
    private DataGridViewTextBoxColumn colWlHrs;
    private DataGridViewTextBoxColumn colWlRate;
    private DataGridViewTextBoxColumn colWlCost;
    private DataGridViewTextBoxColumn colWlNote;
}
