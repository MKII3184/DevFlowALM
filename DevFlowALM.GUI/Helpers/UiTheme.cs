using System.Reflection;

namespace DevFlowALM.GUI.Helpers;

/// <summary>
/// Lớp tiện ích dùng chung cho toàn bộ giao diện WinForms:
///   - Bảng màu chuẩn đồng nhất cho cả 4 màn hình (Enterprise Navy & Slate)
///   - Chuẩn hóa DataGridView (bật DoubleBuffered, tắt AutoGenerateColumns, chống lệch màu Header)
///   - Tạo SplitContainer chia tỷ lệ an toàn theo DPI & kích thước cửa sổ
///   - Tạo Button và DataGridViewTextBoxColumn nhất quán
/// </summary>
public static class UiTheme
{
    public static readonly Color NavyHeader = Color.FromArgb(15, 23, 42);
    public static readonly Color SlateSurface = Color.FromArgb(248, 250, 252);
    public static readonly Color CardBorder = Color.FromArgb(203, 213, 225);
    public static readonly Color PrimaryBlue = Color.FromArgb(37, 99, 235);
    public static readonly Color IndigoAccent = Color.FromArgb(79, 70, 229);
    public static readonly Color SuccessGreen = Color.FromArgb(5, 150, 105);
    public static readonly Color WarningAmber = Color.FromArgb(217, 119, 6);
    public static readonly Color DangerRed = Color.FromArgb(220, 38, 38);
    public static readonly Color MutedSlate = Color.FromArgb(100, 116, 139);

    /// <summary>Bật DoubleBuffered cho DataGridView đã tạo sẵn trong *.Designer.cs để chống nhấp nháy khi cuộn</summary>
    public static void EnableGridDoubleBuffer(DataGridView dgv)
    {
        typeof(DataGridView)
            .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(dgv, true);
    }

    /// <summary>
    /// Gắn tự động căn tỷ lệ SplitterDistance an toàn khi cửa sổ thay đổi kích thước lúc chạy thật
    /// cho các SplitContainer đã được tạo sẵn trong *.Designer.cs.
    /// </summary>
    public static void AttachSafeSplitRatio(
        SplitContainer split,
        double panel1Ratio,
        int panel1Min = 120,
        int panel2Min = 120)
    {
        bool ratioApplied = false;

        void ApplySafeBounds()
        {
            int total = split.Orientation == Orientation.Vertical ? split.Width : split.Height;
            if (total <= 0) return;

            int minTotal = panel1Min + panel2Min + split.SplitterWidth;
            if (total <= minTotal) return;

            try
            {
                if (!ratioApplied && total >= 400)
                {
                    int target = (int)Math.Round(total * panel1Ratio);
                    int clamped = Math.Clamp(target, panel1Min, total - panel2Min - split.SplitterWidth);
                    split.Panel1MinSize = Math.Min(panel1Min, clamped);
                    split.Panel2MinSize = Math.Min(panel2Min, total - clamped - split.SplitterWidth);
                    split.SplitterDistance = clamped;
                    ratioApplied = true;
                }
            }
            catch
            {
                // Bỏ qua an toàn khi người dùng thu nhỏ (Minimize) cửa sổ xuống thanh Taskbar
            }
        }

        split.HandleCreated += (_, _) => ApplySafeBounds();
        split.SizeChanged += (_, _) => ApplySafeBounds();
        split.Layout += (_, _) => ApplySafeBounds();
    }

