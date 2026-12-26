using System.Reflection;

namespace DevFlowALM.GUI.Helpers;

/// <summary>Tiện ích giao diện siêu gọn: bảng màu thống nhất, chống giật DataGridView &amp; bọc lỗi nút async</summary>
public static class UiTheme
{
    public static readonly Color Navy = Color.FromArgb(15, 23, 42);
    public static readonly Color Surface = Color.FromArgb(248, 250, 252);
    public static readonly Color Blue = Color.FromArgb(37, 99, 235);
    public static readonly Color Green = Color.FromArgb(5, 150, 105);
    public static readonly Color Amber = Color.FromArgb(217, 119, 6);
    public static readonly Color Red = Color.FromArgb(220, 38, 38);
    public static readonly Color Gray = Color.FromArgb(100, 116, 139);

    public static void EnableDoubleBuffer(params DataGridView[] grids)
    {
        var prop = typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
        foreach (var g in grids) prop?.SetValue(g, true);
    }

    public static async Task RunAsync(Control owner, Button? button, Func<Task> action)
    {
        if (button != null) button.Enabled = false;
        owner.Cursor = Cursors.WaitCursor;
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            owner.Cursor = Cursors.Default;
            if (button != null && !button.IsDisposed) button.Enabled = true;
        }
    }
}
