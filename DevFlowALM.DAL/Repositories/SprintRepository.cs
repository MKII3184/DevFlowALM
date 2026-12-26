using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Repositories;

public class SprintRepository : ISprintRepository
{
    private readonly DevFlowDbContext _db;
    public SprintRepository(DevFlowDbContext db) => _db = db;

    public async Task<List<Sprint>> GetByProjectAsync(int projectId)
        => await _db.Sprints.Include(s => s.WorkItems).AsNoTracking()
            .Where(s => s.ProjectId == projectId)
            .OrderByDescending(s => s.Status == SprintStatus.Active)
            .ThenByDescending(s => s.SprintId)
            .ToListAsync();

    public async Task<Sprint?> GetByIdAsync(int id, bool track = false)
    {
        var q = track ? _db.Sprints : _db.Sprints.AsNoTracking();
        return await q.FirstOrDefaultAsync(s => s.SprintId == id);
    }

    public async Task<Sprint?> GetActiveByProjectAsync(int projectId)
        => await _db.Sprints.AsNoTracking()
            .FirstOrDefaultAsync(s => s.ProjectId == projectId && s.Status == SprintStatus.Active);

    public async Task<bool> ExistsCodeAsync(string code)
        => await _db.Sprints.AnyAsync(s => s.SprintCode == code);

    public async Task<bool> HasOtherActiveAsync(int projectId, int excludeSprintId)
        => await _db.Sprints.AnyAsync(s => s.ProjectId == projectId && s.Status == SprintStatus.Active && s.SprintId != excludeSprintId);

    public async Task AddAsync(Sprint sprint) => await _db.Sprints.AddAsync(sprint);
}
