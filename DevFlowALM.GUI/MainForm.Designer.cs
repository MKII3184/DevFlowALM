using DevFlowALM.GUI.Helpers;

namespace DevFlowALM.GUI;

/// <summary>
/// Tệp Designer chuẩn của WinForms (partial class) chứa cấu hình Form và hàm Dispose tài nguyên.
/// Giúp Visual Studio WinForms Designer nhận diện đúng Form khi mở trực tiếp.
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

    private void InitializeComponent()
    {
        SuspendLayout();

        // AutoScaleMode.Dpi giúp WinForms tự co giãn đúng tỷ lệ trên màn hình Laptop 125% / 150% DPI
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1340, 800);
        MinimumSize = new Size(1180, 720);
        StartPosition = FormStartPosition.CenterScreen; // Luôn mở giữa màn hình
        BackColor = UiTheme.SlateSurface;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        DoubleBuffered = true; // Chống nhấp nháy giao diện khi resize
        Name = "MainForm";
        Text = "DevFlow ALM — Quản lý Dự án Phần mềm Agile/Scrum, Dev Capacity & Release Deployment";

        ResumeLayout(false);
    }
}
