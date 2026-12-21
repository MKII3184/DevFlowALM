using DevFlowALM.GUI.Helpers;

namespace DevFlowALM.GUI.Controls;

/// <summary>
/// Phần Designer chuẩn WinForms của UserControl Phân hệ Thành viên 3 (Worklog) & Thành viên 4 (Release/Deploy).
/// Tách riêng InitializeComponent() & Dispose() theo đúng chuẩn WinForms Visual Studio.
/// </summary>
partial class UcReleaseAndCosting
{
    // Không dùng nullable (?) trong file .Designer.cs để tránh cảnh báo CS8669
    private System.ComponentModel.IContainer components = null;

    /// <summary>Giải phóng tài nguyên Designer (components) khi đóng UserControl</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    /// <summary>Khởi tạo cấu hình DPI Scaling và DoubleBuffered chống nhấp nháy giao diện</summary>
    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = UiTheme.SlateSurface;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        DoubleBuffered = true;
        Name = "UcReleaseAndCosting";
        Size = new Size(1280, 680);
        ResumeLayout(false);
    }
}
