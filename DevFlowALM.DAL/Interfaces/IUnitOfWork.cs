namespace DevFlowALM.DAL.Interfaces;

/// <summary>
/// Mẫu thiết kế Unit of Work (UoW):
/// Gom toàn bộ 6 Repository dùng chung DUY NHẤT 1 đối tượng DevFlowDbContext trong cùng 1 Scope,
/// nhờ đó 1 Transaction (BeginTransactionAsync / Commit / Rollback) có thể bao trùm thao tác
/// trên nhiều bảng cùng lúc và đảm bảo tính nguyên tử ACID (hoặc thành công hết, hoặc hủy hết).
/// </summary>
public interface IUnitOfWork : IAsyncDisposable, IDisposable
{
    IProjectRepository Projects { get; }
    IDeveloperRepository Developers { get; }
    IWorkItemRepository WorkItems { get; }
    ISprintRepository Sprints { get; }
    IWorkLogRepository WorkLogs { get; }
    IReleaseRepository Releases { get; }

    /// <summary>Chạy EF Core Migration và Seed dữ liệu mẫu bất biến</summary>
    Task InitializeDatabaseAsync();

    /// <summary>Mở giao dịch SQL (START TRANSACTION trên MySQL)</summary>
    Task BeginTransactionAsync();

    /// <summary>Xác nhận ghi vĩnh viễn toàn bộ thay đổi trong Transaction (COMMIT)</summary>
    Task CommitTransactionAsync();

    /// <summary>Hoàn tác toàn bộ thay đổi trong Transaction khi có lỗi nghiệp vụ/CSDL (ROLLBACK)</summary>
    Task RollbackTransactionAsync();

    /// <summary>Đẩy các thay đổi đã theo dõi trong EF ChangeTracker xuống kết nối MySQL hiện tại</summary>
    Task<int> SaveChangesAsync();
}

/// <summary>
/// Factory tạo ra một UnitOfWork gắn với một DI ServiceScope mới cho mỗi thao tác bất đồng bộ ở tầng BUS.
/// Giải quyết triệt để bài toán vòng đời DbContext trên ứng dụng Desktop WinForms chạy dài hạn!
/// </summary>
public interface IUnitOfWorkFactory
{
    IUnitOfWork Create();
}
