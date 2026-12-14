using System.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DevFlowALM.DAL.Context;

/// <summary>
/// Factory hỗ trợ công cụ dòng lệnh EF Core (dotnet ef migrations add / database update)
/// khởi tạo được DevFlowDbContext ngay trong project DAL ở thời điểm thiết kế (Design-Time).
/// Nhờ có lớp này, ta chạy Migration trực tiếp trên DevFlowALM.DAL mà KHÔNG cần GUI tham chiếu DAL/EF Core!
/// </summary>
public class DevFlowDesignTimeDbContextFactory : IDesignTimeDbContextFactory<DevFlowDbContext>
{
    public DevFlowDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<DevFlowDbContext>();

        string connStr = ResolveDesignTimeConnectionString();
        optionsBuilder.UseMySQL(connStr);
        return new DevFlowDbContext(optionsBuilder.Options);
    }

    /// <summary>
    /// Ưu tiên lấy chuỗi kết nối từ biến môi trường DEVFLOW_MYSQL_CONN -> App.config -> App.local.config của GUI
    /// -> fallback mẫu (không lưu mật khẩu thật trong mã nguồn công khai).
    /// </summary>
    private static string ResolveDesignTimeConnectionString()
    {
        string? envConn = Environment.GetEnvironmentVariable("DEVFLOW_MYSQL_CONN");
        if (!string.IsNullOrWhiteSpace(envConn))
            return envConn;

        string? cfgConn = ConfigurationManager.ConnectionStrings["DevFlowAlmConnection"]?.ConnectionString;
        if (!string.IsNullOrWhiteSpace(cfgConn) && !cfgConn.Contains("YOUR_MYSQL_PASSWORD", StringComparison.OrdinalIgnoreCase))
            return cfgConn;

        string[] candidatePaths =
        [
            Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "DevFlowALM.GUI", "App.local.config")),
            Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "DevFlowALM.GUI", "App.local.config")),
            Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "DevFlowALM.GUI", "App.config")),
            Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "DevFlowALM.GUI", "App.config"))
        ];

        foreach (string path in candidatePaths)
        {
            if (!File.Exists(path)) continue;
            var fileMap = new ExeConfigurationFileMap { ExeConfigFilename = path };
            var config = ConfigurationManager.OpenMappedExeConfiguration(fileMap, ConfigurationUserLevel.None);
            string? mappedConn = config.ConnectionStrings.ConnectionStrings["DevFlowAlmConnection"]?.ConnectionString;
            if (!string.IsNullOrWhiteSpace(mappedConn) && !mappedConn.Contains("YOUR_MYSQL_PASSWORD", StringComparison.OrdinalIgnoreCase))
                return mappedConn;
        }

        return "server=localhost;port=3306;database=DevFlowAlmDb;user=root;password=YOUR_MYSQL_PASSWORD;";
    }
}
