using DevFlowALM.GUI.Helpers;

namespace DevFlowALM.GUI.Controls;

/// <summary>
/// Phần Designer chuẩn WinForms của UserControl Phân hệ Thành viên 1 (UcProjectAndBacklog).
/// Tách riêng InitializeComponent() & Dispose() giống file do Visual Studio WinForms Designer sinh ra
/// giúp hỗ trợ mở xem trực quan trên Designer và quản lý vòng đời tài nguyên GDI chuẩn mực.
/// </summary>
partial class UcProjectAndBacklog
{
    // Không dùng nullable (?) trong file .Designer.cs để tránh cảnh báo CS8669 của trình biên dịch C#
    private System.ComponentModel.IContainer components = null;

    /// <summary>Giải phóng các thành phần Designer (components) khi đóng UserControl hoặc Form cha</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    /// <summary>Khởi tạo thuộc tính nền tảng của UserControl (DPI Scaling, DoubleBuffered chống giật hình)</summary>
    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi; // Tự co giãn sắc nét trên màn hình High-DPI (125%, 150%)
        BackColor = UiTheme.SlateSurface;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        DoubleBuffered = true;             // Vẽ trên bộ đệm ẩn trước khi hiển thị để chống nhấp nháy
        Name = "UcProjectAndBacklog";
        Size = new Size(1280, 680);
        ResumeLayout(false);
    }
}
