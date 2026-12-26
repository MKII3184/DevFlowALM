using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Repositories;

public class WorkLogRepository : IWorkLogRepository
{
    private readonly DevFlowDbContext _db;
    public WorkLogRepository(DevFlowDbContext db) => _db = db;

    public async Task<List<WorkLog>> GetByProjectAsync(int projectId)
        => await _db.WorkLogs
            .Include(l => l.WorkItem)
            .Include(l => l.Developer)
            .AsNoTracking()
            .Where(l => l.WorkItem != null && l.WorkItem.ProjectId == projectId)
            .OrderByDescending(l => l.WorkDate)
            .ThenByDescending(l => l.WorkLogId)
            .ToListAsync();

    public async Task AddAsync(WorkLog log) => await _db.WorkLogs.AddAsync(log);
}
