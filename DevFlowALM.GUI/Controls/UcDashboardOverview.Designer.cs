namespace DevFlowALM.GUI.Controls;

/// <summary>
/// Tệp Designer chuẩn Visual Studio WinForms cho Dashboard Tổng quan (TV3).
/// Toàn bộ Control tĩnh đều nằm trong InitializeComponent() để kéo–thả trực tiếp ở chế độ [Design].
/// </summary>
partial class UcDashboardOverview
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
        DataGridViewCellStyle depHeaderStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle depDefaultStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle depAltStyle = new DataGridViewCellStyle();

        tlpRoot = new TableLayoutPanel();
        tlpKpiRow = new TableLayoutPanel();
        pnlKpiBudget = new Panel();
        tlpKpiBudget = new TableLayoutPanel();
        pnlStripBudget = new Panel();
        lblBudgetTitle = new Label();
        _lblBudgetVal = new Label();
        _lblBudgetSub = new Label();
        _prgBudget = new ProgressBar();
        pnlKpiProgress = new Panel();
        tlpKpiProgress = new TableLayoutPanel();
        pnlStripProgress = new Panel();
        lblProgressTitle = new Label();
        _lblProgressVal = new Label();
        _lblProgressSub = new Label();
        _prgCompletion = new ProgressBar();
        pnlKpiSprint = new Panel();
        tlpKpiSprint = new TableLayoutPanel();
        pnlStripSprint = new Panel();
        lblSprintTitle = new Label();
        _lblSprintVal = new Label();
        _lblSprintSub = new Label();
        pnlKpiProd = new Panel();
        tlpKpiProd = new TableLayoutPanel();
        pnlStripProd = new Panel();
        lblProdTitle = new Label();
        _lblProdVal = new Label();
        _lblProdSub = new Label();
        grpEnv = new GroupBox();
        _flpEnvs = new FlowLayoutPanel();
        splitBottom = new SplitContainer();
        grpCap = new GroupBox();
        _dgvTeamCapacitySnapshot = new DataGridView();
        colDev = new DataGridViewTextBoxColumn();
        colRole = new DataGridViewTextBoxColumn();
        colAlloc = new DataGridViewTextBoxColumn();
        colMax = new DataGridViewTextBoxColumn();
        colPct = new DataGridViewTextBoxColumn();
        grpDep = new GroupBox();
        _dgvRecentDeploys = new DataGridView();
        colTime = new DataGridViewTextBoxColumn();
        colEnv = new DataGridViewTextBoxColumn();
        colAct = new DataGridViewTextBoxColumn();
        colVer = new DataGridViewTextBoxColumn();
        colBy = new DataGridViewTextBoxColumn();

        tlpRoot.SuspendLayout();
        tlpKpiRow.SuspendLayout();
        pnlKpiBudget.SuspendLayout();
        tlpKpiBudget.SuspendLayout();
        pnlKpiProgress.SuspendLayout();
        tlpKpiProgress.SuspendLayout();
        pnlKpiSprint.SuspendLayout();
        tlpKpiSprint.SuspendLayout();
        pnlKpiProd.SuspendLayout();
        tlpKpiProd.SuspendLayout();
        grpEnv.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitBottom).BeginInit();
        splitBottom.Panel1.SuspendLayout();
        splitBottom.Panel2.SuspendLayout();
        splitBottom.SuspendLayout();
        grpCap.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvTeamCapacitySnapshot).BeginInit();
        grpDep.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvRecentDeploys).BeginInit();
        SuspendLayout();

        // tlpRoot
        tlpRoot.ColumnCount = 1;
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpRoot.Controls.Add(tlpKpiRow, 0, 0);
        tlpRoot.Controls.Add(grpEnv, 0, 1);
        tlpRoot.Controls.Add(splitBottom, 0, 2);
        tlpRoot.Dock = DockStyle.Fill;
        tlpRoot.Location = new Point(12, 12);
        tlpRoot.Name = "tlpRoot";
        tlpRoot.RowCount = 3;
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 148F));
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 162F));
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpRoot.Size = new Size(1256, 656);
        tlpRoot.TabIndex = 0;

        // tlpKpiRow
        tlpKpiRow.ColumnCount = 4;
        tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpiRow.Controls.Add(pnlKpiBudget, 0, 0);
        tlpKpiRow.Controls.Add(pnlKpiProgress, 1, 0);
        tlpKpiRow.Controls.Add(pnlKpiSprint, 2, 0);
        tlpKpiRow.Controls.Add(pnlKpiProd, 3, 0);
        tlpKpiRow.Dock = DockStyle.Fill;
        tlpKpiRow.Location = new Point(0, 0);
        tlpKpiRow.Margin = new Padding(0, 0, 0, 8);
        tlpKpiRow.Name = "tlpKpiRow";
        tlpKpiRow.RowCount = 1;
        tlpKpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKpiRow.Size = new Size(1256, 140);
        tlpKpiRow.TabIndex = 0;

        // pnlKpiBudget
        pnlKpiBudget.BackColor = Color.White;
        pnlKpiBudget.BorderStyle = BorderStyle.FixedSingle;
        pnlKpiBudget.Controls.Add(tlpKpiBudget);
        pnlKpiBudget.Dock = DockStyle.Fill;
        pnlKpiBudget.Location = new Point(5, 5);
        pnlKpiBudget.Margin = new Padding(5);
        pnlKpiBudget.Name = "pnlKpiBudget";
        pnlKpiBudget.Size = new Size(304, 130);
        pnlKpiBudget.TabIndex = 0;

        tlpKpiBudget.ColumnCount = 1;
        tlpKpiBudget.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpKpiBudget.Controls.Add(pnlStripBudget, 0, 0);
        tlpKpiBudget.Controls.Add(lblBudgetTitle, 0, 1);
        tlpKpiBudget.Controls.Add(_lblBudgetVal, 0, 2);
        tlpKpiBudget.Controls.Add(_lblBudgetSub, 0, 3);
        tlpKpiBudget.Controls.Add(_prgBudget, 0, 4);
        tlpKpiBudget.Dock = DockStyle.Fill;
        tlpKpiBudget.Location = new Point(0, 0);
        tlpKpiBudget.Name = "tlpKpiBudget";
        tlpKpiBudget.Padding = new Padding(10, 6, 10, 8);
        tlpKpiBudget.RowCount = 5;
        tlpKpiBudget.RowStyles.Add(new RowStyle(SizeType.Absolute, 5F));
        tlpKpiBudget.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        tlpKpiBudget.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tlpKpiBudget.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKpiBudget.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
        tlpKpiBudget.Size = new Size(302, 128);
        tlpKpiBudget.TabIndex = 0;

        pnlStripBudget.BackColor = Color.FromArgb(5, 150, 105);
        pnlStripBudget.Dock = DockStyle.Fill;
        pnlStripBudget.Location = new Point(10, 6);
        pnlStripBudget.Margin = new Padding(0);
        pnlStripBudget.Name = "pnlStripBudget";
        pnlStripBudget.Size = new Size(282, 5);
        pnlStripBudget.TabIndex = 0;

        lblBudgetTitle.Dock = DockStyle.Fill;
        lblBudgetTitle.Font = new Font("Segoe UI", 8.3F, FontStyle.Bold, GraphicsUnit.Point);
        lblBudgetTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblBudgetTitle.Location = new Point(13, 11);
        lblBudgetTitle.Name = "lblBudgetTitle";
        lblBudgetTitle.Size = new Size(276, 22);
        lblBudgetTitle.TabIndex = 1;
        lblBudgetTitle.Text = "NGÂN SÁCH ĐÃ SỬ DỤNG";
        lblBudgetTitle.TextAlign = ContentAlignment.BottomLeft;

        _lblBudgetVal.Dock = DockStyle.Fill;
        _lblBudgetVal.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold, GraphicsUnit.Point);
        _lblBudgetVal.ForeColor = Color.FromArgb(15, 23, 42);
        _lblBudgetVal.Location = new Point(13, 33);
        _lblBudgetVal.Name = "_lblBudgetVal";
        _lblBudgetVal.Size = new Size(276, 34);
        _lblBudgetVal.TabIndex = 2;
        _lblBudgetVal.Text = "0 đ";
        _lblBudgetVal.TextAlign = ContentAlignment.MiddleLeft;

        _lblBudgetSub.Dock = DockStyle.Fill;
        _lblBudgetSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        _lblBudgetSub.ForeColor = Color.FromArgb(100, 116, 139);
        _lblBudgetSub.Location = new Point(13, 67);
        _lblBudgetSub.Name = "_lblBudgetSub";
        _lblBudgetSub.Size = new Size(276, 37);
        _lblBudgetSub.TabIndex = 3;
        _lblBudgetSub.UseMnemonic = false;

        _prgBudget.Dock = DockStyle.Fill;
        _prgBudget.Location = new Point(13, 107);
        _prgBudget.Name = "_prgBudget";
        _prgBudget.Size = new Size(276, 10);
        _prgBudget.TabIndex = 4;

        // pnlKpiProgress
        pnlKpiProgress.BackColor = Color.White;
        pnlKpiProgress.BorderStyle = BorderStyle.FixedSingle;
        pnlKpiProgress.Controls.Add(tlpKpiProgress);
        pnlKpiProgress.Dock = DockStyle.Fill;
        pnlKpiProgress.Location = new Point(319, 5);
        pnlKpiProgress.Margin = new Padding(5);
        pnlKpiProgress.Name = "pnlKpiProgress";
        pnlKpiProgress.Size = new Size(304, 130);
        pnlKpiProgress.TabIndex = 1;

        tlpKpiProgress.ColumnCount = 1;
        tlpKpiProgress.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpKpiProgress.Controls.Add(pnlStripProgress, 0, 0);
        tlpKpiProgress.Controls.Add(lblProgressTitle, 0, 1);
        tlpKpiProgress.Controls.Add(_lblProgressVal, 0, 2);
        tlpKpiProgress.Controls.Add(_lblProgressSub, 0, 3);
        tlpKpiProgress.Controls.Add(_prgCompletion, 0, 4);
        tlpKpiProgress.Dock = DockStyle.Fill;
        tlpKpiProgress.Location = new Point(0, 0);
        tlpKpiProgress.Name = "tlpKpiProgress";
        tlpKpiProgress.Padding = new Padding(10, 6, 10, 8);
        tlpKpiProgress.RowCount = 5;
        tlpKpiProgress.RowStyles.Add(new RowStyle(SizeType.Absolute, 5F));
        tlpKpiProgress.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        tlpKpiProgress.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tlpKpiProgress.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKpiProgress.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
        tlpKpiProgress.Size = new Size(302, 128);
        tlpKpiProgress.TabIndex = 0;

        pnlStripProgress.BackColor = Color.FromArgb(37, 99, 235);
        pnlStripProgress.Dock = DockStyle.Fill;
        pnlStripProgress.Location = new Point(10, 6);
        pnlStripProgress.Margin = new Padding(0);
        pnlStripProgress.Name = "pnlStripProgress";
        pnlStripProgress.Size = new Size(282, 5);
        pnlStripProgress.TabIndex = 0;

        lblProgressTitle.Dock = DockStyle.Fill;
        lblProgressTitle.Font = new Font("Segoe UI", 8.3F, FontStyle.Bold, GraphicsUnit.Point);
        lblProgressTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblProgressTitle.Location = new Point(13, 11);
        lblProgressTitle.Name = "lblProgressTitle";
        lblProgressTitle.Size = new Size(276, 22);
        lblProgressTitle.TabIndex = 1;
        lblProgressTitle.Text = "TIẾN ĐỘ HOÀN THÀNH WORK ITEMS";
        lblProgressTitle.TextAlign = ContentAlignment.BottomLeft;

        _lblProgressVal.Dock = DockStyle.Fill;
        _lblProgressVal.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold, GraphicsUnit.Point);
        _lblProgressVal.ForeColor = Color.FromArgb(15, 23, 42);
        _lblProgressVal.Location = new Point(13, 33);
        _lblProgressVal.Name = "_lblProgressVal";
        _lblProgressVal.Size = new Size(276, 34);
        _lblProgressVal.TabIndex = 2;
        _lblProgressVal.Text = "0 / 0 Items";
        _lblProgressVal.TextAlign = ContentAlignment.MiddleLeft;

        _lblProgressSub.Dock = DockStyle.Fill;
        _lblProgressSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        _lblProgressSub.ForeColor = Color.FromArgb(100, 116, 139);
        _lblProgressSub.Location = new Point(13, 67);
        _lblProgressSub.Name = "_lblProgressSub";
        _lblProgressSub.Size = new Size(276, 37);
        _lblProgressSub.TabIndex = 3;
        _lblProgressSub.UseMnemonic = false;

        _prgCompletion.Dock = DockStyle.Fill;
        _prgCompletion.Location = new Point(13, 107);
        _prgCompletion.Name = "_prgCompletion";
        _prgCompletion.Size = new Size(276, 10);
        _prgCompletion.TabIndex = 4;

        // pnlKpiSprint
        pnlKpiSprint.BackColor = Color.White;
        pnlKpiSprint.BorderStyle = BorderStyle.FixedSingle;
        pnlKpiSprint.Controls.Add(tlpKpiSprint);
        pnlKpiSprint.Dock = DockStyle.Fill;
        pnlKpiSprint.Location = new Point(633, 5);
        pnlKpiSprint.Margin = new Padding(5);
        pnlKpiSprint.Name = "pnlKpiSprint";
        pnlKpiSprint.Size = new Size(304, 130);
        pnlKpiSprint.TabIndex = 2;

        tlpKpiSprint.ColumnCount = 1;
        tlpKpiSprint.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpKpiSprint.Controls.Add(pnlStripSprint, 0, 0);
        tlpKpiSprint.Controls.Add(lblSprintTitle, 0, 1);
        tlpKpiSprint.Controls.Add(_lblSprintVal, 0, 2);
        tlpKpiSprint.Controls.Add(_lblSprintSub, 0, 3);
        tlpKpiSprint.Dock = DockStyle.Fill;
        tlpKpiSprint.Location = new Point(0, 0);
        tlpKpiSprint.Name = "tlpKpiSprint";
        tlpKpiSprint.Padding = new Padding(10, 6, 10, 8);
        tlpKpiSprint.RowCount = 4;
        tlpKpiSprint.RowStyles.Add(new RowStyle(SizeType.Absolute, 5F));
        tlpKpiSprint.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        tlpKpiSprint.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tlpKpiSprint.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKpiSprint.Size = new Size(302, 128);
        tlpKpiSprint.TabIndex = 0;

        pnlStripSprint.BackColor = Color.FromArgb(79, 70, 229);
        pnlStripSprint.Dock = DockStyle.Fill;
        pnlStripSprint.Location = new Point(10, 6);
        pnlStripSprint.Margin = new Padding(0);
        pnlStripSprint.Name = "pnlStripSprint";
        pnlStripSprint.Size = new Size(282, 5);
        pnlStripSprint.TabIndex = 0;

        lblSprintTitle.Dock = DockStyle.Fill;
        lblSprintTitle.Font = new Font("Segoe UI", 8.3F, FontStyle.Bold, GraphicsUnit.Point);
        lblSprintTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblSprintTitle.Location = new Point(13, 11);
        lblSprintTitle.Name = "lblSprintTitle";
        lblSprintTitle.Size = new Size(276, 22);
        lblSprintTitle.TabIndex = 1;
        lblSprintTitle.Text = "SPRINT ACTIVE && TẢI TEAM";
        lblSprintTitle.TextAlign = ContentAlignment.BottomLeft;

        _lblSprintVal.Dock = DockStyle.Fill;
        _lblSprintVal.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold, GraphicsUnit.Point);
        _lblSprintVal.ForeColor = Color.FromArgb(15, 23, 42);
        _lblSprintVal.Location = new Point(13, 33);
        _lblSprintVal.Name = "_lblSprintVal";
        _lblSprintVal.Size = new Size(276, 34);
        _lblSprintVal.TabIndex = 2;
        _lblSprintVal.Text = "0.0% Tải TB";
        _lblSprintVal.TextAlign = ContentAlignment.MiddleLeft;

        _lblSprintSub.Dock = DockStyle.Fill;
        _lblSprintSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        _lblSprintSub.ForeColor = Color.FromArgb(100, 116, 139);
        _lblSprintSub.Location = new Point(13, 67);
        _lblSprintSub.Name = "_lblSprintSub";
        _lblSprintSub.Size = new Size(276, 53);
        _lblSprintSub.TabIndex = 3;
        _lblSprintSub.UseMnemonic = false;

        // pnlKpiProd
        pnlKpiProd.BackColor = Color.White;
        pnlKpiProd.BorderStyle = BorderStyle.FixedSingle;
        pnlKpiProd.Controls.Add(tlpKpiProd);
        pnlKpiProd.Dock = DockStyle.Fill;
        pnlKpiProd.Location = new Point(947, 5);
        pnlKpiProd.Margin = new Padding(5);
        pnlKpiProd.Name = "pnlKpiProd";
        pnlKpiProd.Size = new Size(304, 130);
        pnlKpiProd.TabIndex = 3;

        tlpKpiProd.ColumnCount = 1;
        tlpKpiProd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpKpiProd.Controls.Add(pnlStripProd, 0, 0);
        tlpKpiProd.Controls.Add(lblProdTitle, 0, 1);
        tlpKpiProd.Controls.Add(_lblProdVal, 0, 2);
        tlpKpiProd.Controls.Add(_lblProdSub, 0, 3);
        tlpKpiProd.Dock = DockStyle.Fill;
        tlpKpiProd.Location = new Point(0, 0);
        tlpKpiProd.Name = "tlpKpiProd";
        tlpKpiProd.Padding = new Padding(10, 6, 10, 8);
        tlpKpiProd.RowCount = 4;
        tlpKpiProd.RowStyles.Add(new RowStyle(SizeType.Absolute, 5F));
        tlpKpiProd.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        tlpKpiProd.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tlpKpiProd.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKpiProd.Size = new Size(302, 128);
        tlpKpiProd.TabIndex = 0;

        pnlStripProd.BackColor = Color.FromArgb(217, 119, 6);
        pnlStripProd.Dock = DockStyle.Fill;
        pnlStripProd.Location = new Point(10, 6);
        pnlStripProd.Margin = new Padding(0);
        pnlStripProd.Name = "pnlStripProd";
        pnlStripProd.Size = new Size(282, 5);
        pnlStripProd.TabIndex = 0;

        lblProdTitle.Dock = DockStyle.Fill;
        lblProdTitle.Font = new Font("Segoe UI", 8.3F, FontStyle.Bold, GraphicsUnit.Point);
        lblProdTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblProdTitle.Location = new Point(13, 11);
        lblProdTitle.Name = "lblProdTitle";
        lblProdTitle.Size = new Size(276, 22);
        lblProdTitle.TabIndex = 1;
        lblProdTitle.Text = "PHIÊN BẢN PRODUCTION LIVE";
        lblProdTitle.TextAlign = ContentAlignment.BottomLeft;

        _lblProdVal.Dock = DockStyle.Fill;
        _lblProdVal.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold, GraphicsUnit.Point);
        _lblProdVal.ForeColor = Color.FromArgb(15, 23, 42);
        _lblProdVal.Location = new Point(13, 33);
        _lblProdVal.Name = "_lblProdVal";
        _lblProdVal.Size = new Size(276, 34);
        _lblProdVal.TabIndex = 2;
        _lblProdVal.Text = "(Chưa có)";
        _lblProdVal.TextAlign = ContentAlignment.MiddleLeft;

        _lblProdSub.Dock = DockStyle.Fill;
        _lblProdSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        _lblProdSub.ForeColor = Color.FromArgb(100, 116, 139);
        _lblProdSub.Location = new Point(13, 67);
        _lblProdSub.Name = "_lblProdSub";
        _lblProdSub.Size = new Size(276, 53);
        _lblProdSub.TabIndex = 3;
        _lblProdSub.UseMnemonic = false;

        // grpEnv
        grpEnv.BackColor = Color.White;
        grpEnv.Controls.Add(_flpEnvs);
        grpEnv.Dock = DockStyle.Fill;
        grpEnv.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpEnv.ForeColor = Color.FromArgb(15, 23, 42);
        grpEnv.Location = new Point(3, 151);
        grpEnv.Name = "grpEnv";
        grpEnv.Padding = new Padding(8);
        grpEnv.Size = new Size(1250, 156);
        grpEnv.TabIndex = 1;
        grpEnv.TabStop = false;
        grpEnv.Text = "Trạng thái Hạ tầng Máy chủ Dự án (DEV / STAGING / PRODUCTION)";

        _flpEnvs.AutoScroll = true;
        _flpEnvs.BackColor = Color.FromArgb(248, 250, 252);
        _flpEnvs.Dock = DockStyle.Fill;
        _flpEnvs.Location = new Point(8, 25);
        _flpEnvs.Name = "_flpEnvs";
        _flpEnvs.Padding = new Padding(4);
        _flpEnvs.Size = new Size(1234, 123);
        _flpEnvs.TabIndex = 0;
        _flpEnvs.WrapContents = false;

        // splitBottom
        splitBottom.BackColor = Color.FromArgb(226, 232, 240);
        splitBottom.Dock = DockStyle.Fill;
        splitBottom.Location = new Point(0, 318);
        splitBottom.Margin = new Padding(0, 8, 0, 0);
        splitBottom.Name = "splitBottom";
        splitBottom.Panel1.BackColor = Color.FromArgb(248, 250, 252);
        splitBottom.Panel1.Controls.Add(grpCap);
        splitBottom.Panel1MinSize = 320;
        splitBottom.Panel2.BackColor = Color.FromArgb(248, 250, 252);
        splitBottom.Panel2.Controls.Add(grpDep);
        splitBottom.Panel2MinSize = 320;
        splitBottom.Size = new Size(1256, 338);
        splitBottom.SplitterDistance = 600;
        splitBottom.SplitterWidth = 6;
        splitBottom.TabIndex = 2;

        // grpCap
        grpCap.BackColor = Color.White;
        grpCap.Controls.Add(_dgvTeamCapacitySnapshot);
        grpCap.Dock = DockStyle.Fill;
        grpCap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpCap.Location = new Point(0, 0);
        grpCap.Name = "grpCap";
        grpCap.Padding = new Padding(6);
        grpCap.Size = new Size(600, 338);
        grpCap.TabIndex = 0;
        grpCap.TabStop = false;
        grpCap.Text = "Phân bổ Capacity Đội ngũ (Sprint Active)";

        // _dgvTeamCapacitySnapshot
        _dgvTeamCapacitySnapshot.AllowUserToAddRows = false;
        _dgvTeamCapacitySnapshot.AllowUserToDeleteRows = false;
        _dgvTeamCapacitySnapshot.AllowUserToResizeRows = false;
        capAltStyle.BackColor = Color.FromArgb(248, 250, 252);
        _dgvTeamCapacitySnapshot.AlternatingRowsDefaultCellStyle = capAltStyle;
        _dgvTeamCapacitySnapshot.AutoGenerateColumns = false;
        _dgvTeamCapacitySnapshot.BackgroundColor = Color.White;
        _dgvTeamCapacitySnapshot.BorderStyle = BorderStyle.FixedSingle;
        capHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        capHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
        capHeaderStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold, GraphicsUnit.Point);
        capHeaderStyle.ForeColor = Color.White;
        capHeaderStyle.Padding = new Padding(5, 0, 5, 0);
        capHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
        capHeaderStyle.SelectionForeColor = Color.White;
        _dgvTeamCapacitySnapshot.ColumnHeadersDefaultCellStyle = capHeaderStyle;
        _dgvTeamCapacitySnapshot.ColumnHeadersHeight = 34;
        _dgvTeamCapacitySnapshot.Columns.AddRange(new DataGridViewColumn[] { colDev, colRole, colAlloc, colMax, colPct });
        capDefaultStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        capDefaultStyle.BackColor = Color.White;
        capDefaultStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        capDefaultStyle.ForeColor = Color.FromArgb(15, 23, 42);
        capDefaultStyle.Padding = new Padding(5, 2, 5, 2);
        capDefaultStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        capDefaultStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        _dgvTeamCapacitySnapshot.DefaultCellStyle = capDefaultStyle;
        _dgvTeamCapacitySnapshot.Dock = DockStyle.Fill;
        _dgvTeamCapacitySnapshot.EnableHeadersVisualStyles = false;
        _dgvTeamCapacitySnapshot.GridColor = Color.FromArgb(226, 232, 240);
        _dgvTeamCapacitySnapshot.Location = new Point(6, 23);
        _dgvTeamCapacitySnapshot.MultiSelect = false;
        _dgvTeamCapacitySnapshot.Name = "_dgvTeamCapacitySnapshot";
        _dgvTeamCapacitySnapshot.ReadOnly = true;
        _dgvTeamCapacitySnapshot.RowHeadersVisible = false;
        _dgvTeamCapacitySnapshot.RowTemplate.Height = 28;
        _dgvTeamCapacitySnapshot.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvTeamCapacitySnapshot.Size = new Size(588, 309);
        _dgvTeamCapacitySnapshot.TabIndex = 0;

        colDev.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colDev.DataPropertyName = "DeveloperName";
        colDev.HeaderText = "Developer";
        colDev.MinimumWidth = 130;
        colDev.Name = "colDev";
        colDev.ReadOnly = true;

        colRole.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colRole.DataPropertyName = "RoleText";
        colRole.HeaderText = "Vai trò";
        colRole.Name = "colRole";
        colRole.ReadOnly = true;
        colRole.Width = 72;

        colAlloc.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colAlloc.DataPropertyName = "AllocatedHours";
        colAlloc.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" };
        colAlloc.HeaderText = "Đã giao (h)";
        colAlloc.Name = "colAlloc";
        colAlloc.ReadOnly = true;
        colAlloc.Width = 92;

        colMax.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colMax.DataPropertyName = "MaxCapacityHours";
        colMax.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" };
        colMax.HeaderText = "Tối đa (h)";
        colMax.Name = "colMax";
        colMax.ReadOnly = true;
        colMax.Width = 86;

        colPct.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colPct.DataPropertyName = "LoadPercentage";
        colPct.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.0'%'" };
        colPct.HeaderText = "% Tải";
        colPct.Name = "colPct";
        colPct.ReadOnly = true;
        colPct.Width = 62;

        // grpDep
        grpDep.BackColor = Color.White;
        grpDep.Controls.Add(_dgvRecentDeploys);
        grpDep.Dock = DockStyle.Fill;
        grpDep.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpDep.Location = new Point(0, 0);
        grpDep.Name = "grpDep";
        grpDep.Padding = new Padding(6);
        grpDep.Size = new Size(650, 338);
        grpDep.TabIndex = 0;
        grpDep.TabStop = false;
        grpDep.Text = "Lịch sử Triển khai && Rollback Gần đây";

        // _dgvRecentDeploys
        _dgvRecentDeploys.AllowUserToAddRows = false;
        _dgvRecentDeploys.AllowUserToDeleteRows = false;
        _dgvRecentDeploys.AllowUserToResizeRows = false;
        depAltStyle.BackColor = Color.FromArgb(248, 250, 252);
        _dgvRecentDeploys.AlternatingRowsDefaultCellStyle = depAltStyle;
        _dgvRecentDeploys.AutoGenerateColumns = false;
        _dgvRecentDeploys.BackgroundColor = Color.White;
        _dgvRecentDeploys.BorderStyle = BorderStyle.FixedSingle;
        depHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        depHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
        depHeaderStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold, GraphicsUnit.Point);
        depHeaderStyle.ForeColor = Color.White;
        depHeaderStyle.Padding = new Padding(5, 0, 5, 0);
        depHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
        depHeaderStyle.SelectionForeColor = Color.White;
        _dgvRecentDeploys.ColumnHeadersDefaultCellStyle = depHeaderStyle;
        _dgvRecentDeploys.ColumnHeadersHeight = 34;
        _dgvRecentDeploys.Columns.AddRange(new DataGridViewColumn[] { colTime, colEnv, colAct, colVer, colBy });
        depDefaultStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        depDefaultStyle.BackColor = Color.White;
        depDefaultStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        depDefaultStyle.ForeColor = Color.FromArgb(15, 23, 42);
        depDefaultStyle.Padding = new Padding(5, 2, 5, 2);
        depDefaultStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        depDefaultStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        _dgvRecentDeploys.DefaultCellStyle = depDefaultStyle;
        _dgvRecentDeploys.Dock = DockStyle.Fill;
        _dgvRecentDeploys.EnableHeadersVisualStyles = false;
        _dgvRecentDeploys.GridColor = Color.FromArgb(226, 232, 240);
        _dgvRecentDeploys.Location = new Point(6, 23);
        _dgvRecentDeploys.MultiSelect = false;
        _dgvRecentDeploys.Name = "_dgvRecentDeploys";
        _dgvRecentDeploys.ReadOnly = true;
        _dgvRecentDeploys.RowHeadersVisible = false;
        _dgvRecentDeploys.RowTemplate.Height = 28;
        _dgvRecentDeploys.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvRecentDeploys.Size = new Size(638, 309);
        _dgvRecentDeploys.TabIndex = 0;

        colTime.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colTime.DataPropertyName = "DeployedAt";
        colTime.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" };
        colTime.HeaderText = "Thời gian";
        colTime.Name = "colTime";
        colTime.ReadOnly = true;
        colTime.Width = 90;

        colEnv.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colEnv.DataPropertyName = "EnvironmentName";
        colEnv.HeaderText = "Môi trường";
        colEnv.Name = "colEnv";
        colEnv.ReadOnly = true;
        colEnv.Width = 100;

        colAct.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colAct.DataPropertyName = "ActionTypeText";
        colAct.HeaderText = "Hành động";
        colAct.Name = "colAct";
        colAct.ReadOnly = true;
        colAct.Width = 98;

        colVer.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        colVer.DataPropertyName = "VersionTag";
        colVer.HeaderText = "Phiên bản";
        colVer.Name = "colVer";
        colVer.ReadOnly = true;
        colVer.Width = 88;

        colBy.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colBy.DataPropertyName = "DeployedBy";
        colBy.HeaderText = "Thực hiện";
        colBy.MinimumWidth = 100;
        colBy.Name = "colBy";
        colBy.ReadOnly = true;

        // UcDashboardOverview
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(tlpRoot);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        Name = "UcDashboardOverview";
        Padding = new Padding(12);
        Size = new Size(1280, 680);

        tlpRoot.ResumeLayout(false);
        tlpKpiRow.ResumeLayout(false);
        pnlKpiBudget.ResumeLayout(false);
        tlpKpiBudget.ResumeLayout(false);
        pnlKpiProgress.ResumeLayout(false);
        tlpKpiProgress.ResumeLayout(false);
        pnlKpiSprint.ResumeLayout(false);
        tlpKpiSprint.ResumeLayout(false);
        pnlKpiProd.ResumeLayout(false);
        tlpKpiProd.ResumeLayout(false);
        grpEnv.ResumeLayout(false);
        splitBottom.Panel1.ResumeLayout(false);
        splitBottom.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitBottom).EndInit();
        splitBottom.ResumeLayout(false);
        grpCap.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvTeamCapacitySnapshot).EndInit();
        grpDep.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvRecentDeploys).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel tlpRoot;
    private TableLayoutPanel tlpKpiRow;
    private Panel pnlKpiBudget;
    private TableLayoutPanel tlpKpiBudget;
    private Panel pnlStripBudget;
    private Label lblBudgetTitle;
    private Label _lblBudgetVal;
    private Label _lblBudgetSub;
    private ProgressBar _prgBudget;
    private Panel pnlKpiProgress;
    private TableLayoutPanel tlpKpiProgress;
    private Panel pnlStripProgress;
    private Label lblProgressTitle;
    private Label _lblProgressVal;
    private Label _lblProgressSub;
    private ProgressBar _prgCompletion;
    private Panel pnlKpiSprint;
    private TableLayoutPanel tlpKpiSprint;
    private Panel pnlStripSprint;
    private Label lblSprintTitle;
    private Label _lblSprintVal;
    private Label _lblSprintSub;
    private Panel pnlKpiProd;
    private TableLayoutPanel tlpKpiProd;
    private Panel pnlStripProd;
    private Label lblProdTitle;
    private Label _lblProdVal;
    private Label _lblProdSub;
    private GroupBox grpEnv;
    private FlowLayoutPanel _flpEnvs;
    private SplitContainer splitBottom;
    private GroupBox grpCap;
    private DataGridView _dgvTeamCapacitySnapshot;
    private DataGridViewTextBoxColumn colDev;
    private DataGridViewTextBoxColumn colRole;
    private DataGridViewTextBoxColumn colAlloc;
    private DataGridViewTextBoxColumn colMax;
    private DataGridViewTextBoxColumn colPct;
    private GroupBox grpDep;
    private DataGridView _dgvRecentDeploys;
    private DataGridViewTextBoxColumn colTime;
    private DataGridViewTextBoxColumn colEnv;
    private DataGridViewTextBoxColumn colAct;
    private DataGridViewTextBoxColumn colVer;
    private DataGridViewTextBoxColumn colBy;
}
