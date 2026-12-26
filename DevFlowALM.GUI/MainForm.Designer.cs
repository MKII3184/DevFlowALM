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
        btnRefresh = new Button();
        prgBudget = new ProgressBar();
        lblBudget = new Label();
        cboProject = new ComboBox();
        lblPrj = new Label();
        lblTitle = new Label();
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
        // 
        // pnlHeader
        // 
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
        pnlHeader.Size = new Size(1160, 58);
        pnlHeader.TabIndex = 0;
        // 
        // btnRefresh
        // 
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.BackColor = Color.FromArgb(37, 99, 235);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(1052, 13);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(94, 32);
        btnRefresh.TabIndex = 5;
        btnRefresh.Text = "Làm mới";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += BtnRefresh_Click;
        // 
        // prgBudget
        // 
        prgBudget.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        prgBudget.Location = new Point(468, 27);
        prgBudget.Name = "prgBudget";
        prgBudget.Size = new Size(564, 18);
        prgBudget.TabIndex = 4;
        // 
        // lblBudget
        // 
        lblBudget.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblBudget.AutoEllipsis = true;
        lblBudget.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblBudget.ForeColor = Color.White;
        lblBudget.Location = new Point(468, 7);
        lblBudget.Name = "lblBudget";
        lblBudget.Size = new Size(564, 18);
        lblBudget.TabIndex = 3;
        lblBudget.Text = "Ngân sách: 0 / 0 đ (0%)";
        // 
        // cboProject
        // 
        cboProject.DisplayMember = "DisplayLabel";
        cboProject.DropDownStyle = ComboBoxStyle.DropDownList;
        cboProject.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        cboProject.FormattingEnabled = true;
        cboProject.Location = new Point(176, 23);
        cboProject.Name = "cboProject";
        cboProject.Size = new Size(272, 23);
        cboProject.TabIndex = 2;
        cboProject.ValueMember = "ProjectId";
        cboProject.SelectedIndexChanged += CboProject_SelectedIndexChanged;
        // 
        // lblPrj
        // 
        lblPrj.AutoSize = true;
        lblPrj.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblPrj.ForeColor = Color.FromArgb(203, 213, 225);
        lblPrj.Location = new Point(176, 7);
        lblPrj.Name = "lblPrj";
        lblPrj.Size = new Size(40, 13);
        lblPrj.TabIndex = 1;
        lblPrj.Text = "Dự án:";
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(56, 189, 248);
        lblTitle.Location = new Point(14, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(140, 25);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "DEVFLOW ALM";
        // 
        // tabMain
        // 
        tabMain.Controls.Add(tabTv1);
        tabMain.Controls.Add(tabTv2);
        tabMain.Controls.Add(tabTv3);
        tabMain.Controls.Add(tabTv4);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        tabMain.Location = new Point(0, 58);
        tabMain.Name = "tabMain";
        tabMain.Padding = new Point(14, 6);
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(1160, 582);
        tabMain.TabIndex = 1;
        tabMain.SelectedIndexChanged += TabMain_SelectedIndexChanged;
        // 
        // tabTv1
        // 
        tabTv1.Controls.Add(_ucProjectBacklog);
        tabTv1.Location = new Point(4, 30);
        tabTv1.Name = "tabTv1";
        tabTv1.Size = new Size(1152, 548);
        tabTv1.TabIndex = 0;
        tabTv1.Text = "1. Dự án & Backlog (TV1)";
        tabTv1.UseVisualStyleBackColor = true;
        // 
        // _ucProjectBacklog
        // 
        _ucProjectBacklog.AutoScroll = true;
        _ucProjectBacklog.BackColor = Color.FromArgb(248, 250, 252);
        _ucProjectBacklog.Dock = DockStyle.Fill;
        _ucProjectBacklog.Font = new Font("Segoe UI", 9F);
        _ucProjectBacklog.Location = new Point(0, 0);
        _ucProjectBacklog.Name = "_ucProjectBacklog";
        _ucProjectBacklog.Size = new Size(1152, 548);
        _ucProjectBacklog.TabIndex = 0;
        // 
        // tabTv2
        // 
        tabTv2.Controls.Add(_ucSprintTeam);
        tabTv2.Location = new Point(4, 30);
        tabTv2.Name = "tabTv2";
        tabTv2.Size = new Size(1152, 548);
        tabTv2.TabIndex = 1;
        tabTv2.Text = "2. Nhân sự & Sprint (TV2)";
        tabTv2.UseVisualStyleBackColor = true;
        // 
        // _ucSprintTeam
        // 
        _ucSprintTeam.AutoScroll = true;
        _ucSprintTeam.BackColor = Color.FromArgb(248, 250, 252);
        _ucSprintTeam.Dock = DockStyle.Fill;
        _ucSprintTeam.Font = new Font("Segoe UI", 9F);
        _ucSprintTeam.Location = new Point(0, 0);
        _ucSprintTeam.Name = "_ucSprintTeam";
        _ucSprintTeam.Size = new Size(1152, 548);
        _ucSprintTeam.TabIndex = 0;
        // 
        // tabTv3
        // 
        tabTv3.Controls.Add(_ucTaskBoard);
        tabTv3.Location = new Point(4, 30);
        tabTv3.Name = "tabTv3";
        tabTv3.Size = new Size(1152, 548);
        tabTv3.TabIndex = 2;
        tabTv3.Text = "3. Giao việc & Worklog (TV3)";
        tabTv3.UseVisualStyleBackColor = true;
        // 
        // _ucTaskBoard
        // 
        _ucTaskBoard.AutoScroll = true;
        _ucTaskBoard.BackColor = Color.FromArgb(248, 250, 252);
        _ucTaskBoard.Dock = DockStyle.Fill;
        _ucTaskBoard.Font = new Font("Segoe UI", 9F);
        _ucTaskBoard.Location = new Point(0, 0);
        _ucTaskBoard.Name = "_ucTaskBoard";
        _ucTaskBoard.Size = new Size(1152, 548);
        _ucTaskBoard.TabIndex = 0;
        // 
        // tabTv4
        // 
        tabTv4.Controls.Add(_ucReleaseReport);
        tabTv4.Location = new Point(4, 30);
        tabTv4.Name = "tabTv4";
        tabTv4.Size = new Size(1152, 548);
        tabTv4.TabIndex = 3;
        tabTv4.Text = "4. Phát hành & KPI (TV4)";
        tabTv4.UseVisualStyleBackColor = true;
        // 
        // _ucReleaseReport
        // 
        _ucReleaseReport.AutoScroll = true;
        _ucReleaseReport.BackColor = Color.FromArgb(248, 250, 252);
        _ucReleaseReport.Dock = DockStyle.Fill;
        _ucReleaseReport.Font = new Font("Segoe UI", 9F);
        _ucReleaseReport.Location = new Point(0, 0);
        _ucReleaseReport.Name = "_ucReleaseReport";
        _ucReleaseReport.Size = new Size(1152, 548);
        _ucReleaseReport.TabIndex = 0;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1160, 640);
        Controls.Add(tabMain);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(760, 460);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "DevFlow ALM — Quản lý Dự án Phần mềm";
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
