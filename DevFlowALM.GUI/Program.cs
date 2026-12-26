using System.Configuration;
using System.Drawing.Imaging;
using DevFlowALM.BUS.DependencyInjection;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.GUI.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        string? connStr = ResolveConnectionString();
        if (string.IsNullOrWhiteSpace(connStr) || connStr.Contains("YOUR_MYSQL_PASSWORD", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(
                "Chưa cấu hình mật khẩu MySQL trong DevFlowALM.GUI/App.config!\n" +
                "Hãy thay 'YOUR_MYSQL_PASSWORD' bằng mật khẩu thật (hoặc tạo App.local.config).",
                "Lỗi cấu hình", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Đăng ký DI cho cả 4 tầng
        var services = new ServiceCollection();
        services.AddDevFlowApplication(connStr);
        services.AddTransient<UcProjectBacklog>(); // TV1
        services.AddTransient<UcSprintTeam>();     // TV2
        services.AddTransient<UcTaskBoard>();      // TV3
        services.AddTransient<UcReleaseReport>();  // TV4
        services.AddTransient<MainForm>();
        using var provider = services.BuildServiceProvider();

        try
        {
            provider.GetRequiredService<IProjectBacklogService>().InitializeSystemAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không kết nối được MySQL DevFlowAlmDb:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var mainForm = provider.GetRequiredService<MainForm>();

        if (args.Length >= 2 && args[0] == "--verify-ui-screenshots")
        {
            string outDir = args[1];
            Directory.CreateDirectory(outDir);
            mainForm.SuppressCloseConfirmation = true;
            mainForm.Shown += async (_, _) =>
            {
                try
                {
                    await Task.Delay(800);
                    string[] shots = ["01_tv1_project_backlog.png", "02_tv2_team_sprint.png", "03_tv3_task_worklog.png", "04_tv4_release_kpi.png"];
                    for (int i = 0; i < shots.Length; i++)
                    {
                        await mainForm.SelectTabForVerifyAsync(i);
                        await Task.Delay(300);
                        using var bmp = new Bitmap(mainForm.Width, mainForm.Height);
                        mainForm.DrawToBitmap(bmp, new Rectangle(0, 0, mainForm.Width, mainForm.Height));
                        bmp.Save(Path.Combine(outDir, shots[i]), ImageFormat.Png);
                    }
                    // Verify scrollbars appear cleanly when window is shrunk
                    mainForm.Size = new Size(840, 480);
                    await mainForm.SelectTabForVerifyAsync(2);
                    await Task.Delay(300);
                    using var smallBmp = new Bitmap(mainForm.Width, mainForm.Height);
                    mainForm.DrawToBitmap(smallBmp, new Rectangle(0, 0, mainForm.Width, mainForm.Height));
                    smallBmp.Save(Path.Combine(outDir, "05_tv3_shrunk_scroll.png"), ImageFormat.Png);
                }
                finally { mainForm.Close(); }
            };
        }

        Application.Run(mainForm);
    }

    private static string? ResolveConnectionString()
    {
        string? connStr = ConfigurationManager.ConnectionStrings["DevFlowAlmConnection"]?.ConnectionString;
        if (!string.IsNullOrWhiteSpace(connStr) && !connStr.Contains("YOUR_MYSQL_PASSWORD", StringComparison.OrdinalIgnoreCase))
            return connStr;

        string? envConn = Environment.GetEnvironmentVariable("DEVFLOW_MYSQL_CONN");
        if (!string.IsNullOrWhiteSpace(envConn)) return envConn;

        string localCfg = Path.Combine(AppContext.BaseDirectory, "App.local.config");
        if (File.Exists(localCfg))
        {
            var map = new ExeConfigurationFileMap { ExeConfigFilename = localCfg };
            return ConfigurationManager.OpenMappedExeConfiguration(map, ConfigurationUserLevel.None)
                .ConnectionStrings.ConnectionStrings["DevFlowAlmConnection"]?.ConnectionString;
        }
        return connStr;
    }
}
