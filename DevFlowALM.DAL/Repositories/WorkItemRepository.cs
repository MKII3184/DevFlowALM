using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Repositories;

/// <summary>
/// Repository truy vấn bảng WorkItems và bảng nhật ký kiểm toán WorkItemHistories.
/// Minh họa rõ sức mạnh của LINQ Deferred Execution (ghép nhiều điều kiện lọc động vào 1 câu SQL duy nhất).
/// </summary>
public class WorkItemRepository : IWorkItemRepository
{
    private readonly DevFlowDbContext _context;

    public WorkItemRepository(DevFlowDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lọc Product Backlog / Sprint WorkItems đa tiêu chí bằng LINQ động (Phân hệ TV1 & TV2).
    /// Kỹ thuật Deferred Execution: toàn bộ mệnh đề where trên IQueryable chỉ mới xây cây biểu thức,
    /// chưa gửi xuống MySQL cho tới khi gọi "await ordered.AsNoTracking().ToListAsync()" -> chỉ tốn ĐÚNG 1 câu SQL!
    /// </summary>
    public async Task<List<WorkItem>> GetFilteredAsync(
        int projectId,
        int? sprintId = null,
        WorkItemType? itemType = null,
        WorkItemStatus? status = null,
        bool backlogOnly = false,
        string? keyword = null)
    {
        // Eager Loading 4 bảng liên quan bằng .Include() -> EF Core tự dịch sang LEFT JOIN trong MySQL
        IQueryable<WorkItem> query = from w in _context.WorkItems
                                         .Include(x => x.Project)
                                         .Include(x => x.Sprint)
                                         .Include(x => x.Assignee)
                                         .Include(x => x.Release)
                                     where w.ProjectId == projectId
                                     select w;

        // Lọc riêng Product Backlog chưa gán vào Sprint nào
        if (backlogOnly)
        {
            query = from w in query
                    where w.SprintId == null && w.Status == WorkItemStatus.Backlog
                    select w;
        }
        else if (sprintId.HasValue)
        {
            query = from w in query
                    where w.SprintId == sprintId.Value
                    select w;
        }

        // Lọc theo loại hạng mục (Feature / Bug / TechDebt / Hotfix)
        if (itemType.HasValue)
        {
            query = from w in query
                    where w.ItemType == itemType.Value
                    select w;
        }

        // Lọc theo trạng thái State Machine (Backlog..Released)
        if (status.HasValue)
        {
            query = from w in query
                    where w.Status == status.Value
                    select w;
        }

        // Tìm kiếm theo từ khóa trên cả ItemKey lẫn Title (EF Core dịch .Contains sang SQL LIKE '%kw%')
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string kw = keyword.Trim();
            query = from w in query
                    where w.ItemKey.Contains(kw) || w.Title.Contains(kw)
                    select w;
        }

        // Sắp xếp ưu tiên cao nhất (Critical) lên đầu, sau đó theo thứ tự tạo
        var ordered = from w in query
                      orderby w.Priority descending, w.WorkItemId ascending
                      select w;

        return await ordered.AsNoTracking().ToListAsync();
    }

    public async Task<WorkItem?> GetByIdAsync(int workItemId, bool track = false)
    {
        IQueryable<WorkItem> source = _context.WorkItems
            .Include(x => x.Project)
            .Include(x => x.Sprint)
            .Include(x => x.Assignee)
            .Include(x => x.Release);

        if (!track)
        {
            source = source.AsNoTracking();
        }

        var query = from w in source
                    where w.WorkItemId == workItemId
                    select w;

        return await query.FirstOrDefaultAsync();
    }

    /// <summary>
    /// Tải hàng loạt WorkItem theo danh sách ID (dịch sang SQL WHERE WorkItemId IN (...))
    /// phục vụ Transaction #2 (gán nhiều Backlog vào Sprint) và Transaction #5a (đóng gói nhiều Task vào Release).
    /// </summary>
    public async Task<List<WorkItem>> GetByIdsAsync(List<int> workItemIds, bool track = false)
    {
        IQueryable<WorkItem> source = _context.WorkItems
            .Include(x => x.Project)
            .Include(x => x.Sprint)
            .Include(x => x.Assignee);

        if (!track)
        {
            source = source.AsNoTracking();
        }

        var query = from w in source
                    where workItemIds.Contains(w.WorkItemId)
                    orderby w.WorkItemId ascending
                    select w;

        return await query.ToListAsync();
    }

