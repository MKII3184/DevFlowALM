using DevFlowALM.BUS.Interfaces;
using DevFlowALM.BUS.Services;
using DevFlowALM.DAL.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.BUS.DependencyInjection;

/// <summary>
/// Điểm nối DI duy nhất cho tầng GUI: đăng ký tầng DAL + đúng 4 Service tương ứng 4 thành viên.
/// </summary>
public static class BusServiceCollectionExtensions
{
    public static IServiceCollection AddDevFlowApplication(this IServiceCollection services, string connectionString)
    {
        services.AddDevFlowDal(connectionString);

        services.AddTransient<IProjectBacklogService, ProjectBacklogService>(); // TV1
        services.AddTransient<ISprintTeamService, SprintTeamService>();         // TV2
        services.AddTransient<ITaskBoardService, TaskBoardService>();           // TV3
        services.AddTransient<IReleaseReportService, ReleaseReportService>();   // TV4

        return services;
    }
}
