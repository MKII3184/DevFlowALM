using System.Configuration;
using System.Drawing.Imaging;
using DevFlowALM.BUS.DependencyInjection;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.GUI.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.GUI;

/// <summary>
/// Điểm khởi chạy ứng dụng Windows Forms (Composition Root của mô hình Dependency Injection).
/// Luồng khởi chạy chuẩn 3 tầng:
///   1. Đọc chuỗi kết nối MySQL từ tệp cấu hình App.config (ConfigurationManager)
///   2. Cấu hình DI Container (ServiceCollection): đăng ký DAL+BUS qua AddDevFlowApplication() và các Form/UserControl
///   3. Khởi tạo CSDL Code First Migration + Seed mẫu thông qua IProjectBacklogService (tầng BUS)
///   4. Khởi tạo MainForm bằng serviceProvider.GetRequiredService<MainForm>() và chạy vòng lặp sự kiện WinForms
/// </summary>
internal static class Program
{
    [STAThread] // Bắt buộc cho ứng dụng WinForms (Single-Threaded Apartment để thao tác COM/UI Controls an toàn)
    static void Main(string[] args)
    {
        // Kích hoạt Visual Styles, High-DPI PerMonitorV2 và font mặc định của .NET 10 WinForms
        ApplicationConfiguration.Initialize();

        // ---------------------------------------------------------------------
        // BƯỚC 1: ĐỌC CHUỖI KẾT NỐI MYSQL TỪ APP.CONFIG (KHÔNG HARDCODE TRONG GUI)
        // ---------------------------------------------------------------------
        string? connStr = ResolveConnectionString();
        if (string.IsNullOrWhiteSpace(connStr) || connStr.Contains("YOUR_MYSQL_PASSWORD", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(
                "Chưa cấu hình mật khẩu MySQL trong tệp cấu hình!\n\n" +
                "Vui lòng mở tệp DevFlowALM.GUI/App.config và thay 'YOUR_MYSQL_PASSWORD' bằng mật khẩu MySQL trên máy bạn\n" +
                "(hoặc tạo tệp App.local.config / đặt biến môi trường DEVFLOW_MYSQL_CONN).",
                "Lỗi cấu hình chuỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // ---------------------------------------------------------------------
        // BƯỚC 2: CẤU HÌNH DEPENDENCY INJECTION (Microsoft.Extensions.DependencyInjection)
        // ---------------------------------------------------------------------
        var services = new ServiceCollection();

        // Đăng ký toàn bộ tầng DAL + BUS qua 1 hàm mở rộng của BUS
        // (Project DevFlowALM.GUI không hề tham chiếu DevFlowALM.DAL hay EF Core!)
        services.AddDevFlowApplication(connStr);

        // Đăng ký 4 UserControl phân hệ của 3 thành viên và MainForm với vòng đời Transient
        // Khi MainForm được yêu cầu, DI Container sẽ tự động tạo và tiêm cả 4 UserControl cùng Services vào Constructor
        services.AddTransient<UcDashboardOverview>();
        services.AddTransient<UcProjectAndBacklog>();
        services.AddTransient<UcSprintAndKanban>();
        services.AddTransient<UcReleaseAndCosting>();
        services.AddTransient<MainForm>();

        using ServiceProvider serviceProvider = services.BuildServiceProvider();

        // ---------------------------------------------------------------------
        // BƯỚC 3: TỰ ĐỘNG CHẠY MIGRATION & SEED DỮ LIỆU MẪU QUA TẦNG BUS
        // ---------------------------------------------------------------------
        try
        {
            var projectService = serviceProvider.GetRequiredService<IProjectBacklogService>();
            projectService.InitializeSystemAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể kết nối hoặc khởi tạo Cơ sở dữ liệu MySQL (DevFlowAlmDb).\n" +
                "Vui lòng kiểm tra dịch vụ MySQL và chuỗi kết nối trong App.config!\n\n" +
                "Chi tiết lỗi: " + ex.Message,
                "Lỗi kết nối MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // ---------------------------------------------------------------------
        // BƯỚC 4: KHỞI CHẠY MAINFORM TỪ DI CONTAINER
        // ---------------------------------------------------------------------
        var mainForm = serviceProvider.GetRequiredService<MainForm>();

        // Chế độ chụp ảnh kiểm thử giao diện tự động (chỉ kích hoạt khi chạy CLI kèm cờ --verify-ui-screenshots)
        if (args.Length >= 2 && args[0] == "--verify-ui-screenshots")
        {
            string outDir = args[1];
            Directory.CreateDirectory(outDir);
            Application.ThreadException += (_, te) =>
            {
                File.AppendAllText(Path.Combine(outDir, "verify_error.log"), te.Exception + "\r\n---\r\n");
                mainForm.Close();
            };
            mainForm.SuppressCloseConfirmation = true;
            mainForm.Shown += async (_, _) =>
            {
                try
                {
                    await Task.Delay(1200);
                    Application.DoEvents();

                    (string file, int mainTab, int subTab)[] views =
                    {
                        ("01_dashboard.png", 0, 0),
                        ("02_backlog.png", 1, 0),
                        ("03_projects_devs.png", 1, 1),
                        ("04_sprint_kanban.png", 2, 0),
                        ("05_release_servers.png", 3, 0),
                        ("06_worklog_costing.png", 3, 1)
                    };

                    foreach (var (file, mainTab, subTab) in views)
                    {
                        File.AppendAllText(Path.Combine(outDir, "trace.log"), $"Switching to {file}...\r\n");
                        await mainForm.SelectViewForVerificationAsync(mainTab, subTab);
                        await Task.Delay(400);
                        Application.DoEvents();

                        using var bmp = new Bitmap(mainForm.Width, mainForm.Height);
                        mainForm.DrawToBitmap(bmp, new Rectangle(0, 0, mainForm.Width, mainForm.Height));
                        bmp.Save(Path.Combine(outDir, file), ImageFormat.Png);
                        File.AppendAllText(Path.Combine(outDir, "trace.log"), $"Saved {file}\r\n");
                    }
                    File.WriteAllText(Path.Combine(outDir, "status.txt"), "OK");
                }
                catch (Exception ex)
                {
                    File.AppendAllText(Path.Combine(outDir, "verify_error.log"), ex + "\r\n");
                }
                finally
                {
                    mainForm.Close();
                }
            };
        }

        // Bắt đầu vòng lặp thông điệp Windows (Message Loop)
        Application.Run(mainForm);
    }

    /// <summary>
    /// Đọc chuỗi kết nối MySQL theo thứ tự ưu tiên:
    ///   1. App.config chuẩn (nếu người dùng đã thay YOUR_MYSQL_PASSWORD bằng mật khẩu thật)
    ///   2. Biến môi trường DEVFLOW_MYSQL_CONN (tùy chọn cho CI/CD hoặc làm việc nhóm)
    ///   3. Tệp App.local.config cạnh file chạy (bị .gitignore bỏ qua để không đẩy mật khẩu lên GitHub)
    /// </summary>
    private static string? ResolveConnectionString()
    {
        string? connStr = ConfigurationManager.ConnectionStrings["DevFlowAlmConnection"]?.ConnectionString;
        if (!string.IsNullOrWhiteSpace(connStr) && !connStr.Contains("YOUR_MYSQL_PASSWORD", StringComparison.OrdinalIgnoreCase))
            return connStr;

        string? envConn = Environment.GetEnvironmentVariable("DEVFLOW_MYSQL_CONN");
        if (!string.IsNullOrWhiteSpace(envConn))
            return envConn;

        string localCfgPath = Path.Combine(AppContext.BaseDirectory, "App.local.config");
        if (File.Exists(localCfgPath))
        {
            var fileMap = new ExeConfigurationFileMap { ExeConfigFilename = localCfgPath };
            var localConfig = ConfigurationManager.OpenMappedExeConfiguration(fileMap, ConfigurationUserLevel.None);
            string? localConn = localConfig.ConnectionStrings.ConnectionStrings["DevFlowAlmConnection"]?.ConnectionString;
            if (!string.IsNullOrWhiteSpace(localConn))
                return localConn;
        }

        return connStr;
    }
}