    public async Task<List<WorkItem>> GetBySprintIdAsync(int sprintId, bool track = false)
    {
        IQueryable<WorkItem> source = _context.WorkItems
            .Include(x => x.Assignee)
            .Include(x => x.Project);

        if (!track)
        {
            source = source.AsNoTracking();
        }

        var query = from w in source
                    where w.SprintId == sprintId
                    orderby w.Status ascending, w.Priority descending
                    select w;

        return await query.ToListAsync();
    }

    /// <summary>Lấy danh sách WorkItem thuộc 1 ReleasePackage (dùng khi Rollback Production mở lại Task về QAVerify)</summary>
    public async Task<List<WorkItem>> GetByReleaseIdAsync(int releaseId, bool track = false)
    {
        IQueryable<WorkItem> source = _context.WorkItems;
        if (!track)
        {
            source = source.AsNoTracking();
        }

        var query = from w in source
                    where w.ReleaseId == releaseId
                    orderby w.ItemKey ascending
                    select w;

        return await query.ToListAsync();
    }

    /// <summary>Lấy các hạng mục đạt trạng thái Done và chưa thuộc bản Release nào (ứng viên đóng gói BR-10)</summary>
    public async Task<List<WorkItem>> GetDoneUnpackagedAsync(int projectId)
    {
        var query = from w in _context.WorkItems
                        .Include(x => x.Project)
                        .Include(x => x.Sprint)
                        .Include(x => x.Assignee)
                    where w.ProjectId == projectId
                          && w.Status == WorkItemStatus.Done
                          && w.ReleaseId == null
                    orderby w.ItemType descending, w.ItemKey ascending
                    select w;

        return await query.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsByKeyAsync(string itemKey, int? excludeWorkItemId = null)
    {
        var query = from w in _context.WorkItems
                    where w.ItemKey == itemKey
                          && (!excludeWorkItemId.HasValue || w.WorkItemId != excludeWorkItemId.Value)
                    select w;

        return await query.AnyAsync();
    }

    /// <summary>Kiểm tra WorkItem đã phát sinh WorkLog chưa để bảo vệ quy tắc xóa BR-04</summary>
    public async Task<bool> HasWorkLogsAsync(int workItemId)
    {
        var query = from l in _context.WorkLogs
                    where l.WorkItemId == workItemId
                    select l;

        return await query.AnyAsync();
    }

    public async Task AddAsync(WorkItem item)
    {
        await _context.WorkItems.AddAsync(item);
    }

    public void Remove(WorkItem item)
    {
        _context.WorkItems.Remove(item);
    }

    public async Task AddHistoryAsync(WorkItemHistory history)
    {
        await _context.WorkItemHistories.AddAsync(history);
    }

    /// <summary>Xóa lịch sử đi kèm trước khi xóa 1 Backlog Item hợp lệ (do ràng buộc FK DeleteBehavior.Restrict)</summary>
    public async Task RemoveHistoriesByWorkItemIdAsync(int workItemId)
    {
        var histories = await (from h in _context.WorkItemHistories
                               where h.WorkItemId == workItemId
                               select h).ToListAsync();
        if (histories.Count > 0)
        {
            _context.WorkItemHistories.RemoveRange(histories);
        }
    }

    public async Task<List<WorkItemHistory>> GetHistoriesByWorkItemIdAsync(int workItemId)
    {
        var query = from h in _context.WorkItemHistories.Include(x => x.WorkItem)
                    where h.WorkItemId == workItemId
                    orderby h.ChangedAt descending, h.HistoryId descending
                    select h;

        return await query.AsNoTracking().ToListAsync();
    }
}
