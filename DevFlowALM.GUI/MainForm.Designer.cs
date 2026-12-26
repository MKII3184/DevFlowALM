using DevFlowALM.GUI.Controls;

namespace DevFlowALM.GUI;

/// <summary>
/// Tệp Designer chuẩn Visual Studio WinForms của cửa sổ chính MainForm.
/// Toàn bộ Header, TabControl và 4 UserControl đều khai báo trực tiếp trong InitializeComponent()
/// để mở [Design] kéo–thả và xem trực quan ngay trong Visual Studio.
/// </summary>
partial class MainForm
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

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        tlpHeader = new TableLayoutPanel();
        tlpBrand = new TableLayoutPanel();
        lblBrandTitle = new Label();
        lblBrandSub = new Label();
        tlpProjectBox = new TableLayoutPanel();
        lblProjectLabel = new Label();
        _cboActiveProject = new ComboBox();
        tlpOperatorBox = new TableLayoutPanel();
        lblOperatorLabel = new Label();
        _cboOperator = new ComboBox();
        tlpBudgetBox = new TableLayoutPanel();
        _lblHeaderBudget = new Label();
        _prgHeaderBudget = new ProgressBar();
        _lblProdBadge = new Label();
        btnRefresh = new Button();
        _tabMain = new TabControl();
        tabDashboard = new TabPage();
        _ucDashboard = new UcDashboardOverview();
        tabProjectBacklog = new TabPage();
        _ucProjectBacklog = new UcProjectAndBacklog();
        tabSprintKanban = new TabPage();
        _ucSprintKanban = new UcSprintAndKanban();
        tabReleaseCosting = new TabPage();
        _ucReleaseCosting = new UcReleaseAndCosting();

        pnlHeader.SuspendLayout();
        tlpHeader.SuspendLayout();
        tlpBrand.SuspendLayout();
        tlpProjectBox.SuspendLayout();
        tlpOperatorBox.SuspendLayout();
        tlpBudgetBox.SuspendLayout();
        _tabMain.SuspendLayout();
        tabDashboard.SuspendLayout();
        tabProjectBacklog.SuspendLayout();
        tabSprintKanban.SuspendLayout();
        tabReleaseCosting.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
        pnlHeader.Controls.Add(tlpHeader);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(12, 8, 12, 8);
        pnlHeader.Size = new Size(1340, 76);
        pnlHeader.TabIndex = 1;

        // tlpHeader
        tlpHeader.BackColor = Color.FromArgb(15, 23, 42);
        tlpHeader.ColumnCount = 6;
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 275F));
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 102F));
        tlpHeader.Controls.Add(tlpBrand, 0, 0);
        tlpHeader.Controls.Add(tlpProjectBox, 1, 0);
        tlpHeader.Controls.Add(tlpOperatorBox, 2, 0);
        tlpHeader.Controls.Add(tlpBudgetBox, 3, 0);
        tlpHeader.Controls.Add(_lblProdBadge, 4, 0);
        tlpHeader.Controls.Add(btnRefresh, 5, 0);
        tlpHeader.Dock = DockStyle.Fill;
        tlpHeader.Location = new Point(12, 8);
        tlpHeader.Name = "tlpHeader";
        tlpHeader.RowCount = 1;
        tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpHeader.Size = new Size(1316, 60);
        tlpHeader.TabIndex = 0;

        // tlpBrand
        tlpBrand.ColumnCount = 1;
        tlpBrand.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpBrand.Controls.Add(lblBrandTitle, 0, 0);
        tlpBrand.Controls.Add(lblBrandSub, 0, 1);
        tlpBrand.Dock = DockStyle.Fill;
        tlpBrand.Location = new Point(3, 3);
        tlpBrand.Name = "tlpBrand";
        tlpBrand.RowCount = 2;
        tlpBrand.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        tlpBrand.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        tlpBrand.Size = new Size(269, 54);
        tlpBrand.TabIndex = 0;

        lblBrandTitle.Dock = DockStyle.Fill;
        lblBrandTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        lblBrandTitle.ForeColor = Color.FromArgb(56, 189, 248);
        lblBrandTitle.Location = new Point(3, 0);
        lblBrandTitle.Name = "lblBrandTitle";
        lblBrandTitle.Size = new Size(263, 31);
        lblBrandTitle.TabIndex = 0;
        lblBrandTitle.Text = "DEVFLOW ALM";
        lblBrandTitle.TextAlign = ContentAlignment.BottomLeft;

        lblBrandSub.Dock = DockStyle.Fill;
        lblBrandSub.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
        lblBrandSub.ForeColor = Color.FromArgb(148, 163, 184);
        lblBrandSub.Location = new Point(3, 31);
        lblBrandSub.Name = "lblBrandSub";
        lblBrandSub.Size = new Size(263, 23);
        lblBrandSub.TabIndex = 1;
        lblBrandSub.Text = "3-Layer • DI • Async • ACID Transactions";
        lblBrandSub.TextAlign = ContentAlignment.TopLeft;

        // tlpProjectBox
        tlpProjectBox.ColumnCount = 1;
        tlpProjectBox.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpProjectBox.Controls.Add(lblProjectLabel, 0, 0);
        tlpProjectBox.Controls.Add(_cboActiveProject, 0, 1);
        tlpProjectBox.Dock = DockStyle.Fill;
        tlpProjectBox.Location = new Point(278, 3);
        tlpProjectBox.Name = "tlpProjectBox";
        tlpProjectBox.Padding = new Padding(4, 0, 8, 0);
        tlpProjectBox.RowCount = 2;
        tlpProjectBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tlpProjectBox.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpProjectBox.Size = new Size(284, 54);
        tlpProjectBox.TabIndex = 1;

        lblProjectLabel.Dock = DockStyle.Fill;
        lblProjectLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblProjectLabel.ForeColor = Color.FromArgb(203, 213, 225);
        lblProjectLabel.Location = new Point(7, 0);
        lblProjectLabel.Name = "lblProjectLabel";
        lblProjectLabel.Size = new Size(266, 20);
        lblProjectLabel.TabIndex = 0;
        lblProjectLabel.Text = "Dự án đang chọn:";

        _cboActiveProject.DisplayMember = "DisplayLabel";
        _cboActiveProject.Dock = DockStyle.Fill;
        _cboActiveProject.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboActiveProject.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold, GraphicsUnit.Point);
        _cboActiveProject.FormattingEnabled = true;
        _cboActiveProject.Location = new Point(7, 23);
        _cboActiveProject.Name = "_cboActiveProject";
        _cboActiveProject.Size = new Size(266, 24);
        _cboActiveProject.TabIndex = 1;
        _cboActiveProject.ValueMember = "ProjectId";
        _cboActiveProject.SelectedIndexChanged += CboActiveProject_SelectedIndexChanged;

        // tlpOperatorBox
        tlpOperatorBox.ColumnCount = 1;
        tlpOperatorBox.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpOperatorBox.Controls.Add(lblOperatorLabel, 0, 0);
        tlpOperatorBox.Controls.Add(_cboOperator, 0, 1);
        tlpOperatorBox.Dock = DockStyle.Fill;
        tlpOperatorBox.Location = new Point(568, 3);
        tlpOperatorBox.Name = "tlpOperatorBox";
        tlpOperatorBox.Padding = new Padding(4, 0, 8, 0);
        tlpOperatorBox.RowCount = 2;
        tlpOperatorBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tlpOperatorBox.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpOperatorBox.Size = new Size(205, 54);
        tlpOperatorBox.TabIndex = 2;

        lblOperatorLabel.Dock = DockStyle.Fill;
        lblOperatorLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblOperatorLabel.ForeColor = Color.FromArgb(203, 213, 225);
        lblOperatorLabel.Location = new Point(7, 0);
        lblOperatorLabel.Name = "lblOperatorLabel";
        lblOperatorLabel.Size = new Size(187, 20);
        lblOperatorLabel.TabIndex = 0;
        lblOperatorLabel.Text = "Người vận hành (Audit):";

        _cboOperator.Dock = DockStyle.Fill;
        _cboOperator.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboOperator.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        _cboOperator.FormattingEnabled = true;
        _cboOperator.Location = new Point(7, 23);
        _cboOperator.Name = "_cboOperator";
        _cboOperator.Size = new Size(187, 23);
        _cboOperator.TabIndex = 1;
        _cboOperator.SelectedIndexChanged += CboOperator_SelectedIndexChanged;

        // tlpBudgetBox
        tlpBudgetBox.ColumnCount = 1;
        tlpBudgetBox.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpBudgetBox.Controls.Add(_lblHeaderBudget, 0, 0);
        tlpBudgetBox.Controls.Add(_prgHeaderBudget, 0, 1);
        tlpBudgetBox.Dock = DockStyle.Fill;
        tlpBudgetBox.Location = new Point(779, 3);
        tlpBudgetBox.Name = "tlpBudgetBox";
        tlpBudgetBox.Padding = new Padding(4, 2, 10, 4);
        tlpBudgetBox.RowCount = 2;
        tlpBudgetBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        tlpBudgetBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        tlpBudgetBox.Size = new Size(274, 54);
        tlpBudgetBox.TabIndex = 3;

        _lblHeaderBudget.Dock = DockStyle.Fill;
        _lblHeaderBudget.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
        _lblHeaderBudget.ForeColor = Color.White;
        _lblHeaderBudget.Location = new Point(7, 2);
        _lblHeaderBudget.Name = "_lblHeaderBudget";
        _lblHeaderBudget.Size = new Size(254, 22);
        _lblHeaderBudget.TabIndex = 0;
        _lblHeaderBudget.Text = "Ngân sách: 0%";
        _lblHeaderBudget.TextAlign = ContentAlignment.BottomLeft;

        _prgHeaderBudget.Dock = DockStyle.Fill;
        _prgHeaderBudget.Location = new Point(7, 27);
        _prgHeaderBudget.Name = "_prgHeaderBudget";
        _prgHeaderBudget.Size = new Size(254, 12);
        _prgHeaderBudget.TabIndex = 1;

        // _lblProdBadge
        _lblProdBadge.BackColor = Color.FromArgb(5, 150, 105);
        _lblProdBadge.Dock = DockStyle.Fill;
        _lblProdBadge.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold, GraphicsUnit.Point);
        _lblProdBadge.ForeColor = Color.White;
        _lblProdBadge.Location = new Point(1063, 12);
        _lblProdBadge.Margin = new Padding(4, 12, 8, 12);
        _lblProdBadge.Name = "_lblProdBadge";
        _lblProdBadge.Size = new Size(143, 36);
        _lblProdBadge.TabIndex = 4;
        _lblProdBadge.Text = "PROD: ...";
        _lblProdBadge.TextAlign = ContentAlignment.MiddleCenter;

        // btnRefresh
        btnRefresh.BackColor = Color.FromArgb(37, 99, 235);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.Dock = DockStyle.Fill;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(1218, 12);
        btnRefresh.Margin = new Padding(4, 12, 0, 12);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(98, 36);
        btnRefresh.TabIndex = 5;
        btnRefresh.Text = "Làm mới";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += BtnRefresh_Click;

        // _tabMain
        _tabMain.Controls.Add(tabDashboard);
        _tabMain.Controls.Add(tabProjectBacklog);
        _tabMain.Controls.Add(tabSprintKanban);
        _tabMain.Controls.Add(tabReleaseCosting);
        _tabMain.Dock = DockStyle.Fill;
        _tabMain.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        _tabMain.Location = new Point(0, 76);
        _tabMain.Name = "_tabMain";
        _tabMain.Padding = new Point(12, 6);
        _tabMain.SelectedIndex = 0;
        _tabMain.Size = new Size(1340, 724);
        _tabMain.TabIndex = 0;
        _tabMain.SelectedIndexChanged += TabMain_SelectedIndexChanged;

        // tabDashboard
        tabDashboard.Controls.Add(_ucDashboard);
        tabDashboard.Location = new Point(4, 30);
        tabDashboard.Name = "tabDashboard";
        tabDashboard.Size = new Size(1332, 690);
        tabDashboard.TabIndex = 0;
        tabDashboard.Text = "Dashboard KPI (TV3)";
        tabDashboard.UseVisualStyleBackColor = true;

        _ucDashboard.BackColor = Color.FromArgb(248, 250, 252);
        _ucDashboard.Dock = DockStyle.Fill;
        _ucDashboard.Location = new Point(0, 0);
        _ucDashboard.Name = "_ucDashboard";
        _ucDashboard.Size = new Size(1332, 690);
        _ucDashboard.TabIndex = 0;

        // tabProjectBacklog
        tabProjectBacklog.Controls.Add(_ucProjectBacklog);
        tabProjectBacklog.Location = new Point(4, 30);
        tabProjectBacklog.Name = "tabProjectBacklog";
        tabProjectBacklog.Size = new Size(1332, 690);
        tabProjectBacklog.TabIndex = 1;
        tabProjectBacklog.Text = "1. Dự án, Nhân sự & Backlog (TV1)";
        tabProjectBacklog.UseVisualStyleBackColor = true;

        _ucProjectBacklog.BackColor = Color.FromArgb(248, 250, 252);
        _ucProjectBacklog.Dock = DockStyle.Fill;
        _ucProjectBacklog.Location = new Point(0, 0);
        _ucProjectBacklog.Name = "_ucProjectBacklog";
        _ucProjectBacklog.Size = new Size(1332, 690);
        _ucProjectBacklog.TabIndex = 0;

        // tabSprintKanban
        tabSprintKanban.Controls.Add(_ucSprintKanban);
        tabSprintKanban.Location = new Point(4, 30);
        tabSprintKanban.Name = "tabSprintKanban";
        tabSprintKanban.Size = new Size(1332, 690);
        tabSprintKanban.TabIndex = 2;
        tabSprintKanban.Text = "2. Sprint, Capacity & Kanban (TV2)";
        tabSprintKanban.UseVisualStyleBackColor = true;

        _ucSprintKanban.BackColor = Color.FromArgb(248, 250, 252);
        _ucSprintKanban.Dock = DockStyle.Fill;
        _ucSprintKanban.Location = new Point(0, 0);
        _ucSprintKanban.Name = "_ucSprintKanban";
        _ucSprintKanban.Size = new Size(1332, 690);
        _ucSprintKanban.TabIndex = 0;

        // tabReleaseCosting
        tabReleaseCosting.Controls.Add(_ucReleaseCosting);
        tabReleaseCosting.Location = new Point(4, 30);
        tabReleaseCosting.Name = "tabReleaseCosting";
        tabReleaseCosting.Size = new Size(1332, 690);
        tabReleaseCosting.TabIndex = 3;
        tabReleaseCosting.Text = "3. Worklog (TV3) & Release (TV4)";
        tabReleaseCosting.UseVisualStyleBackColor = true;

        _ucReleaseCosting.BackColor = Color.FromArgb(248, 250, 252);
        _ucReleaseCosting.Dock = DockStyle.Fill;
        _ucReleaseCosting.Location = new Point(0, 0);
        _ucReleaseCosting.Name = "_ucReleaseCosting";
        _ucReleaseCosting.Size = new Size(1332, 690);
        _ucReleaseCosting.TabIndex = 0;

        // MainForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1340, 800);
        Controls.Add(_tabMain);
        Controls.Add(pnlHeader);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        MinimumSize = new Size(1180, 720);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "DevFlow ALM — Quản lý Dự án Phần mềm Agile/Scrum, Dev Capacity & Release Deployment";
        FormClosing += MainForm_FormClosing;
        Load += MainForm_Load;

        pnlHeader.ResumeLayout(false);
        tlpHeader.ResumeLayout(false);
        tlpBrand.ResumeLayout(false);
        tlpProjectBox.ResumeLayout(false);
        tlpOperatorBox.ResumeLayout(false);
        tlpBudgetBox.ResumeLayout(false);
        _tabMain.ResumeLayout(false);
        tabDashboard.ResumeLayout(false);
        tabProjectBacklog.ResumeLayout(false);
        tabSprintKanban.ResumeLayout(false);
        tabReleaseCosting.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHeader;
    private TableLayoutPanel tlpHeader;
    private TableLayoutPanel tlpBrand;
    private Label lblBrandTitle;
    private Label lblBrandSub;
    private TableLayoutPanel tlpProjectBox;
    private Label lblProjectLabel;
    private ComboBox _cboActiveProject;
    private TableLayoutPanel tlpOperatorBox;
    private Label lblOperatorLabel;
    private ComboBox _cboOperator;
    private TableLayoutPanel tlpBudgetBox;
    private Label _lblHeaderBudget;
    private ProgressBar _prgHeaderBudget;
    private Label _lblProdBadge;
    private Button btnRefresh;
    private TabControl _tabMain;
    private TabPage tabDashboard;
    private UcDashboardOverview _ucDashboard;
    private TabPage tabProjectBacklog;
    private UcProjectAndBacklog _ucProjectBacklog;
    private TabPage tabSprintKanban;
    private UcSprintAndKanban _ucSprintKanban;
    private TabPage tabReleaseCosting;
    private UcReleaseAndCosting _ucReleaseCosting;
}
