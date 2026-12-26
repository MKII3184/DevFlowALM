using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Repositories;

public class WorkItemRepository : IWorkItemRepository
{
    private readonly DevFlowDbContext _db;
    public WorkItemRepository(DevFlowDbContext db) => _db = db;

    public async Task<List<WorkItem>> GetFilteredAsync(int projectId, int? sprintId = null, WorkItemStatus? status = null, string? keyword = null)
    {
        var q = _db.WorkItems
            .Include(w => w.Sprint)
            .Include(w => w.Assignee)
            .AsNoTracking()
            .Where(w => w.ProjectId == projectId);

        if (sprintId.HasValue) q = q.Where(w => w.SprintId == sprintId.Value);
        if (status.HasValue) q = q.Where(w => w.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string kw = keyword.Trim();
            q = q.Where(w => w.ItemKey.Contains(kw) || w.Title.Contains(kw));
        }

        return await q.OrderByDescending(w => w.Priority).ThenBy(w => w.ItemKey).ToListAsync();
    }

    public async Task<List<WorkItem>> GetBacklogAsync(int projectId)
        => await _db.WorkItems.AsNoTracking()
            .Where(w => w.ProjectId == projectId && w.SprintId == null && w.Status == WorkItemStatus.Backlog)
            .OrderByDescending(w => w.Priority).ThenBy(w => w.ItemKey)
            .ToListAsync();

    public async Task<List<WorkItem>> GetDoneUnpackagedAsync(int projectId)
        => await _db.WorkItems.AsNoTracking()
            .Where(w => w.ProjectId == projectId && w.Status == WorkItemStatus.Done && w.ReleaseId == null)
            .OrderBy(w => w.ItemKey)
            .ToListAsync();

    public async Task<List<WorkItem>> GetByIdsAsync(List<int> ids, bool track = false)
    {
        var q = track ? _db.WorkItems : _db.WorkItems.AsNoTracking();
        return await q.Where(w => ids.Contains(w.WorkItemId)).OrderBy(w => w.ItemKey).ToListAsync();
    }

    public async Task<List<WorkItem>> GetBySprintAsync(int sprintId, bool track = false)
    {
        var q = track ? _db.WorkItems : _db.WorkItems.AsNoTracking();
        return await q.Where(w => w.SprintId == sprintId).OrderBy(w => w.ItemKey).ToListAsync();
    }

    public async Task<List<WorkItem>> GetByReleaseAsync(int releaseId, bool track = false)
    {
        var q = track ? _db.WorkItems : _db.WorkItems.AsNoTracking();
        return await q.Where(w => w.ReleaseId == releaseId).OrderBy(w => w.ItemKey).ToListAsync();
    }

    public async Task<WorkItem?> GetByIdAsync(int id, bool track = false)
    {
        var q = track ? _db.WorkItems : _db.WorkItems.AsNoTracking();
        return await q.FirstOrDefaultAsync(w => w.WorkItemId == id);
    }

    public async Task<bool> ExistsKeyAsync(string key)
        => await _db.WorkItems.AnyAsync(w => w.ItemKey == key);

    public async Task<bool> HasWorkLogsAsync(int workItemId)
        => await _db.WorkLogs.AnyAsync(l => l.WorkItemId == workItemId);

    public async Task<decimal> GetAssignedHoursAsync(int sprintId, int developerId)
        => await _db.WorkItems
            .Where(w => w.SprintId == sprintId && w.AssigneeId == developerId && w.Status != WorkItemStatus.Released)
            .SumAsync(w => (decimal?)w.EstimatedHours) ?? 0m;

    public async Task AddAsync(WorkItem item) => await _db.WorkItems.AddAsync(item);

    public void Remove(WorkItem item) => _db.WorkItems.Remove(item);
}
