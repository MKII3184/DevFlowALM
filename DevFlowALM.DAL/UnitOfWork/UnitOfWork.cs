using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.DAL.Seed;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlowALM.DAL.UnitOfWork;

/// <summary>
/// Cài đặt cụ thể của Unit of Work.
/// Nhận DevFlowDbContext và cả 6 Repository thông qua Constructor Dependency Injection
/// (cả 7 đối tượng này đều có vòng đời Scoped nên chắc chắn dùng chung 1 phiên kết nối MySQL).
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly DevFlowDbContext _context;
    private IDbContextTransaction? _transaction;
    private IServiceScope? _ownedScope;
    private bool _disposed;

    public IProjectRepository Projects { get; }
    public IDeveloperRepository Developers { get; }
    public IWorkItemRepository WorkItems { get; }
    public ISprintRepository Sprints { get; }
    public IWorkLogRepository WorkLogs { get; }
    public IReleaseRepository Releases { get; }

    public UnitOfWork(
        DevFlowDbContext context,
        IProjectRepository projects,
        IDeveloperRepository developers,
        IWorkItemRepository workItems,
        ISprintRepository sprints,
        IWorkLogRepository workLogs,
        IReleaseRepository releases)
    {
        _context = context;
        Projects = projects;
        Developers = developers;
        WorkItems = workItems;
        Sprints = sprints;
        WorkLogs = workLogs;
        Releases = releases;
    }

    /// <summary>
    /// Gắn DI Scope sở hữu UnitOfWork này để khi kết thúc khối "await using var uow = ...",
    /// cả Transaction, DbContext và toàn bộ Repository trong Scope đều được giải phóng sạch sẽ.
    /// </summary>
    internal void AttachScope(IServiceScope scope)
    {
        _ownedScope = scope;
    }

    public async Task InitializeDatabaseAsync()
    {
        await DevFlowDbInitializer.InitializeAsync(_context);
    }

    public async Task BeginTransactionAsync()
    {
        if (_transaction != null)
        {
            return;
        }

        // Gửi lệnh START TRANSACTION xuống MySQL bất đồng bộ
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction == null)
        {
            return;
        }

        // Chốt giao dịch thành công (COMMIT) và giải phóng đối tượng transaction
        await _transaction.CommitAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction == null)
        {
            return;
        }

        // Hủy toàn bộ thay đổi đã chạy trong giao dịch (ROLLBACK) — đảm bảo tính nguyên tử ACID
        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _transaction?.Dispose();
        _transaction = null;

        // Dùng Interlocked.Exchange gán _ownedScope = null TRƯỚC khi Dispose scope
        // nhằm tránh vòng gọi lại (re-entrant) khi DI Scope giải phóng các dịch vụ Scoped của nó
        var scope = Interlocked.Exchange(ref _ownedScope, null);
        scope?.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;

        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        // Ngắt tham chiếu _ownedScope trước khi DisposeAsync để chống gọi lại đệ quy
        var scope = Interlocked.Exchange(ref _ownedScope, null);
        if (scope is IAsyncDisposable asyncScope)
        {
            await asyncScope.DisposeAsync();
        }
        else
        {
            scope?.Dispose();
        }
    }
}
