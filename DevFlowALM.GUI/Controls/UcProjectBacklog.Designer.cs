namespace DevFlowALM.GUI.Controls;

partial class UcProjectBacklog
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
        grpProjects = new GroupBox();
        dgvProjects = new DataGridView();
        colPrjCode = new DataGridViewTextBoxColumn();
        colPrjName = new DataGridViewTextBoxColumn();
        colPrjClient = new DataGridViewTextBoxColumn();
        colPrjBudget = new DataGridViewTextBoxColumn();
        colPrjSpent = new DataGridViewTextBoxColumn();
        lblPrjCode = new Label();
        txtPrjCode = new TextBox();
        lblPrjClient = new Label();
        txtPrjClient = new TextBox();
        lblPrjName = new Label();
        txtPrjName = new TextBox();
        lblPrjBudget = new Label();
        numPrjBudget = new NumericUpDown();
        chkSampleTask = new CheckBox();
        btnPrjNew = new Button();
        btnPrjAdd = new Button();
        btnPrjSave = new Button();
        btnPrjDelete = new Button();

        grpBacklog = new GroupBox();
        lblFilter = new Label();
        cboFilterStatus = new ComboBox();
        txtSearch = new TextBox();
        btnSearch = new Button();
        dgvBacklog = new DataGridView();
        colKey = new DataGridViewTextBoxColumn();
        colTitle = new DataGridViewTextBoxColumn();
        colType = new DataGridViewTextBoxColumn();
        colPri = new DataGridViewTextBoxColumn();
        colEst = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colSprint = new DataGridViewTextBoxColumn();
        colDev = new DataGridViewTextBoxColumn();
        lblTaskKey = new Label();
        txtTaskKey = new TextBox();
        lblTaskTitle = new Label();
        txtTaskTitle = new TextBox();
        lblTaskType = new Label();
        cboTaskType = new ComboBox();
        lblTaskPriority = new Label();
        cboTaskPriority = new ComboBox();
        lblTaskHours = new Label();
        numTaskHours = new NumericUpDown();
        btnTaskNew = new Button();
        btnTaskAdd = new Button();
        btnTaskSave = new Button();
        btnTaskDelete = new Button();

        grpProjects.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProjects).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numPrjBudget).BeginInit();
        grpBacklog.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBacklog).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numTaskHours).BeginInit();
        SuspendLayout();

        hdrStyle.BackColor = Color.FromArgb(30, 41, 59);
        hdrStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        hdrStyle.ForeColor = Color.White;
        hdrStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
        hdrStyle.SelectionForeColor = Color.White;

        // grpProjects
        grpProjects.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpProjects.BackColor = Color.White;
        grpProjects.Controls.Add(btnPrjDelete);
        grpProjects.Controls.Add(btnPrjSave);
        grpProjects.Controls.Add(btnPrjAdd);
        grpProjects.Controls.Add(btnPrjNew);
        grpProjects.Controls.Add(chkSampleTask);
        grpProjects.Controls.Add(numPrjBudget);
        grpProjects.Controls.Add(lblPrjBudget);
        grpProjects.Controls.Add(txtPrjName);
        grpProjects.Controls.Add(lblPrjName);
        grpProjects.Controls.Add(txtPrjClient);
        grpProjects.Controls.Add(lblPrjClient);
        grpProjects.Controls.Add(txtPrjCode);
        grpProjects.Controls.Add(lblPrjCode);
        grpProjects.Controls.Add(dgvProjects);
        grpProjects.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpProjects.Location = new Point(12, 10);
        grpProjects.Name = "grpProjects";
        grpProjects.Size = new Size(1188, 224);
        grpProjects.TabIndex = 0;
        grpProjects.TabStop = false;
        grpProjects.Text = "A. Quản lý Dự án (Transaction #1: Tạo Dự án + 1 việc mẫu)";

        // dgvProjects
        dgvProjects.AllowUserToAddRows = false;
        dgvProjects.AllowUserToDeleteRows = false;
        dgvProjects.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvProjects.AutoGenerateColumns = false;
        dgvProjects.BackgroundColor = Color.White;
        dgvProjects.ColumnHeadersDefaultCellStyle = hdrStyle;
        dgvProjects.ColumnHeadersHeight = 30;
        dgvProjects.Columns.AddRange(new DataGridViewColumn[] { colPrjCode, colPrjName, colPrjClient, colPrjBudget, colPrjSpent });
        dgvProjects.EnableHeadersVisualStyles = false;
        dgvProjects.Location = new Point(12, 26);
        dgvProjects.MultiSelect = false;
        dgvProjects.Name = "dgvProjects";
        dgvProjects.ReadOnly = true;
        dgvProjects.RowHeadersVisible = false;
        dgvProjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProjects.Size = new Size(660, 184);
        dgvProjects.TabIndex = 0;
        dgvProjects.SelectionChanged += DgvProjects_SelectionChanged;

        colPrjCode.DataPropertyName = "ProjectCode"; colPrjCode.HeaderText = "Mã DA"; colPrjCode.Width = 112;
        colPrjName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; colPrjName.DataPropertyName = "ProjectName"; colPrjName.HeaderText = "Tên dự án";
        colPrjClient.DataPropertyName = "ClientName"; colPrjClient.HeaderText = "Khách hàng"; colPrjClient.Width = 116;
        colPrjBudget.DataPropertyName = "TotalBudget"; colPrjBudget.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }; colPrjBudget.HeaderText = "Ngân sách"; colPrjBudget.Width = 108;
        colPrjSpent.DataPropertyName = "SpentBudget"; colPrjSpent.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }; colPrjSpent.HeaderText = "Đã chi"; colPrjSpent.Width = 96;

        // Project Form (Right side)
        lblPrjCode.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblPrjCode.AutoSize = true; lblPrjCode.Font = new Font("Segoe UI", 9F); lblPrjCode.Location = new Point(712, 30); lblPrjCode.Text = "Mã dự án:";
        txtPrjCode.Anchor = AnchorStyles.Top | AnchorStyles.Right; txtPrjCode.Font = new Font("Segoe UI", 9F); txtPrjCode.Location = new Point(800, 27); txtPrjCode.PlaceholderText = "PRJ-APP"; txtPrjCode.Size = new Size(130, 23); txtPrjCode.TabIndex = 1;
        lblPrjClient.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblPrjClient.AutoSize = true; lblPrjClient.Font = new Font("Segoe UI", 9F); lblPrjClient.Location = new Point(944, 30); lblPrjClient.Text = "Khách:";
        txtPrjClient.Anchor = AnchorStyles.Top | AnchorStyles.Right; txtPrjClient.Font = new Font("Segoe UI", 9F); txtPrjClient.Location = new Point(998, 27); txtPrjClient.Size = new Size(174, 23); txtPrjClient.TabIndex = 2;
        lblPrjName.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblPrjName.AutoSize = true; lblPrjName.Font = new Font("Segoe UI", 9F); lblPrjName.Location = new Point(712, 66); lblPrjName.Text = "Tên dự án:";
        txtPrjName.Anchor = AnchorStyles.Top | AnchorStyles.Right; txtPrjName.Font = new Font("Segoe UI", 9F); txtPrjName.Location = new Point(800, 63); txtPrjName.Size = new Size(372, 23); txtPrjName.TabIndex = 3;
        lblPrjBudget.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblPrjBudget.AutoSize = true; lblPrjBudget.Font = new Font("Segoe UI", 9F); lblPrjBudget.Location = new Point(712, 102); lblPrjBudget.Text = "Ngân sách:";
        numPrjBudget.Anchor = AnchorStyles.Top | AnchorStyles.Right; numPrjBudget.Font = new Font("Segoe UI", 9F); numPrjBudget.Increment = 10000000m; numPrjBudget.Location = new Point(800, 99); numPrjBudget.Maximum = 50000000000m; numPrjBudget.Minimum = 1000000m; numPrjBudget.Size = new Size(200, 23); numPrjBudget.TabIndex = 4; numPrjBudget.ThousandsSeparator = true; numPrjBudget.Value = 100000000m;
        chkSampleTask.Anchor = AnchorStyles.Top | AnchorStyles.Right; chkSampleTask.AutoSize = true; chkSampleTask.Checked = true; chkSampleTask.Font = new Font("Segoe UI", 9F); chkSampleTask.Location = new Point(800, 136); chkSampleTask.Text = "Tạo kèm 1 việc mẫu (Tx #1)"; chkSampleTask.TabIndex = 5;

        btnPrjNew.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnPrjNew.BackColor = Color.FromArgb(100, 116, 139); btnPrjNew.FlatAppearance.BorderSize = 0; btnPrjNew.FlatStyle = FlatStyle.Flat; btnPrjNew.ForeColor = Color.White; btnPrjNew.Location = new Point(712, 174); btnPrjNew.Size = new Size(92, 34); btnPrjNew.Text = "Làm mới"; btnPrjNew.UseVisualStyleBackColor = false; btnPrjNew.Click += BtnPrjNew_Click;
        btnPrjAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnPrjAdd.BackColor = Color.FromArgb(5, 150, 105); btnPrjAdd.FlatAppearance.BorderSize = 0; btnPrjAdd.FlatStyle = FlatStyle.Flat; btnPrjAdd.ForeColor = Color.White; btnPrjAdd.Location = new Point(812, 174); btnPrjAdd.Size = new Size(124, 34); btnPrjAdd.Text = "Thêm (Tx #1)"; btnPrjAdd.UseVisualStyleBackColor = false; btnPrjAdd.Click += BtnPrjAdd_Click;
        btnPrjSave.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnPrjSave.BackColor = Color.FromArgb(37, 99, 235); btnPrjSave.FlatAppearance.BorderSize = 0; btnPrjSave.FlatStyle = FlatStyle.Flat; btnPrjSave.ForeColor = Color.White; btnPrjSave.Location = new Point(944, 174); btnPrjSave.Size = new Size(110, 34); btnPrjSave.Text = "Lưu sửa"; btnPrjSave.UseVisualStyleBackColor = false; btnPrjSave.Click += BtnPrjSave_Click;
        btnPrjDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnPrjDelete.BackColor = Color.FromArgb(220, 38, 38); btnPrjDelete.FlatAppearance.BorderSize = 0; btnPrjDelete.FlatStyle = FlatStyle.Flat; btnPrjDelete.ForeColor = Color.White; btnPrjDelete.Location = new Point(1062, 174); btnPrjDelete.Size = new Size(110, 34); btnPrjDelete.Text = "Xóa"; btnPrjDelete.UseVisualStyleBackColor = false; btnPrjDelete.Click += BtnPrjDelete_Click;

        // grpBacklog
        grpBacklog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpBacklog.BackColor = Color.White;
        grpBacklog.Controls.Add(btnTaskDelete);
        grpBacklog.Controls.Add(btnTaskSave);
        grpBacklog.Controls.Add(btnTaskAdd);
        grpBacklog.Controls.Add(btnTaskNew);
        grpBacklog.Controls.Add(numTaskHours);
        grpBacklog.Controls.Add(lblTaskHours);
        grpBacklog.Controls.Add(cboTaskPriority);
        grpBacklog.Controls.Add(lblTaskPriority);
        grpBacklog.Controls.Add(cboTaskType);
        grpBacklog.Controls.Add(lblTaskType);
        grpBacklog.Controls.Add(txtTaskTitle);
        grpBacklog.Controls.Add(lblTaskTitle);
        grpBacklog.Controls.Add(txtTaskKey);
        grpBacklog.Controls.Add(lblTaskKey);
        grpBacklog.Controls.Add(dgvBacklog);
        grpBacklog.Controls.Add(btnSearch);
        grpBacklog.Controls.Add(txtSearch);
        grpBacklog.Controls.Add(cboFilterStatus);
        grpBacklog.Controls.Add(lblFilter);
        grpBacklog.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpBacklog.Location = new Point(12, 244);
        grpBacklog.Name = "grpBacklog";
        grpBacklog.Size = new Size(1188, 392);
        grpBacklog.TabIndex = 1;
        grpBacklog.TabStop = false;
        grpBacklog.Text = "B. Danh sách Công việc (Product Backlog && Lọc LINQ)";

        lblFilter.AutoSize = true; lblFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold); lblFilter.Location = new Point(12, 32); lblFilter.Text = "Trạng thái:";
        cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList; cboFilterStatus.Font = new Font("Segoe UI", 9F); cboFilterStatus.Location = new Point(90, 28); cboFilterStatus.Size = new Size(135, 23); cboFilterStatus.SelectedIndexChanged += CboFilterStatus_SelectedIndexChanged;
        txtSearch.Font = new Font("Segoe UI", 9F); txtSearch.Location = new Point(236, 28); txtSearch.PlaceholderText = "Tìm mã hoặc tiêu đề..."; txtSearch.Size = new Size(220, 23);
        btnSearch.BackColor = Color.FromArgb(37, 99, 235); btnSearch.FlatAppearance.BorderSize = 0; btnSearch.FlatStyle = FlatStyle.Flat; btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold); btnSearch.ForeColor = Color.White; btnSearch.Location = new Point(464, 26); btnSearch.Size = new Size(86, 27); btnSearch.Text = "Tìm (LINQ)"; btnSearch.UseVisualStyleBackColor = false; btnSearch.Click += BtnSearch_Click;

        // dgvBacklog
        dgvBacklog.AllowUserToAddRows = false;
        dgvBacklog.AllowUserToDeleteRows = false;
        dgvBacklog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvBacklog.AutoGenerateColumns = false;
        dgvBacklog.BackgroundColor = Color.White;
        dgvBacklog.ColumnHeadersDefaultCellStyle = hdrStyle;
        dgvBacklog.ColumnHeadersHeight = 30;
        dgvBacklog.Columns.AddRange(new DataGridViewColumn[] { colKey, colTitle, colType, colPri, colEst, colStatus, colSprint, colDev });
        dgvBacklog.EnableHeadersVisualStyles = false;
        dgvBacklog.Location = new Point(12, 62);
        dgvBacklog.MultiSelect = false;
        dgvBacklog.Name = "dgvBacklog";
        dgvBacklog.ReadOnly = true;
        dgvBacklog.RowHeadersVisible = false;
        dgvBacklog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBacklog.Size = new Size(760, 316);
        dgvBacklog.TabIndex = 4;
        dgvBacklog.SelectionChanged += DgvBacklog_SelectionChanged;

        colKey.DataPropertyName = "ItemKey"; colKey.HeaderText = "Mã"; colKey.Width = 72;
        colTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; colTitle.DataPropertyName = "Title"; colTitle.HeaderText = "Tiêu đề";
        colType.DataPropertyName = "TypeText"; colType.HeaderText = "Loại"; colType.Width = 68;
        colPri.DataPropertyName = "PriorityText"; colPri.HeaderText = "Ưu tiên"; colPri.Width = 80;
        colEst.DataPropertyName = "EstimatedHours"; colEst.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" }; colEst.HeaderText = "Ước (h)"; colEst.Width = 76;
        colStatus.DataPropertyName = "StatusText"; colStatus.HeaderText = "Trạng thái"; colStatus.Width = 96;
        colSprint.DataPropertyName = "SprintCode"; colSprint.HeaderText = "Sprint"; colSprint.Width = 86;
        colDev.DataPropertyName = "AssigneeName"; colDev.HeaderText = "Phụ trách"; colDev.Width = 142;

        // Task Form (Right side)
        lblTaskKey.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblTaskKey.AutoSize = true; lblTaskKey.Font = new Font("Segoe UI", 9F); lblTaskKey.Location = new Point(792, 68); lblTaskKey.Text = "Mã Task:";
        txtTaskKey.Anchor = AnchorStyles.Top | AnchorStyles.Right; txtTaskKey.Font = new Font("Segoe UI", 9.5F); txtTaskKey.Location = new Point(888, 65); txtTaskKey.PlaceholderText = "CLD-07"; txtTaskKey.Size = new Size(284, 24);
        lblTaskTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblTaskTitle.AutoSize = true; lblTaskTitle.Font = new Font("Segoe UI", 9F); lblTaskTitle.Location = new Point(792, 108); lblTaskTitle.Text = "Tiêu đề:";
        txtTaskTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right; txtTaskTitle.Font = new Font("Segoe UI", 9.5F); txtTaskTitle.Location = new Point(888, 105); txtTaskTitle.Size = new Size(284, 24);
        lblTaskType.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblTaskType.AutoSize = true; lblTaskType.Font = new Font("Segoe UI", 9F); lblTaskType.Location = new Point(792, 148); lblTaskType.Text = "Loại:";
        cboTaskType.Anchor = AnchorStyles.Top | AnchorStyles.Right; cboTaskType.DropDownStyle = ComboBoxStyle.DropDownList; cboTaskType.Font = new Font("Segoe UI", 9.5F); cboTaskType.Location = new Point(888, 145); cboTaskType.Size = new Size(284, 24);
        lblTaskPriority.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblTaskPriority.AutoSize = true; lblTaskPriority.Font = new Font("Segoe UI", 9F); lblTaskPriority.Location = new Point(792, 188); lblTaskPriority.Text = "Ưu tiên:";
        cboTaskPriority.Anchor = AnchorStyles.Top | AnchorStyles.Right; cboTaskPriority.DropDownStyle = ComboBoxStyle.DropDownList; cboTaskPriority.Font = new Font("Segoe UI", 9.5F); cboTaskPriority.Location = new Point(888, 185); cboTaskPriority.Size = new Size(284, 24);
        lblTaskHours.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblTaskHours.AutoSize = true; lblTaskHours.Font = new Font("Segoe UI", 9F); lblTaskHours.Location = new Point(792, 228); lblTaskHours.Text = "Giờ ước:";
        numTaskHours.Anchor = AnchorStyles.Top | AnchorStyles.Right; numTaskHours.DecimalPlaces = 1; numTaskHours.Font = new Font("Segoe UI", 9.5F); numTaskHours.Increment = 0.5m; numTaskHours.Location = new Point(888, 225); numTaskHours.Maximum = 200m; numTaskHours.Minimum = 0.5m; numTaskHours.Size = new Size(284, 24); numTaskHours.Value = 8m;

        btnTaskNew.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnTaskNew.BackColor = Color.FromArgb(100, 116, 139); btnTaskNew.FlatAppearance.BorderSize = 0; btnTaskNew.FlatStyle = FlatStyle.Flat; btnTaskNew.ForeColor = Color.White; btnTaskNew.Location = new Point(792, 276); btnTaskNew.Size = new Size(88, 36); btnTaskNew.Text = "Mới"; btnTaskNew.UseVisualStyleBackColor = false; btnTaskNew.Click += BtnTaskNew_Click;
        btnTaskAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnTaskAdd.BackColor = Color.FromArgb(5, 150, 105); btnTaskAdd.FlatAppearance.BorderSize = 0; btnTaskAdd.FlatStyle = FlatStyle.Flat; btnTaskAdd.ForeColor = Color.White; btnTaskAdd.Location = new Point(888, 276); btnTaskAdd.Size = new Size(92, 36); btnTaskAdd.Text = "Thêm"; btnTaskAdd.UseVisualStyleBackColor = false; btnTaskAdd.Click += BtnTaskAdd_Click;
        btnTaskSave.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnTaskSave.BackColor = Color.FromArgb(37, 99, 235); btnTaskSave.FlatAppearance.BorderSize = 0; btnTaskSave.FlatStyle = FlatStyle.Flat; btnTaskSave.ForeColor = Color.White; btnTaskSave.Location = new Point(988, 276); btnTaskSave.Size = new Size(92, 36); btnTaskSave.Text = "Lưu sửa"; btnTaskSave.UseVisualStyleBackColor = false; btnTaskSave.Click += BtnTaskSave_Click;
        btnTaskDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnTaskDelete.BackColor = Color.FromArgb(220, 38, 38); btnTaskDelete.FlatAppearance.BorderSize = 0; btnTaskDelete.FlatStyle = FlatStyle.Flat; btnTaskDelete.ForeColor = Color.White; btnTaskDelete.Location = new Point(1088, 276); btnTaskDelete.Size = new Size(84, 36); btnTaskDelete.Text = "Xóa"; btnTaskDelete.UseVisualStyleBackColor = false; btnTaskDelete.Click += BtnTaskDelete_Click;

        // UcProjectBacklog
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(grpBacklog);
        Controls.Add(grpProjects);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        Name = "UcProjectBacklog";
        Size = new Size(1212, 648);
        grpProjects.ResumeLayout(false);
        grpProjects.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProjects).EndInit();
        ((System.ComponentModel.ISupportInitialize)numPrjBudget).EndInit();
        grpBacklog.ResumeLayout(false);
        grpBacklog.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBacklog).EndInit();
        ((System.ComponentModel.ISupportInitialize)numTaskHours).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox grpProjects;
    private DataGridView dgvProjects;
    private DataGridViewTextBoxColumn colPrjCode, colPrjName, colPrjClient, colPrjBudget, colPrjSpent;
    private Label lblPrjCode, lblPrjClient, lblPrjName, lblPrjBudget;
    private TextBox txtPrjCode, txtPrjClient, txtPrjName;
    private NumericUpDown numPrjBudget;
    private CheckBox chkSampleTask;
    private Button btnPrjNew, btnPrjAdd, btnPrjSave, btnPrjDelete;

    private GroupBox grpBacklog;
    private Label lblFilter, lblTaskKey, lblTaskTitle, lblTaskType, lblTaskPriority, lblTaskHours;
    private ComboBox cboFilterStatus, cboTaskType, cboTaskPriority;
    private TextBox txtSearch, txtTaskKey, txtTaskTitle;
    private Button btnSearch, btnTaskNew, btnTaskAdd, btnTaskSave, btnTaskDelete;
    private DataGridView dgvBacklog;
    private DataGridViewTextBoxColumn colKey, colTitle, colType, colPri, colEst, colStatus, colSprint, colDev;
    private NumericUpDown numTaskHours;
}
