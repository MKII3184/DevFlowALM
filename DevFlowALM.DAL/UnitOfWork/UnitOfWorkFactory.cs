using DevFlowALM.DAL.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.DAL.UnitOfWork;

/// <summary>
/// Factory tạo mới UnitOfWork độc lập bằng IServiceScopeFactory của Microsoft DI.
/// Tại sao WinForms cần lớp này?
///   - MainForm sống suốt nhiều giờ; nếu dùng chung 1 DbContext duy nhất thì 2 hàm async chạy
///     cùng lúc sẽ gây lỗi Concurrency, và nếu 1 Transaction Rollback sẽ làm "bẩn" ChangeTracker.
///   - Khi mỗi nghiệp vụ ở BUS gọi "await using var uow = _uowFactory.Create()", DI mở 1 Scope mới
///     chứa 1 DbContext sạch tinh và tự động hủy sạch ngay khi hàm async kết thúc!
/// </summary>
public class UnitOfWorkFactory : IUnitOfWorkFactory
{
    private readonly IServiceScopeFactory _scopeFactory;

    // Tiêm IServiceScopeFactory có sẵn từ DI Container của Microsoft.Extensions.DependencyInjection
    public UnitOfWorkFactory(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public IUnitOfWork Create()
    {
        // Mở 1 DI Scope mới (tương đương 1 "request scope" trong ASP.NET Core)
        IServiceScope scope = _scopeFactory.CreateScope();

        // Lấy IUnitOfWork từ Scope mới (DI tự động tiêm DevFlowDbContext + 6 Repositories cùng Scope)
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        if (unitOfWork is UnitOfWork concrete)
        {
            concrete.AttachScope(scope);
        }

        return unitOfWork;
    }
}