    /// <summary>
    /// Chuẩn hóa các thuộc tính (Properties) quan trọng của điều khiển DataGridView:
    ///   - DoubleBuffered = true (qua Reflection vì là thuộc tính protected) -> chống nhấp nháy khi cuộn/vẽ lại
    ///   - AutoGenerateColumns = false -> chỉ hiển thị đúng các cột đã khai báo DataPropertyName (không bị lộ cột ID ẩn)
    ///   - ReadOnly = true, AllowUserToAddRows = false -> chỉ xem/chọn dòng, chỉnh sửa qua Form nhập liệu có Validation BUS
    ///   - SelectionMode = FullRowSelect, MultiSelect = false -> click 1 ô chọn trọn cả dòng
    ///   - EnableHeadersVisualStyles = false -> cho phép tùy biến màu nền xanh đậm cho thanh tiêu đề cột
    /// </summary>
    public static void StyleGrid(DataGridView dgv)
    {
        typeof(DataGridView)
            .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(dgv, true);

        dgv.AutoGenerateColumns = false;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.ReadOnly = true;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.FixedSingle;
        dgv.GridColor = Color.FromArgb(226, 232, 240);
        dgv.RowHeadersVisible = false;
        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersHeight = 34;
        dgv.RowTemplate.Height = 28;
        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(30, 41, 59),
            ForeColor = Color.White,
            // Giữ màu tiêu đề cột không bị đổi sang xanh nhạt khi chọn ô ở cột đó
            SelectionBackColor = Color.FromArgb(30, 41, 59),
            SelectionForeColor = Color.White,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(5, 0, 5, 0)
        };
        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            Font = new Font("Segoe UI", 9f),
            ForeColor = Color.FromArgb(15, 23, 42),
            SelectionBackColor = Color.FromArgb(219, 234, 254),
            SelectionForeColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(5, 2, 5, 2)
        };
        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252)
        };
    }

    /// <summary>
    /// Tạo SplitContainer chia tỷ lệ phần trăm an toàn tuyệt đối trong WinForms:
    ///   - Mặc định new SplitContainer() chỉ có kích thước 150x100 trước khi gắn vào Form;
    ///     nếu gán cứng SplitterDistance/MinSize ngay trong Constructor sẽ gây InvalidOperationException!
    ///   - Hàm này gán kích thước nền lớn (1400x800) và chỉ tính tỷ lệ SplitterDistance thực tế
    ///     khi control đã có kích thước thật >= 400px (qua HandleCreated/SizeChanged/Layout),
    ///     đồng thời chỉ áp dụng 1 lần đầu (ratioApplied = true) để giữ nguyên vị trí nếu người dùng tự kéo chuột.
    /// </summary>
    public static SplitContainer CreateSafeSplit(
        Orientation orientation,
        double panel1Ratio,
        int panel1Min = 120,
        int panel2Min = 120)
    {
        var split = new SplitContainer
        {
            Size = new Size(1400, 800),
            Orientation = orientation,
            Dock = DockStyle.Fill,
            SplitterWidth = 6,
            BackColor = Color.FromArgb(226, 232, 240)
        };
        split.Panel1.BackColor = SlateSurface;
        split.Panel2.BackColor = SlateSurface;

        bool ratioApplied = false;

        void ApplySafeBounds()
        {
            int total = orientation == Orientation.Vertical ? split.Width : split.Height;
            if (total <= 0) return;

            int minTotal = panel1Min + panel2Min + split.SplitterWidth;
            if (total <= minTotal) return;

            try
            {
                if (!ratioApplied && total >= 400)
                {
                    int target = (int)Math.Round(total * panel1Ratio);
                    int clamped = Math.Clamp(target, panel1Min, total - panel2Min - split.SplitterWidth);
                    split.Panel1MinSize = Math.Min(panel1Min, clamped);
                    split.Panel2MinSize = Math.Min(panel2Min, total - clamped - split.SplitterWidth);
                    split.SplitterDistance = clamped;
                    ratioApplied = true;
                }
            }
            catch
            {
                // Bỏ qua an toàn khi người dùng thu nhỏ (Minimize) cửa sổ xuống thanh Taskbar
            }
        }

        split.HandleCreated += (_, _) => ApplySafeBounds();
        split.SizeChanged += (_, _) => ApplySafeBounds();
        split.Layout += (_, _) => ApplySafeBounds();

        return split;
    }

    /// <summary>Tạo nút bấm phẳng hiện đại (FlatStyle.Flat, UseVisualStyleBackColor = false để ăn màu BackColor)</summary>
    public static Button CreateStyledButton(string text, Color backColor, int width = 140, int height = 34)
    {
        var btn = new Button
        {
            Text = text,
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Size = new Size(width, height),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    /// <summary>
    /// Tạo cột DataGridView ánh xạ tới 1 thuộc tính của DTO (qua DataPropertyName),
    /// hỗ trợ cấu hình độ rộng tối thiểu (MinimumWidth), định dạng số/ngày (Format) và căn lề (Alignment).
    /// </summary>
    public static DataGridViewTextBoxColumn CreateColumn(
        string name,
        string header,
        string dataProperty,
        int width = 100,
        DataGridViewAutoSizeColumnMode autoSize = DataGridViewAutoSizeColumnMode.None,
        string? format = null,
        DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft,
        int minWidth = 40)
    {
        var col = new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            DataPropertyName = dataProperty, // Tên thuộc tính trong lớp DTO (VD: "ItemKey", "CostAmount")
            Width = width,
            MinimumWidth = minWidth,
            AutoSizeMode = autoSize,
            ReadOnly = true
        };
        col.DefaultCellStyle.Alignment = align;
        if (!string.IsNullOrEmpty(format))
        {
            col.DefaultCellStyle.Format = format; // VD: "N0" cho tiền tệ VNĐ, "dd/MM/yyyy" cho ngày tháng
        }
        return col;
    }
}
