using DevFlowALM.GUI.Controls;

namespace DevFlowALM.GUI;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblPrj = new Label();
        cboProject = new ComboBox();
        lblBudget = new Label();
        prgBudget = new ProgressBar();
        btnRefresh = new Button();
        tabMain = new TabControl();
        tabTv1 = new TabPage();
        _ucProjectBacklog = new UcProjectBacklog();
        tabTv2 = new TabPage();
        _ucSprintTeam = new UcSprintTeam();
        tabTv3 = new TabPage();
        _ucTaskBoard = new UcTaskBoard();
        tabTv4 = new TabPage();
        _ucReleaseReport = new UcReleaseReport();
        pnlHeader.SuspendLayout();
        tabMain.SuspendLayout();
        tabTv1.SuspendLayout();
        tabTv2.SuspendLayout();
        tabTv3.SuspendLayout();
        tabTv4.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
        pnlHeader.Controls.Add(btnRefresh);
        pnlHeader.Controls.Add(prgBudget);
        pnlHeader.Controls.Add(lblBudget);
        pnlHeader.Controls.Add(cboProject);
        pnlHeader.Controls.Add(lblPrj);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1220, 66);
        pnlHeader.TabIndex = 0;

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(56, 189, 248);
        lblTitle.Location = new Point(16, 19);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(162, 25);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "DEVFLOW ALM";

        // lblPrj
        lblPrj.AutoSize = true;
        lblPrj.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblPrj.ForeColor = Color.FromArgb(203, 213, 225);
        lblPrj.Location = new Point(210, 10);
        lblPrj.Name = "lblPrj";
        lblPrj.Size = new Size(100, 15);
        lblPrj.TabIndex = 1;
        lblPrj.Text = "Dự án đang chọn:";

        // cboProject
        cboProject.DisplayMember = "DisplayLabel";
        cboProject.DropDownStyle = ComboBoxStyle.DropDownList;
        cboProject.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        cboProject.FormattingEnabled = true;
        cboProject.Location = new Point(210, 29);
        cboProject.Name = "cboProject";
        cboProject.Size = new Size(340, 24);
        cboProject.TabIndex = 2;
        cboProject.ValueMember = "ProjectId";
        cboProject.SelectedIndexChanged += CboProject_SelectedIndexChanged;

        // lblBudget
        lblBudget.AutoSize = true;
        lblBudget.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold, GraphicsUnit.Point);
        lblBudget.ForeColor = Color.White;
        lblBudget.Location = new Point(580, 10);
        lblBudget.Name = "lblBudget";
        lblBudget.Size = new Size(180, 15);
        lblBudget.TabIndex = 3;
        lblBudget.Text = "Ngân sách: 0 / 0 đ (0%)";

        // prgBudget
        prgBudget.Location = new Point(580, 31);
        prgBudget.Name = "prgBudget";
        prgBudget.Size = new Size(360, 20);
        prgBudget.TabIndex = 4;

        // btnRefresh
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.BackColor = Color.FromArgb(37, 99, 235);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(1098, 17);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(106, 34);
        btnRefresh.TabIndex = 5;
        btnRefresh.Text = "Làm mới";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += BtnRefresh_Click;

        // tabMain
        tabMain.Controls.Add(tabTv1);
        tabMain.Controls.Add(tabTv2);
        tabMain.Controls.Add(tabTv3);
        tabMain.Controls.Add(tabTv4);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        tabMain.Location = new Point(0, 66);
        tabMain.Name = "tabMain";
        tabMain.Padding = new Point(16, 7);
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(1220, 684);
        tabMain.TabIndex = 1;
        tabMain.SelectedIndexChanged += TabMain_SelectedIndexChanged;

        // tabTv1
        tabTv1.Controls.Add(_ucProjectBacklog);
        tabTv1.Location = new Point(4, 32);
        tabTv1.Name = "tabTv1";
        tabTv1.Size = new Size(1212, 648);
        tabTv1.TabIndex = 0;
        tabTv1.Text = "1. Dự án & Backlog (TV1)";
        tabTv1.UseVisualStyleBackColor = true;
        _ucProjectBacklog.Dock = DockStyle.Fill;
        _ucProjectBacklog.Name = "_ucProjectBacklog";

        // tabTv2
        tabTv2.Controls.Add(_ucSprintTeam);
        tabTv2.Location = new Point(4, 32);
        tabTv2.Name = "tabTv2";
        tabTv2.Size = new Size(1212, 648);
        tabTv2.TabIndex = 1;
        tabTv2.Text = "2. Nhân sự & Sprint (TV2)";
        tabTv2.UseVisualStyleBackColor = true;
        _ucSprintTeam.Dock = DockStyle.Fill;
        _ucSprintTeam.Name = "_ucSprintTeam";

        // tabTv3
        tabTv3.Controls.Add(_ucTaskBoard);
        tabTv3.Location = new Point(4, 32);
        tabTv3.Name = "tabTv3";
        tabTv3.Size = new Size(1212, 648);
        tabTv3.TabIndex = 2;
        tabTv3.Text = "3. Giao việc & Worklog (TV3)";
        tabTv3.UseVisualStyleBackColor = true;
        _ucTaskBoard.Dock = DockStyle.Fill;
        _ucTaskBoard.Name = "_ucTaskBoard";

        // tabTv4
        tabTv4.Controls.Add(_ucReleaseReport);
        tabTv4.Location = new Point(4, 32);
        tabTv4.Name = "tabTv4";
        tabTv4.Size = new Size(1212, 648);
        tabTv4.TabIndex = 3;
        tabTv4.Text = "4. Phát hành & KPI (TV4)";
        tabTv4.UseVisualStyleBackColor = true;
        _ucReleaseReport.Dock = DockStyle.Fill;
        _ucReleaseReport.Name = "_ucReleaseReport";

        // MainForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1220, 750);
        Controls.Add(tabMain);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        MinimumSize = new Size(1180, 720);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "DevFlow ALM Lite — Quản lý Dự án Phần mềm (4 Thành viên)";
        FormClosing += MainForm_FormClosing;
        Load += MainForm_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        tabMain.ResumeLayout(false);
        tabTv1.ResumeLayout(false);
        tabTv2.ResumeLayout(false);
        tabTv3.ResumeLayout(false);
        tabTv4.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblPrj;
    private ComboBox cboProject;
    private Label lblBudget;
    private ProgressBar prgBudget;
    private Button btnRefresh;
    private TabControl tabMain;
    private TabPage tabTv1;
    private UcProjectBacklog _ucProjectBacklog;
    private TabPage tabTv2;
    private UcSprintTeam _ucSprintTeam;
    private TabPage tabTv3;
    private UcTaskBoard _ucTaskBoard;
    private TabPage tabTv4;
    private UcReleaseReport _ucReleaseReport;
}
