using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Repositories;

/// <summary>
/// Repository quản lý 3 bảng hạ tầng phát hành: ServerEnvironments, ReleasePackages, DeploymentRecords (Phân hệ TV3)
/// </summary>
public class ReleaseRepository : IReleaseRepository
{
    private readonly DevFlowDbContext _context;

    public ReleaseRepository(DevFlowDbContext context)
    {
        _context = context;
    }

    /// <summary>Lấy danh sách Server Environments của dự án theo thứ tự DEV -> STAGING -> UAT -> PRODUCTION</summary>
    public async Task<List<ServerEnvironment>> GetEnvironmentsByProjectAsync(int projectId, bool track = false)
    {
        IQueryable<ServerEnvironment> source = _context.ServerEnvironments
            .Include(e => e.CurrentRelease);

        if (!track)
        {
            source = source.AsNoTracking();
        }

        var query = from e in source
                    where e.ProjectId == projectId
                    orderby e.Tier ascending
                    select e;

        return await query.ToListAsync();
    }

    public async Task<ServerEnvironment?> GetEnvironmentByIdAsync(int environmentId, bool track = false)
    {
        IQueryable<ServerEnvironment> source = _context.ServerEnvironments
            .Include(e => e.CurrentRelease)
            .Include(e => e.Project);

        if (!track)
        {
            source = source.AsNoTracking();
        }

        var query = from e in source
                    where e.EnvironmentId == environmentId
                    select e;

        return await query.FirstOrDefaultAsync();
    }

    public async Task AddEnvironmentRangeAsync(IEnumerable<ServerEnvironment> environments)
    {
        await _context.ServerEnvironments.AddRangeAsync(environments);
    }

    /// <summary>
    /// Lấy danh sách gói ReleasePackage kèm WorkItems và lịch sử Deploy (dùng .ThenInclude() nạp đa tầng)
    /// để hiển thị chính xác số hạng mục, Story Points và cờ "Qua STG?" trên DataGridView.
    /// </summary>
    public async Task<List<ReleasePackage>> GetReleasesByProjectAsync(int projectId)
    {
        var query = from r in _context.ReleasePackages
                        .Include(x => x.WorkItems)
                        .Include(x => x.DeploymentRecords)
                            .ThenInclude(d => d.Environment)
                    where r.ProjectId == projectId
                    orderby r.CreatedAt descending, r.ReleaseId descending
                    select r;

        return await query.AsNoTracking().ToListAsync();
    }

    public async Task<ReleasePackage?> GetReleaseByIdAsync(int releaseId, bool track = false)
    {
        IQueryable<ReleasePackage> source = _context.ReleasePackages
            .Include(x => x.WorkItems)
            .Include(x => x.DeploymentRecords)
                .ThenInclude(d => d.Environment);

        if (!track)
        {
            source = source.AsNoTracking();
        }

        var query = from r in source
                    where r.ReleaseId == releaseId
                    select r;

        return await query.FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsVersionTagAsync(int projectId, string versionTag)
    {
        var query = from r in _context.ReleasePackages
                    where r.ProjectId == projectId && r.VersionTag == versionTag
                    select r;

        return await query.AnyAsync();
    }

    public async Task AddReleaseAsync(ReleasePackage release)
    {
        await _context.ReleasePackages.AddAsync(release);
    }

    public async Task<List<DeploymentRecord>> GetDeploymentHistoryByProjectAsync(int projectId)
    {
        var query = from d in _context.DeploymentRecords
                        .Include(x => x.Release)
                        .Include(x => x.PreviousRelease)
                        .Include(x => x.Environment)
                    where d.Environment!.ProjectId == projectId
                    orderby d.DeployedAt descending, d.DeploymentId descending
                    select d;

        return await query.AsNoTracking().ToListAsync();
    }

    public async Task<List<DeploymentRecord>> GetDeploymentHistoryByEnvironmentAsync(int environmentId)
    {
        var query = from d in _context.DeploymentRecords
                        .Include(x => x.Release)
                        .Include(x => x.PreviousRelease)
                    where d.EnvironmentId == environmentId
                    orderby d.DeployedAt descending, d.DeploymentId descending
                    select d;

        return await query.AsNoTracking().ToListAsync();
    }

    /// <summary>
    /// Truy vấn LINQ kiểm tra Cổng chất lượng Quality Gate (BR-11):
    /// Xác minh gói ReleaseId đã có ít nhất 1 lượt Deploy thành công trên môi trường Tier == Staging hay chưa.
    /// </summary>
    public async Task<bool> HasSuccessfulStagingDeployAsync(int releaseId)
    {
        var query = from d in _context.DeploymentRecords.Include(x => x.Environment)
                    where d.ReleaseId == releaseId
                          && d.ActionType == DeploymentAction.Deploy
                          && d.ResultStatus == DeploymentResult.Success
                          && d.Environment!.Tier == EnvironmentTier.Staging
                    select d;

        return await query.AnyAsync();
    }

    public async Task AddDeploymentRecordAsync(DeploymentRecord record)
    {
        await _context.DeploymentRecords.AddAsync(record);
    }
}
