using DevFlowALM.GUI.Helpers;

namespace DevFlowALM.GUI.Controls;

/// <summary>
/// Tệp Designer chuẩn cho UserControl Dashboard Tổng quan (Phân hệ Thành viên 3)
/// </summary>
partial class UcDashboardOverview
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
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = UiTheme.SlateSurface;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        DoubleBuffered = true;
        Name = "UcDashboardOverview";
        Size = new Size(1280, 680);
        ResumeLayout(false);
    }
}
