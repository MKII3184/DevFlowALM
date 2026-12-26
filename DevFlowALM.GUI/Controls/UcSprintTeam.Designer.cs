namespace DevFlowALM.GUI.Controls;

partial class UcSprintTeam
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
        grpDevs = new GroupBox();
        dgvDevs = new DataGridView();
        colEmp = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colRole = new DataGridViewTextBoxColumn();
        colRate = new DataGridViewTextBoxColumn();
        colCap = new DataGridViewTextBoxColumn();
        colAssigned = new DataGridViewTextBoxColumn();
        colActive = new DataGridViewTextBoxColumn();
        lblEmpCode = new Label(); txtEmpCode = new TextBox();
        lblDevName = new Label(); txtDevName = new TextBox();
        lblDevRole = new Label(); cboDevRole = new ComboBox();
        lblRate = new Label(); numRate = new NumericUpDown();
        lblCap = new Label(); numCap = new NumericUpDown();
        btnDevNew = new Button(); btnDevSave = new Button(); btnDevToggle = new Button();

        grpSprints = new GroupBox();
        dgvSprints = new DataGridView();
        colSpCode = new DataGridViewTextBoxColumn();
        colSpName = new DataGridViewTextBoxColumn();
        colStart = new DataGridViewTextBoxColumn();
        colEnd = new DataGridViewTextBoxColumn();
        colSpStatus = new DataGridViewTextBoxColumn();
        colSpProg = new DataGridViewTextBoxColumn();
        lblSpCode = new Label(); txtSprintCode = new TextBox();
        lblSpName = new Label(); txtSprintName = new TextBox();
        lblStart = new Label(); dtpStart = new DateTimePicker();
        lblEnd = new Label(); dtpEnd = new DateTimePicker();
        btnSprintAdd = new Button(); btnSprintActivate = new Button(); btnSprintClose = new Button();

        grpDevs.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDevs).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numRate).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numCap).BeginInit();
        grpSprints.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSprints).BeginInit();
        SuspendLayout();

        hdrStyle.BackColor = Color.FromArgb(30, 41, 59);
        hdrStyle.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold, GraphicsUnit.Point);
        hdrStyle.ForeColor = Color.White;
        hdrStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
        hdrStyle.SelectionForeColor = Color.White;

        // grpDevs
        grpDevs.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpDevs.BackColor = Color.White;
        grpDevs.Controls.Add(btnDevToggle); grpDevs.Controls.Add(btnDevSave); grpDevs.Controls.Add(btnDevNew);
        grpDevs.Controls.Add(numCap); grpDevs.Controls.Add(lblCap);
        grpDevs.Controls.Add(numRate); grpDevs.Controls.Add(lblRate);
        grpDevs.Controls.Add(cboDevRole); grpDevs.Controls.Add(lblDevRole);
        grpDevs.Controls.Add(txtDevName); grpDevs.Controls.Add(lblDevName);
        grpDevs.Controls.Add(txtEmpCode); grpDevs.Controls.Add(lblEmpCode);
        grpDevs.Controls.Add(dgvDevs);
        grpDevs.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold, GraphicsUnit.Point);
        grpDevs.Location = new Point(10, 8);
        grpDevs.MinimumSize = new Size(960, 0);
        grpDevs.Name = "grpDevs";
        grpDevs.Size = new Size(1120, 256);
        grpDevs.Text = "A. Nhân sự Developer";

        dgvDevs.AllowUserToAddRows = false; dgvDevs.AllowUserToDeleteRows = false;
        dgvDevs.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvDevs.AutoGenerateColumns = false; dgvDevs.BackgroundColor = Color.White;
        dgvDevs.ColumnHeadersDefaultCellStyle = hdrStyle; dgvDevs.ColumnHeadersHeight = 28;
        dgvDevs.Columns.AddRange(new DataGridViewColumn[] { colEmp, colName, colRole, colRate, colCap, colAssigned, colActive });
        dgvDevs.EnableHeadersVisualStyles = false; dgvDevs.Location = new Point(10, 24);
        dgvDevs.MultiSelect = false; dgvDevs.ReadOnly = true; dgvDevs.RowHeadersVisible = false;
        dgvDevs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDevs.Size = new Size(716, 220);
        dgvDevs.SelectionChanged += DgvDevs_SelectionChanged;

        colEmp.DataPropertyName = "EmployeeCode"; colEmp.HeaderText = "Mã NV"; colEmp.Width = 72;
        colName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; colName.DataPropertyName = "FullName"; colName.HeaderText = "Họ tên";
        colRole.DataPropertyName = "RoleText"; colRole.HeaderText = "Vai trò"; colRole.Width = 118;
        colRate.DataPropertyName = "HourlyRate"; colRate.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }; colRate.HeaderText = "Giá/h"; colRate.Width = 82;
        colCap.DataPropertyName = "CapacityHours"; colCap.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" }; colCap.HeaderText = "Quỹ (h)"; colCap.Width = 72;
        colAssigned.DataPropertyName = "AssignedHoursInActiveSprint"; colAssigned.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.#" }; colAssigned.HeaderText = "Đã giao"; colAssigned.Width = 74;
        colActive.DataPropertyName = "ActiveText"; colActive.HeaderText = "Trạng thái"; colActive.Width = 96;

        lblEmpCode.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblEmpCode.AutoSize = true; lblEmpCode.Font = new Font("Segoe UI", 8.8F); lblEmpCode.Location = new Point(746, 28); lblEmpCode.Text = "Mã NV:";
        txtEmpCode.Anchor = AnchorStyles.Top | AnchorStyles.Right; txtEmpCode.Font = new Font("Segoe UI", 9F); txtEmpCode.Location = new Point(826, 25); txtEmpCode.PlaceholderText = "DEV-05"; txtEmpCode.Size = new Size(278, 23);
        lblDevName.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblDevName.AutoSize = true; lblDevName.Font = new Font("Segoe UI", 8.8F); lblDevName.Location = new Point(746, 62); lblDevName.Text = "Họ tên:";
        txtDevName.Anchor = AnchorStyles.Top | AnchorStyles.Right; txtDevName.Font = new Font("Segoe UI", 9F); txtDevName.Location = new Point(826, 59); txtDevName.Size = new Size(278, 23);
        lblDevRole.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblDevRole.AutoSize = true; lblDevRole.Font = new Font("Segoe UI", 8.8F); lblDevRole.Location = new Point(746, 96); lblDevRole.Text = "Vai trò:";
        cboDevRole.Anchor = AnchorStyles.Top | AnchorStyles.Right; cboDevRole.DropDownStyle = ComboBoxStyle.DropDownList; cboDevRole.Font = new Font("Segoe UI", 9F); cboDevRole.Location = new Point(826, 93); cboDevRole.Size = new Size(278, 23);
        lblRate.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblRate.AutoSize = true; lblRate.Font = new Font("Segoe UI", 8.8F); lblRate.Location = new Point(746, 130); lblRate.Text = "Giá/h (đ):";
        numRate.Anchor = AnchorStyles.Top | AnchorStyles.Right; numRate.Font = new Font("Segoe UI", 9F); numRate.Increment = 25000m; numRate.Location = new Point(826, 127); numRate.Maximum = 5000000m; numRate.Minimum = 50000m; numRate.Size = new Size(278, 23); numRate.ThousandsSeparator = true; numRate.Value = 250000m;
        lblCap.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblCap.AutoSize = true; lblCap.Font = new Font("Segoe UI", 8.8F); lblCap.Location = new Point(746, 164); lblCap.Text = "Quỹ (h):";
        numCap.Anchor = AnchorStyles.Top | AnchorStyles.Right; numCap.DecimalPlaces = 1; numCap.Font = new Font("Segoe UI", 9F); numCap.Location = new Point(826, 161); numCap.Maximum = 160m; numCap.Minimum = 4m; numCap.Size = new Size(278, 23); numCap.Value = 40m;

        btnDevNew.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnDevNew.BackColor = Color.FromArgb(100, 116, 139); btnDevNew.FlatAppearance.BorderSize = 0; btnDevNew.FlatStyle = FlatStyle.Flat; btnDevNew.ForeColor = Color.White; btnDevNew.Location = new Point(826, 204); btnDevNew.Size = new Size(78, 32); btnDevNew.Text = "Mới"; btnDevNew.UseVisualStyleBackColor = false; btnDevNew.Click += BtnDevNew_Click;
        btnDevSave.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnDevSave.BackColor = Color.FromArgb(37, 99, 235); btnDevSave.FlatAppearance.BorderSize = 0; btnDevSave.FlatStyle = FlatStyle.Flat; btnDevSave.ForeColor = Color.White; btnDevSave.Location = new Point(914, 204); btnDevSave.Size = new Size(88, 32); btnDevSave.Text = "Lưu"; btnDevSave.UseVisualStyleBackColor = false; btnDevSave.Click += BtnDevSave_Click;
        btnDevToggle.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnDevToggle.BackColor = Color.FromArgb(217, 119, 6); btnDevToggle.FlatAppearance.BorderSize = 0; btnDevToggle.FlatStyle = FlatStyle.Flat; btnDevToggle.ForeColor = Color.White; btnDevToggle.Location = new Point(1012, 204); btnDevToggle.Size = new Size(92, 32); btnDevToggle.Text = "Bật/Tắt"; btnDevToggle.UseVisualStyleBackColor = false; btnDevToggle.Click += BtnDevToggle_Click;

        // grpSprints
        grpSprints.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpSprints.BackColor = Color.White;
        grpSprints.Controls.Add(btnSprintClose); grpSprints.Controls.Add(btnSprintActivate); grpSprints.Controls.Add(btnSprintAdd);
        grpSprints.Controls.Add(dtpEnd); grpSprints.Controls.Add(lblEnd);
        grpSprints.Controls.Add(dtpStart); grpSprints.Controls.Add(lblStart);
        grpSprints.Controls.Add(txtSprintName); grpSprints.Controls.Add(lblSpName);
        grpSprints.Controls.Add(txtSprintCode); grpSprints.Controls.Add(lblSpCode);
        grpSprints.Controls.Add(dgvSprints);
        grpSprints.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold, GraphicsUnit.Point);
        grpSprints.Location = new Point(10, 272);
        grpSprints.MinimumSize = new Size(960, 0);
        grpSprints.Name = "grpSprints";
        grpSprints.Size = new Size(1120, 246);
        grpSprints.Text = "B. Chu kỳ Sprint";

        dgvSprints.AllowUserToAddRows = false; dgvSprints.AllowUserToDeleteRows = false;
        dgvSprints.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvSprints.AutoGenerateColumns = false; dgvSprints.BackgroundColor = Color.White;
        dgvSprints.ColumnHeadersDefaultCellStyle = hdrStyle; dgvSprints.ColumnHeadersHeight = 28;
        dgvSprints.Columns.AddRange(new DataGridViewColumn[] { colSpCode, colSpName, colStart, colEnd, colSpStatus, colSpProg });
        dgvSprints.EnableHeadersVisualStyles = false; dgvSprints.Location = new Point(10, 24);
        dgvSprints.MultiSelect = false; dgvSprints.ReadOnly = true; dgvSprints.RowHeadersVisible = false;
        dgvSprints.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSprints.Size = new Size(716, 210);
        dgvSprints.SelectionChanged += DgvSprints_SelectionChanged;

        colSpCode.DataPropertyName = "SprintCode"; colSpCode.HeaderText = "Mã Sprint"; colSpCode.Width = 92;
        colSpName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; colSpName.DataPropertyName = "SprintName"; colSpName.HeaderText = "Tên Sprint";
        colStart.DataPropertyName = "StartDate"; colStart.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }; colStart.HeaderText = "Bắt đầu"; colStart.Width = 108;
        colEnd.DataPropertyName = "EndDate"; colEnd.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }; colEnd.HeaderText = "Kết thúc"; colEnd.Width = 108;
        colSpStatus.DataPropertyName = "StatusText"; colSpStatus.HeaderText = "Trạng thái"; colSpStatus.Width = 92;
        colSpProg.DataPropertyName = "DoneItems"; colSpProg.HeaderText = "Done"; colSpProg.Width = 56;

        lblSpCode.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblSpCode.AutoSize = true; lblSpCode.Font = new Font("Segoe UI", 8.8F); lblSpCode.Location = new Point(746, 28); lblSpCode.Text = "Mã Sprint:";
        txtSprintCode.Anchor = AnchorStyles.Top | AnchorStyles.Right; txtSprintCode.Font = new Font("Segoe UI", 9F); txtSprintCode.Location = new Point(826, 25); txtSprintCode.PlaceholderText = "CLD-SP03"; txtSprintCode.Size = new Size(278, 23);
        lblSpName.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblSpName.AutoSize = true; lblSpName.Font = new Font("Segoe UI", 8.8F); lblSpName.Location = new Point(746, 64); lblSpName.Text = "Tên Sprint:";
        txtSprintName.Anchor = AnchorStyles.Top | AnchorStyles.Right; txtSprintName.Font = new Font("Segoe UI", 9F); txtSprintName.Location = new Point(826, 61); txtSprintName.Size = new Size(278, 23);
        lblStart.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblStart.AutoSize = true; lblStart.Font = new Font("Segoe UI", 8.8F); lblStart.Location = new Point(746, 100); lblStart.Text = "Bắt đầu:";
        dtpStart.Anchor = AnchorStyles.Top | AnchorStyles.Right; dtpStart.CustomFormat = "dd/MM/yyyy"; dtpStart.Font = new Font("Segoe UI", 9F); dtpStart.Format = DateTimePickerFormat.Custom; dtpStart.Location = new Point(826, 97); dtpStart.Size = new Size(278, 23);
        lblEnd.Anchor = AnchorStyles.Top | AnchorStyles.Right; lblEnd.AutoSize = true; lblEnd.Font = new Font("Segoe UI", 8.8F); lblEnd.Location = new Point(746, 136); lblEnd.Text = "Kết thúc:";
        dtpEnd.Anchor = AnchorStyles.Top | AnchorStyles.Right; dtpEnd.CustomFormat = "dd/MM/yyyy"; dtpEnd.Font = new Font("Segoe UI", 9F); dtpEnd.Format = DateTimePickerFormat.Custom; dtpEnd.Location = new Point(826, 133); dtpEnd.Size = new Size(278, 23);

        btnSprintAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnSprintAdd.BackColor = Color.FromArgb(5, 150, 105); btnSprintAdd.FlatAppearance.BorderSize = 0; btnSprintAdd.FlatStyle = FlatStyle.Flat; btnSprintAdd.ForeColor = Color.White; btnSprintAdd.Location = new Point(826, 180); btnSprintAdd.Size = new Size(78, 34); btnSprintAdd.Text = "Tạo"; btnSprintAdd.UseVisualStyleBackColor = false; btnSprintAdd.Click += BtnSprintAdd_Click;
        btnSprintActivate.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnSprintActivate.BackColor = Color.FromArgb(37, 99, 235); btnSprintActivate.FlatAppearance.BorderSize = 0; btnSprintActivate.FlatStyle = FlatStyle.Flat; btnSprintActivate.ForeColor = Color.White; btnSprintActivate.Location = new Point(914, 180); btnSprintActivate.Size = new Size(92, 34); btnSprintActivate.Text = "Kích hoạt"; btnSprintActivate.UseVisualStyleBackColor = false; btnSprintActivate.Click += BtnSprintActivate_Click;
        btnSprintClose.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnSprintClose.BackColor = Color.FromArgb(217, 119, 6); btnSprintClose.FlatAppearance.BorderSize = 0; btnSprintClose.FlatStyle = FlatStyle.Flat; btnSprintClose.ForeColor = Color.White; btnSprintClose.Location = new Point(1016, 180); btnSprintClose.Size = new Size(88, 34); btnSprintClose.Text = "Đóng"; btnSprintClose.UseVisualStyleBackColor = false; btnSprintClose.Click += BtnSprintClose_Click;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        AutoScrollMargin = new Size(10, 10);
        AutoScrollMinSize = new Size(980, 530);
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(grpSprints);
        Controls.Add(grpDevs);
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        Name = "UcSprintTeam";
        Size = new Size(1144, 534);
        grpDevs.ResumeLayout(false); grpDevs.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDevs).EndInit();
        ((System.ComponentModel.ISupportInitialize)numRate).EndInit();
        ((System.ComponentModel.ISupportInitialize)numCap).EndInit();
        grpSprints.ResumeLayout(false); grpSprints.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSprints).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox grpDevs, grpSprints;
    private DataGridView dgvDevs, dgvSprints;
    private DataGridViewTextBoxColumn colEmp, colName, colRole, colRate, colCap, colAssigned, colActive;
    private DataGridViewTextBoxColumn colSpCode, colSpName, colStart, colEnd, colSpStatus, colSpProg;
    private Label lblEmpCode, lblDevName, lblDevRole, lblRate, lblCap, lblSpCode, lblSpName, lblStart, lblEnd;
    private TextBox txtEmpCode, txtDevName, txtSprintCode, txtSprintName;
    private ComboBox cboDevRole;
    private NumericUpDown numRate, numCap;
    private DateTimePicker dtpStart, dtpEnd;
    private Button btnDevNew, btnDevSave, btnDevToggle, btnSprintAdd, btnSprintActivate, btnSprintClose;
}
