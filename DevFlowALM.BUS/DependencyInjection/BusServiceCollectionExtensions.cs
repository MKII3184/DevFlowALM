using DevFlowALM.BUS.Interfaces;
using DevFlowALM.BUS.Services;
using DevFlowALM.DAL.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.BUS.DependencyInjection;

/// <summary>
/// Điểm nối Dependency Injection duy nhất mà tầng GUI (Program.cs) cần gọi.
/// Thiết kế này giấu kín tầng DAL khỏi tầng GUI — đảm bảo tuân thủ nghiêm ngặt
/// kiến trúc 3 tầng: GUI -> BUS -> DAL -> MySQL.
/// </summary>
public static class BusServiceCollectionExtensions
{
    public static IServiceCollection AddDevFlowApplication(this IServiceCollection services, string connectionString)
    {
        // Bước 1: Đăng ký toàn bộ tầng DAL (DevFlowDbContext Scoped, 6 Repositories, UnitOfWork & Factory)
        services.AddDevFlowDal(connectionString);

        // Bước 2: Đăng ký 3 Business Services với vòng đời Transient (không giữ state DB giữa các lời gọi)
        services.AddTransient<IProjectBacklogService, ProjectBacklogService>();   // Thành viên 1
        services.AddTransient<ISprintExecutionService, SprintExecutionService>(); // Thành viên 2
        services.AddTransient<IReleaseCostingService, ReleaseCostingService>();   // Thành viên 3 (Costing/Dashboard) & Thành viên 4 (Release/Deploy)

        return services;
    }
}
