namespace DevFlowALM.GUI.Controls;

partial class UcReleaseReport
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent()
    {
        DataGridViewCellStyle hdrStyle = new DataGridViewCellStyle();
        pnlKpiBudget = new Panel(); lblKpiBudgetTitle = new Label(); lblKpiBudgetVal = new Label(); lblKpiBudgetSub = new Label();
        pnlKpiTask = new Panel(); lblKpiTaskTitle = new Label(); lblKpiTaskVal = new Label(); lblKpiTaskSub = new Label();
        pnlKpiProd = new Panel(); lblKpiProdTitle = new Label(); lblKpiProdVal = new Label(); lblKpiProdSub = new Label();

        grpPack = new GroupBox();
        clbDone = new CheckedListBox();
        lblVer = new Label(); txtVersion = new TextBox();
        lblTitle = new Label(); txtTitle = new TextBox();
        btnPack = new Button();

        grpReleases = new GroupBox();
        btnStaging = new Button(); btnProd = new Button(); btnRollback = new Button();
        dgvReleases = new DataGridView();
        colVer = new DataGridViewTextBoxColumn(); colRelTitle = new DataGridViewTextBoxColumn();
        colCnt = new DataGridViewTextBoxColumn(); colSt = new DataGridViewTextBoxColumn();
        colDep = new DataGridViewTextBoxColumn(); colNotes = new DataGridViewTextBoxColumn();

        pnlKpiBudget.SuspendLayout(); pnlKpiTask.SuspendLayout(); pnlKpiProd.SuspendLayout();
        grpPack.SuspendLayout(); grpReleases.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvReleases).BeginInit();
        SuspendLayout();

        hdrStyle.BackColor = Color.FromArgb(30, 41, 59);
        hdrStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        hdrStyle.ForeColor = Color.White;
        hdrStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
        hdrStyle.SelectionForeColor = Color.White;

        // 3 KPI Cards
        pnlKpiBudget.BackColor = Color.White; pnlKpiBudget.BorderStyle = BorderStyle.FixedSingle; pnlKpiBudget.Location = new Point(12, 12); pnlKpiBudget.Size = new Size(384, 102);
        lblKpiBudgetTitle.AutoSize = true; lblKpiBudgetTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); lblKpiBudgetTitle.ForeColor = Color.FromArgb(5, 150, 105); lblKpiBudgetTitle.Location = new Point(16, 12); lblKpiBudgetTitle.Text = "NGÂN SÁCH ĐÃ CHI";
        lblKpiBudgetVal.AutoSize = true; lblKpiBudgetVal.Font = new Font("Segoe UI", 16F, FontStyle.Bold); lblKpiBudgetVal.ForeColor = Color.FromArgb(15, 23, 42); lblKpiBudgetVal.Location = new Point(14, 34); lblKpiBudgetVal.Text = "0 đ";
        lblKpiBudgetSub.AutoSize = true; lblKpiBudgetSub.Font = new Font("Segoe UI", 9F); lblKpiBudgetSub.ForeColor = Color.FromArgb(100, 116, 139); lblKpiBudgetSub.Location = new Point(16, 70); lblKpiBudgetSub.Text = "Tổng: 0 đ (0%)";
        pnlKpiBudget.Controls.AddRange(new Control[] { lblKpiBudgetTitle, lblKpiBudgetVal, lblKpiBudgetSub });

        pnlKpiTask.BackColor = Color.White; pnlKpiTask.BorderStyle = BorderStyle.FixedSingle; pnlKpiTask.Location = new Point(414, 12); pnlKpiTask.Size = new Size(384, 102);
        lblKpiTaskTitle.AutoSize = true; lblKpiTaskTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); lblKpiTaskTitle.ForeColor = Color.FromArgb(37, 99, 235); lblKpiTaskTitle.Location = new Point(16, 12); lblKpiTaskTitle.Text = "TIẾN ĐỘ CÔNG VIỆC";
        lblKpiTaskVal.AutoSize = true; lblKpiTaskVal.Font = new Font("Segoe UI", 16F, FontStyle.Bold); lblKpiTaskVal.ForeColor = Color.FromArgb(15, 23, 42); lblKpiTaskVal.Location = new Point(14, 34); lblKpiTaskVal.Text = "0 / 0 Tasks";
        lblKpiTaskSub.AutoSize = true; lblKpiTaskSub.Font = new Font("Segoe UI", 9F); lblKpiTaskSub.ForeColor = Color.FromArgb(100, 116, 139); lblKpiTaskSub.Location = new Point(16, 70); lblKpiTaskSub.Text = "Hoàn thành 0%";
        pnlKpiTask.Controls.AddRange(new Control[] { lblKpiTaskTitle, lblKpiTaskVal, lblKpiTaskSub });

        pnlKpiProd.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlKpiProd.BackColor = Color.White; pnlKpiProd.BorderStyle = BorderStyle.FixedSingle; pnlKpiProd.Location = new Point(816, 12); pnlKpiProd.Size = new Size(384, 102);
        lblKpiProdTitle.AutoSize = true; lblKpiProdTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); lblKpiProdTitle.ForeColor = Color.FromArgb(217, 119, 6); lblKpiProdTitle.Location = new Point(16, 12); lblKpiProdTitle.Text = "PHIÊN BẢN PRODUCTION LIVE";
        lblKpiProdVal.AutoSize = true; lblKpiProdVal.Font = new Font("Segoe UI", 16F, FontStyle.Bold); lblKpiProdVal.ForeColor = Color.FromArgb(15, 23, 42); lblKpiProdVal.Location = new Point(14, 34); lblKpiProdVal.Text = "(Chưa có)";
        lblKpiProdSub.AutoSize = true; lblKpiProdSub.Font = new Font("Segoe UI", 9F); lblKpiProdSub.ForeColor = Color.FromArgb(100, 116, 139); lblKpiProdSub.Location = new Point(16, 70); lblKpiProdSub.Text = "Tổng bản phát hành: 0";
        pnlKpiProd.Controls.AddRange(new Control[] { lblKpiProdTitle, lblKpiProdVal, lblKpiProdSub });

        // grpPack
        grpPack.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpPack.BackColor = Color.White;
        grpPack.Controls.Add(btnPack); grpPack.Controls.Add(txtTitle); grpPack.Controls.Add(lblTitle);
        grpPack.Controls.Add(txtVersion); grpPack.Controls.Add(lblVer); grpPack.Controls.Add(clbDone);
        grpPack.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpPack.Location = new Point(12, 126);
        grpPack.Size = new Size(1188, 174);
        grpPack.Text = "A. Đóng gói các Task đã Done thành Bản phát hành (Transaction #4a: Releases + WorkItems)";

        clbDone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; clbDone.CheckOnClick = true; clbDone.DisplayMember = "PickLabel"; clbDone.Font = new Font("Segoe UI", 9F); clbDone.Location = new Point(12, 28); clbDone.Size = new Size(690, 130);
        lblVer.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblVer.AutoSize = true; lblVer.Font = new Font("Segoe UI", 9F); lblVer.Location = new Point(724, 36); lblVer.Text = "Version:";
        txtVersion.Anchor = AnchorStyles.Top | AnchorStyles.Right; txtVersion.Font = new Font("Segoe UI", 9.5F); txtVersion.Location = new Point(798, 32); txtVersion.PlaceholderText = "v1.1.0"; txtVersion.Size = new Size(372, 24);
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblTitle.AutoSize = true; lblTitle.Font = new Font("Segoe UI", 9F); lblTitle.Location = new Point(724, 76); lblTitle.Text = "Tiêu đề:";
        txtTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right; txtTitle.Font = new Font("Segoe UI", 9.5F); txtTitle.Location = new Point(798, 72); txtTitle.PlaceholderText = "Bản cập nhật tính năng mới..."; txtTitle.Size = new Size(372, 24);
        btnPack.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnPack.BackColor = Color.FromArgb(79, 70, 229); btnPack.FlatAppearance.BorderSize = 0; btnPack.FlatStyle = FlatStyle.Flat; btnPack.ForeColor = Color.White; btnPack.Location = new Point(724, 118); btnPack.Size = new Size(446, 38); btnPack.Text = "Đóng gói Release mới (Draft)"; btnPack.UseVisualStyleBackColor = false; btnPack.Click += BtnPack_Click;

        // grpReleases
        grpReleases.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpReleases.BackColor = Color.White;
        grpReleases.Controls.Add(dgvReleases);
        grpReleases.Controls.Add(btnRollback); grpReleases.Controls.Add(btnProd); grpReleases.Controls.Add(btnStaging);
        grpReleases.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpReleases.Location = new Point(12, 312);
        grpReleases.Size = new Size(1188, 324);
        grpReleases.Text = "B. Danh sách Phát hành (Quality Gate: Staging -> Production | Rollback Transaction #4b)";

        btnStaging.BackColor = Color.FromArgb(217, 119, 6); btnStaging.FlatAppearance.BorderSize = 0; btnStaging.FlatStyle = FlatStyle.Flat; btnStaging.ForeColor = Color.White; btnStaging.Location = new Point(12, 28); btnStaging.Size = new Size(168, 34); btnStaging.Text = "1. Đưa lên Staging"; btnStaging.UseVisualStyleBackColor = false; btnStaging.Click += BtnStaging_Click;
        btnProd.BackColor = Color.FromArgb(5, 150, 105); btnProd.FlatAppearance.BorderSize = 0; btnProd.FlatStyle = FlatStyle.Flat; btnProd.ForeColor = Color.White; btnProd.Location = new Point(190, 28); btnProd.Size = new Size(188, 34); btnProd.Text = "2. Đưa lên Production"; btnProd.UseVisualStyleBackColor = false; btnProd.Click += BtnProd_Click;
        btnRollback.BackColor = Color.FromArgb(220, 38, 38); btnRollback.FlatAppearance.BorderSize = 0; btnRollback.FlatStyle = FlatStyle.Flat; btnRollback.ForeColor = Color.White; btnRollback.Location = new Point(388, 28); btnRollback.Size = new Size(168, 34); btnRollback.Text = "Rollback bản lỗi"; btnRollback.UseVisualStyleBackColor = false; btnRollback.Click += BtnRollback_Click;

        dgvReleases.AllowUserToAddRows = false; dgvReleases.AllowUserToDeleteRows = false;
        dgvReleases.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvReleases.AutoGenerateColumns = false; dgvReleases.BackgroundColor = Color.White;
        dgvReleases.ColumnHeadersDefaultCellStyle = hdrStyle; dgvReleases.ColumnHeadersHeight = 30;
        dgvReleases.Columns.AddRange(new DataGridViewColumn[] { colVer, colRelTitle, colCnt, colSt, colDep, colNotes });
        dgvReleases.EnableHeadersVisualStyles = false; dgvReleases.Location = new Point(12, 72);
        dgvReleases.MultiSelect = false; dgvReleases.ReadOnly = true; dgvReleases.RowHeadersVisible = false;
        dgvReleases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReleases.Size = new Size(1160, 240);
        colVer.DataPropertyName = "VersionTag"; colVer.HeaderText = "Version"; colVer.Width = 90;
        colRelTitle.DataPropertyName = "Title"; colRelTitle.HeaderText = "Tiêu đề phát hành"; colRelTitle.Width = 240;
        colCnt.DataPropertyName = "ItemCount"; colCnt.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }; colCnt.HeaderText = "Số Task"; colCnt.Width = 76;
        colSt.DataPropertyName = "StatusText"; colSt.HeaderText = "Trạng thái"; colSt.Width = 104;
        colDep.DataPropertyName = "DeployedAt"; colDep.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }; colDep.HeaderText = "Ngày Deploy"; colDep.Width = 152;
        colNotes.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; colNotes.DataPropertyName = "ReleaseNotes"; colNotes.HeaderText = "Ghi chú phát hành (Release Notes)";

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(grpReleases); Controls.Add(grpPack);
        Controls.Add(pnlKpiProd); Controls.Add(pnlKpiTask); Controls.Add(pnlKpiBudget);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        Name = "UcReleaseReport";
        Size = new Size(1212, 648);
        pnlKpiBudget.ResumeLayout(false); pnlKpiBudget.PerformLayout();
        pnlKpiTask.ResumeLayout(false); pnlKpiTask.PerformLayout();
        pnlKpiProd.ResumeLayout(false); pnlKpiProd.PerformLayout();
        grpPack.ResumeLayout(false); grpPack.PerformLayout();
        grpReleases.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvReleases).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlKpiBudget, pnlKpiTask, pnlKpiProd;
    private Label lblKpiBudgetTitle, lblKpiBudgetVal, lblKpiBudgetSub;
    private Label lblKpiTaskTitle, lblKpiTaskVal, lblKpiTaskSub;
    private Label lblKpiProdTitle, lblKpiProdVal, lblKpiProdSub;
    private GroupBox grpPack, grpReleases;
    private CheckedListBox clbDone;
    private Label lblVer, lblTitle;
    private TextBox txtVersion, txtTitle;
    private Button btnPack, btnStaging, btnProd, btnRollback;
    private DataGridView dgvReleases;
    private DataGridViewTextBoxColumn colVer, colRelTitle, colCnt, colSt, colDep, colNotes;
}
