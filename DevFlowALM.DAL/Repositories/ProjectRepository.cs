using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly DevFlowDbContext _db;
    public ProjectRepository(DevFlowDbContext db) => _db = db;

    public async Task<List<Project>> GetAllAsync()
        => await _db.Projects.AsNoTracking().OrderBy(p => p.ProjectId).ToListAsync();

    public async Task<Project?> GetByIdAsync(int id, bool track = false)
    {
        var q = track ? _db.Projects : _db.Projects.AsNoTracking();
        return await q.FirstOrDefaultAsync(p => p.ProjectId == id);
    }

    public async Task<bool> ExistsCodeAsync(string code, int? excludeId = null)
        => await _db.Projects.AnyAsync(p => p.ProjectCode == code && (!excludeId.HasValue || p.ProjectId != excludeId.Value));

    public async Task AddAsync(Project project) => await _db.Projects.AddAsync(project);

    public void Remove(Project project) => _db.Projects.Remove(project);

    public async Task<bool> HasDependenciesAsync(int projectId)
        => await _db.WorkItems.AnyAsync(w => w.ProjectId == projectId)
           || await _db.Sprints.AnyAsync(s => s.ProjectId == projectId)
           || await _db.Releases.AnyAsync(r => r.ProjectId == projectId);

    public async Task DeleteProjectCascadeAsync(int projectId)
    {
        var itemIds = await _db.WorkItems.Where(w => w.ProjectId == projectId).Select(w => w.WorkItemId).ToListAsync();
        if (itemIds.Count > 0)
        {
            var logs = await _db.WorkLogs.Where(l => itemIds.Contains(l.WorkItemId)).ToListAsync();
            _db.WorkLogs.RemoveRange(logs);
            var items = await _db.WorkItems.Where(w => w.ProjectId == projectId).ToListAsync();
            _db.WorkItems.RemoveRange(items);
        }

        _db.Releases.RemoveRange(await _db.Releases.Where(r => r.ProjectId == projectId).ToListAsync());
        _db.Sprints.RemoveRange(await _db.Sprints.Where(s => s.ProjectId == projectId).ToListAsync());

        var project = await _db.Projects.FirstOrDefaultAsync(p => p.ProjectId == projectId);
        if (project != null) _db.Projects.Remove(project);
    }
}
