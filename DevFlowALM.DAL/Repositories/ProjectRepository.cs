using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Repositories;

/// <summary>
/// Repository truy vấn & cập nhật bảng Projects bằng LINQ và EF Core bất đồng bộ (Async/Await)
/// </summary>
public class ProjectRepository : IProjectRepository
{
    private readonly DevFlowDbContext _context;

    // Constructor Injection: nhận DevFlowDbContext chung Scope từ DI Container
    public ProjectRepository(DevFlowDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lấy toàn bộ dự án kèm danh sách WorkItems (dùng .Include() Eager Loading) để tính tỷ lệ hoàn thành.
    /// Sử dụng .AsNoTracking() vì chỉ phục vụ đọc hiển thị, giúp truy vấn nhanh hơn.
    /// </summary>
    public async Task<List<Project>> GetAllWithWorkItemsAsync()
    {
        var query = from p in _context.Projects.Include(x => x.WorkItems)
                    orderby p.ProjectId ascending
                    select p;

        return await query.AsNoTracking().ToListAsync();
    }

    /// <summary>
    /// Tìm 1 dự án theo khóa chính ProjectId, nạp sẵn WorkItems, Sprints và ServerEnvironments.
    /// Khi track = true: EF ChangeTracker theo dõi đối tượng để tự sinh lệnh SQL UPDATE khi gọi SaveChangesAsync().
    /// </summary>
    public async Task<Project?> GetByIdAsync(int projectId, bool track = false)
    {
        IQueryable<Project> source = _context.Projects
            .Include(p => p.WorkItems)
            .Include(p => p.Sprints)
            .Include(p => p.ServerEnvironments);

        if (!track)
        {
            source = source.AsNoTracking();
        }

        var query = from p in source
                    where p.ProjectId == projectId
                    select p;

        return await query.FirstOrDefaultAsync();
    }

    /// <summary>
    /// Truy vấn LINQ kiểm tra mã dự án ProjectCode đã tồn tại chưa (phục vụ BR-01).
    /// AnyAsync() biên dịch thành câu lệnh SQL EXISTS(...) rất tối ưu.
    /// </summary>
    public async Task<bool> ExistsByCodeAsync(string projectCode, int? excludeProjectId = null)
    {
        var query = from p in _context.Projects
                    where p.ProjectCode == projectCode
                          && (!excludeProjectId.HasValue || p.ProjectId != excludeProjectId.Value)
                    select p;

        return await query.AnyAsync();
    }

    public async Task AddAsync(Project project)
    {
        await _context.Projects.AddAsync(project);
    }

    /// <summary>
    /// Xóa an toàn toàn bộ dữ liệu liên quan đến 1 dự án theo thứ tự ngược khóa ngoại
    /// (vì CSDL cấu hình DeleteBehavior.Restrict để bảo vệ toàn vẹn dữ liệu).
    /// Dùng chủ yếu trong bộ kiểm thử tự động (Verifier) để dọn sạch dự án test tạm.
    /// </summary>
    public async Task DeleteProjectCascadeDataAsync(int projectId)
    {
        // Bước 1: Xóa DeploymentRecords thuộc các ServerEnvironment của dự án
        var envIds = await (from e in _context.ServerEnvironments
                            where e.ProjectId == projectId
                            select e.EnvironmentId).ToListAsync();

        var deployRecords = await (from d in _context.DeploymentRecords
                                   where envIds.Contains(d.EnvironmentId)
                                   select d).ToListAsync();
        if (deployRecords.Count > 0)
            _context.DeploymentRecords.RemoveRange(deployRecords);

        // Bước 2: Gỡ liên kết CurrentReleaseId trên ServerEnvironment rồi xóa ServerEnvironments
        var envs = await (from e in _context.ServerEnvironments
                          where e.ProjectId == projectId
                          select e).ToListAsync();
        foreach (var env in envs) env.CurrentReleaseId = null;
        await _context.SaveChangesAsync();

        if (envs.Count > 0)
            _context.ServerEnvironments.RemoveRange(envs);

        // Bước 3: Xóa WorkLogs, WorkItemHistories rồi tới WorkItems
        var workItemIds = await (from w in _context.WorkItems
                                 where w.ProjectId == projectId
                                 select w.WorkItemId).ToListAsync();

        var logs = await (from l in _context.WorkLogs
                          where workItemIds.Contains(l.WorkItemId)
                          select l).ToListAsync();
        if (logs.Count > 0)
            _context.WorkLogs.RemoveRange(logs);

        var histories = await (from h in _context.WorkItemHistories
                               where workItemIds.Contains(h.WorkItemId)
                               select h).ToListAsync();
        if (histories.Count > 0)
            _context.WorkItemHistories.RemoveRange(histories);

        var items = await (from w in _context.WorkItems
                           where w.ProjectId == projectId
                           select w).ToListAsync();
        if (items.Count > 0)
            _context.WorkItems.RemoveRange(items);

        // Bước 4: Xóa ReleasePackages, SprintAllocations, Sprints và cuối cùng là Project
        var releases = await (from r in _context.ReleasePackages
                              where r.ProjectId == projectId
                              select r).ToListAsync();
        if (releases.Count > 0)
            _context.ReleasePackages.RemoveRange(releases);

        var sprintIds = await (from s in _context.Sprints
                               where s.ProjectId == projectId
                               select s.SprintId).ToListAsync();

        var allocs = await (from sa in _context.SprintAllocations
                            where sprintIds.Contains(sa.SprintId)
                            select sa).ToListAsync();
        if (allocs.Count > 0)
            _context.SprintAllocations.RemoveRange(allocs);

        var sprints = await (from s in _context.Sprints
                             where s.ProjectId == projectId
                             select s).ToListAsync();
        if (sprints.Count > 0)
            _context.Sprints.RemoveRange(sprints);

        var project = await _context.Projects.FirstOrDefaultAsync(p => p.ProjectId == projectId);
        if (project != null)
            _context.Projects.Remove(project);
    }
}
