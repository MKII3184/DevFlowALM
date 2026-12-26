namespace DevFlowALM.GUI.Controls;

partial class UcTaskBoard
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
        grpAssign = new GroupBox();
        lblSprint = new Label(); cboSprint = new ComboBox();
        lblDev = new Label(); cboDev = new ComboBox();
        clbBacklog = new CheckedListBox();
        btnAssign = new Button();

        grpTasks = new GroupBox();
        lblStatus = new Label(); cboStatus = new ComboBox();
        btnChangeStatus = new Button();
        dgvTasks = new DataGridView();
        colKey = new DataGridViewTextBoxColumn(); colTitle = new DataGridViewTextBoxColumn();
        colDev = new DataGridViewTextBoxColumn(); colEst = new DataGridViewTextBoxColumn();
        colAct = new DataGridViewTextBoxColumn(); colSt = new DataGridViewTextBoxColumn();

        grpWorklog = new GroupBox();
        lblDate = new Label(); dtpWorkDate = new DateTimePicker();
        lblHours = new Label(); numHours = new NumericUpDown();
        lblNote = new Label(); txtNote = new TextBox();
        lblCostPreview = new Label(); btnLogWork = new Button();
        dgvLogs = new DataGridView();
        colWlDate = new DataGridViewTextBoxColumn(); colWlKey = new DataGridViewTextBoxColumn();
        colWlDev = new DataGridViewTextBoxColumn(); colWlHrs = new DataGridViewTextBoxColumn();
        colWlCost = new DataGridViewTextBoxColumn(); colWlNote = new DataGridViewTextBoxColumn();

        grpAssign.SuspendLayout();
        grpTasks.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
        grpWorklog.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numHours).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvLogs).BeginInit();
        SuspendLayout();

        hdrStyle.BackColor = Color.FromArgb(30, 41, 59);
        hdrStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        hdrStyle.ForeColor = Color.White;
        hdrStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
        hdrStyle.SelectionForeColor = Color.White;

        // grpAssign (Top)
        grpAssign.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpAssign.BackColor = Color.White;
        grpAssign.Controls.Add(btnAssign); grpAssign.Controls.Add(clbBacklog);
        grpAssign.Controls.Add(cboDev); grpAssign.Controls.Add(lblDev);
        grpAssign.Controls.Add(cboSprint); grpAssign.Controls.Add(lblSprint);
        grpAssign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpAssign.Location = new Point(12, 10);
        grpAssign.Size = new Size(1188, 178);
        grpAssign.Text = "A. Chọn Sprint, Developer && Giao việc từ Backlog (Transaction #3a — Chặn quá tải Capacity)";

        lblSprint.AutoSize = true; lblSprint.Font = new Font("Segoe UI", 9F, FontStyle.Bold); lblSprint.Location = new Point(12, 32); lblSprint.Text = "Sprint:";
        cboSprint.DisplayMember = "DisplayLabel"; cboSprint.DropDownStyle = ComboBoxStyle.DropDownList; cboSprint.Font = new Font("Segoe UI", 9F); cboSprint.Location = new Point(66, 28); cboSprint.Size = new Size(340, 23); cboSprint.ValueMember = "SprintId"; cboSprint.SelectedIndexChanged += CboSprint_SelectedIndexChanged;

        lblDev.AutoSize = true; lblDev.Font = new Font("Segoe UI", 9F, FontStyle.Bold); lblDev.Location = new Point(428, 32); lblDev.Text = "Developer:";
        cboDev.DisplayMember = "DisplayLabel"; cboDev.DropDownStyle = ComboBoxStyle.DropDownList; cboDev.Font = new Font("Segoe UI", 9F); cboDev.Location = new Point(508, 28); cboDev.Size = new Size(360, 23); cboDev.ValueMember = "DeveloperId"; cboDev.SelectedIndexChanged += CboDev_SelectedIndexChanged;

        clbBacklog.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; clbBacklog.CheckOnClick = true; clbBacklog.DisplayMember = "PickLabel"; clbBacklog.Font = new Font("Segoe UI", 9F); clbBacklog.Location = new Point(12, 60); clbBacklog.Size = new Size(920, 104);
        btnAssign.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnAssign.BackColor = Color.FromArgb(37, 99, 235); btnAssign.FlatAppearance.BorderSize = 0; btnAssign.FlatStyle = FlatStyle.Flat; btnAssign.ForeColor = Color.White; btnAssign.Location = new Point(948, 60); btnAssign.Size = new Size(224, 104); btnAssign.Text = "Giao việc vào Sprint\r\n(Kiểm tra Capacity Guard)"; btnAssign.UseVisualStyleBackColor = false; btnAssign.Click += BtnAssign_Click;

        // grpTasks (Middle)
        grpTasks.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpTasks.BackColor = Color.White;
        grpTasks.Controls.Add(dgvTasks);
        grpTasks.Controls.Add(btnChangeStatus); grpTasks.Controls.Add(cboStatus); grpTasks.Controls.Add(lblStatus);
        grpTasks.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpTasks.Location = new Point(12, 198);
        grpTasks.Size = new Size(1188, 212);
        grpTasks.Text = "B. Bảng Công việc trong Sprint (Chọn 1 dòng để đổi trạng thái Kanban hoặc chấm công bên dưới)";

        lblStatus.AutoSize = true; lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold); lblStatus.Location = new Point(12, 32); lblStatus.Text = "Đổi sang:";
        cboStatus.DropDownStyle = ComboBoxStyle.DropDownList; cboStatus.Font = new Font("Segoe UI", 9F); cboStatus.Location = new Point(82, 28); cboStatus.Size = new Size(150, 23);
        btnChangeStatus.BackColor = Color.FromArgb(79, 70, 229); btnChangeStatus.FlatAppearance.BorderSize = 0; btnChangeStatus.FlatStyle = FlatStyle.Flat; btnChangeStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold); btnChangeStatus.ForeColor = Color.White; btnChangeStatus.Location = new Point(244, 26); btnChangeStatus.Size = new Size(160, 27); btnChangeStatus.Text = "Cập nhật trạng thái"; btnChangeStatus.UseVisualStyleBackColor = false; btnChangeStatus.Click += BtnChangeStatus_Click;

        dgvTasks.AllowUserToAddRows = false; dgvTasks.AllowUserToDeleteRows = false;
        dgvTasks.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvTasks.AutoGenerateColumns = false; dgvTasks.BackgroundColor = Color.White;
        dgvTasks.ColumnHeadersDefaultCellStyle = hdrStyle; dgvTasks.ColumnHeadersHeight = 30;
        dgvTasks.Columns.AddRange(new DataGridViewColumn[] { colKey, colTitle, colDev, colEst, colAct, colSt });
        dgvTasks.EnableHeadersVisualStyles = false; dgvTasks.Location = new Point(12, 60);
        dgvTasks.MultiSelect = false; dgvTasks.ReadOnly = true; dgvTasks.RowHeadersVisible = false;
        dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTasks.Size = new Size(1160, 140);
        colKey.DataPropertyName = "ItemKey"; colKey.HeaderText = "Mã"; colKey.Width = 86;
        colTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; colTitle.DataPropertyName = "Title"; colTitle.HeaderText = "Tiêu đề công việc";
        colDev.DataPropertyName = "AssigneeName"; colDev.HeaderText = "Phụ trách"; colDev.Width = 170;
        colEst.DataPropertyName = "EstimatedHours"; colEst.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" }; colEst.HeaderText = "Giờ ước"; colEst.Width = 90;
        colAct.DataPropertyName = "ActualHours"; colAct.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" }; colAct.HeaderText = "Giờ thực"; colAct.Width = 90;
        colSt.DataPropertyName = "StatusText"; colSt.HeaderText = "Trạng thái"; colSt.Width = 110;

        // grpWorklog (Bottom)
        grpWorklog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpWorklog.BackColor = Color.White;
        grpWorklog.Controls.Add(dgvLogs);
        grpWorklog.Controls.Add(btnLogWork); grpWorklog.Controls.Add(lblCostPreview);
        grpWorklog.Controls.Add(txtNote); grpWorklog.Controls.Add(lblNote);
        grpWorklog.Controls.Add(numHours); grpWorklog.Controls.Add(lblHours);
        grpWorklog.Controls.Add(dtpWorkDate); grpWorklog.Controls.Add(lblDate);
        grpWorklog.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpWorklog.Location = new Point(12, 420);
        grpWorklog.Size = new Size(1188, 216);
        grpWorklog.Text = "C. Chấm công Worklog && Trừ Ngân sách (Transaction #3b — 3 bảng: WorkLogs, WorkItems, Projects)";

        lblDate.AutoSize = true; lblDate.Font = new Font("Segoe UI", 9F); lblDate.Location = new Point(12, 34); lblDate.Text = "Ngày:";
        dtpWorkDate.CustomFormat = "dd/MM/yyyy"; dtpWorkDate.Font = new Font("Segoe UI", 9F); dtpWorkDate.Format = DateTimePickerFormat.Custom; dtpWorkDate.Location = new Point(82, 30); dtpWorkDate.Size = new Size(140, 23);
        lblHours.AutoSize = true; lblHours.Font = new Font("Segoe UI", 9F); lblHours.Location = new Point(12, 72); lblHours.Text = "Số giờ:";
        numHours.DecimalPlaces = 1; numHours.Font = new Font("Segoe UI", 9.5F); numHours.Increment = 0.5m; numHours.Location = new Point(82, 68); numHours.Maximum = 16m; numHours.Minimum = 0.5m; numHours.Size = new Size(140, 24); numHours.Value = 4m; numHours.ValueChanged += NumHours_ValueChanged;
        lblNote.AutoSize = true; lblNote.Font = new Font("Segoe UI", 9F); lblNote.Location = new Point(12, 110); lblNote.Text = "Ghi chú:";
        txtNote.Font = new Font("Segoe UI", 9F); txtNote.Location = new Point(82, 106); txtNote.PlaceholderText = "Nội dung công việc..."; txtNote.Size = new Size(270, 23);
        lblCostPreview.AutoSize = true; lblCostPreview.Font = new Font("Segoe UI", 9.8F, FontStyle.Bold); lblCostPreview.ForeColor = Color.FromArgb(5, 150, 105); lblCostPreview.Location = new Point(12, 144); lblCostPreview.Text = "Dự kiến: 0 VNĐ";
        btnLogWork.BackColor = Color.FromArgb(5, 150, 105); btnLogWork.FlatAppearance.BorderSize = 0; btnLogWork.FlatStyle = FlatStyle.Flat; btnLogWork.ForeColor = Color.White; btnLogWork.Location = new Point(12, 168); btnLogWork.Size = new Size(340, 36); btnLogWork.Text = "Lưu Worklog && Trừ Ngân sách"; btnLogWork.UseVisualStyleBackColor = false; btnLogWork.Click += BtnLogWork_Click;

        dgvLogs.AllowUserToAddRows = false; dgvLogs.AllowUserToDeleteRows = false;
        dgvLogs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvLogs.AutoGenerateColumns = false; dgvLogs.BackgroundColor = Color.White;
        dgvLogs.ColumnHeadersDefaultCellStyle = hdrStyle; dgvLogs.ColumnHeadersHeight = 30;
        dgvLogs.Columns.AddRange(new DataGridViewColumn[] { colWlDate, colWlKey, colWlDev, colWlHrs, colWlCost, colWlNote });
        dgvLogs.EnableHeadersVisualStyles = false; dgvLogs.Location = new Point(372, 26);
        dgvLogs.MultiSelect = false; dgvLogs.ReadOnly = true; dgvLogs.RowHeadersVisible = false;
        dgvLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLogs.Size = new Size(800, 178);
        colWlDate.DataPropertyName = "WorkDate"; colWlDate.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }; colWlDate.HeaderText = "Ngày"; colWlDate.Width = 108;
        colWlKey.DataPropertyName = "ItemKey"; colWlKey.HeaderText = "Mã"; colWlKey.Width = 74;
        colWlDev.DataPropertyName = "DeveloperName"; colWlDev.HeaderText = "Developer"; colWlDev.Width = 166;
        colWlHrs.DataPropertyName = "HoursSpent"; colWlHrs.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" }; colWlHrs.HeaderText = "Giờ"; colWlHrs.Width = 58;
        colWlCost.DataPropertyName = "CostAmount"; colWlCost.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }; colWlCost.HeaderText = "Thành tiền"; colWlCost.Width = 114;
        colWlNote.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; colWlNote.DataPropertyName = "Note"; colWlNote.HeaderText = "Ghi chú";

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(grpWorklog); Controls.Add(grpTasks); Controls.Add(grpAssign);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        Name = "UcTaskBoard";
        Size = new Size(1212, 648);
        grpAssign.ResumeLayout(false); grpAssign.PerformLayout();
        grpTasks.ResumeLayout(false); grpTasks.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
        grpWorklog.ResumeLayout(false); grpWorklog.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numHours).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvLogs).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox grpAssign, grpTasks, grpWorklog;
    private Label lblSprint, lblDev, lblStatus, lblDate, lblHours, lblNote, lblCostPreview;
    private ComboBox cboSprint, cboDev, cboStatus;
    private CheckedListBox clbBacklog;
    private Button btnAssign, btnChangeStatus, btnLogWork;
    private DataGridView dgvTasks, dgvLogs;
    private DataGridViewTextBoxColumn colKey, colTitle, colDev, colEst, colAct, colSt;
    private DataGridViewTextBoxColumn colWlDate, colWlKey, colWlDev, colWlHrs, colWlCost, colWlNote;
    private DateTimePicker dtpWorkDate;
    private NumericUpDown numHours;
    private TextBox txtNote;
}
