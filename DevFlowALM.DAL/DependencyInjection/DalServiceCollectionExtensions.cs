using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.DAL.Repositories;
using DevFlowALM.DAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.DAL.DependencyInjection;

/// <summary>
/// Extension Method đăng ký toàn bộ thành phần tầng DAL vào DI Container.
/// Được tầng BUS gọi gián tiếp qua AddDevFlowApplication() để tầng GUI không phải biết về DAL.
/// </summary>
public static class DalServiceCollectionExtensions
{
    public static IServiceCollection AddDevFlowDal(this IServiceCollection services, string connectionString)
    {
        // 1. Đăng ký DevFlowDbContext kết nối MySQL với vòng đời Scoped:
        //    Mỗi DI Scope (tạo bởi UnitOfWorkFactory) có đúng 1 phiên DbContext sạch riêng biệt.
        services.AddDbContext<DevFlowDbContext>(options =>
        {
            options.UseMySQL(connectionString);
        }, ServiceLifetime.Scoped);

        // 2. Đăng ký 6 Repository với vòng đời Scoped (chia sẻ chung DbContext trong cùng 1 UnitOfWork)
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IDeveloperRepository, DeveloperRepository>();
        services.AddScoped<IWorkItemRepository, WorkItemRepository>();
        services.AddScoped<ISprintRepository, SprintRepository>();
        services.AddScoped<IWorkLogRepository, WorkLogRepository>();
        services.AddScoped<IReleaseRepository, ReleaseRepository>();

        // 3. Đăng ký UnitOfWork (Scoped) và UnitOfWorkFactory (Singleton)
        services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
        services.AddSingleton<IUnitOfWorkFactory, UnitOfWorkFactory>();

        return services;
    }
}
