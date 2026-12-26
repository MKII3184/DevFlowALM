using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Repositories;

public class DeveloperRepository : IDeveloperRepository
{
    private readonly DevFlowDbContext _db;
    public DeveloperRepository(DevFlowDbContext db) => _db = db;

    public async Task<List<Developer>> GetAllAsync(bool activeOnly = false)
    {
        var q = _db.Developers.AsNoTracking().AsQueryable();
        if (activeOnly) q = q.Where(d => d.IsActive);
        return await q.OrderBy(d => d.EmployeeCode).ToListAsync();
    }

    public async Task<Developer?> GetByIdAsync(int id, bool track = false)
    {
        var q = track ? _db.Developers : _db.Developers.AsNoTracking();
        return await q.FirstOrDefaultAsync(d => d.DeveloperId == id);
    }

    public async Task<bool> ExistsCodeAsync(string code, int? excludeId = null)
        => await _db.Developers.AnyAsync(d => d.EmployeeCode == code && (!excludeId.HasValue || d.DeveloperId != excludeId.Value));

    public async Task AddAsync(Developer developer) => await _db.Developers.AddAsync(developer);
}
