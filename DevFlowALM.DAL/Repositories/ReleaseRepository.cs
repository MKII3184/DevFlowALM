using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Repositories;

public class ReleaseRepository : IReleaseRepository
{
    private readonly DevFlowDbContext _db;
    public ReleaseRepository(DevFlowDbContext db) => _db = db;

    public async Task<List<Release>> GetByProjectAsync(int projectId)
        => await _db.Releases.Include(r => r.WorkItems).AsNoTracking()
            .Where(r => r.ProjectId == projectId)
            .OrderByDescending(r => r.ReleaseId)
            .ToListAsync();

    public async Task<Release?> GetByIdAsync(int id, bool track = false)
    {
        var q = track ? _db.Releases : _db.Releases.AsNoTracking();
        return await q.FirstOrDefaultAsync(r => r.ReleaseId == id);
    }

    public async Task<bool> ExistsVersionAsync(int projectId, string versionTag)
        => await _db.Releases.AnyAsync(r => r.ProjectId == projectId && r.VersionTag == versionTag);

    public async Task<Release?> GetCurrentProductionAsync(int projectId, bool track = false)
    {
        var q = track ? _db.Releases : _db.Releases.AsNoTracking();
        return await q.FirstOrDefaultAsync(r => r.ProjectId == projectId && r.Status == ReleaseStatus.Production);
    }

    public async Task AddAsync(Release release) => await _db.Releases.AddAsync(release);
}
