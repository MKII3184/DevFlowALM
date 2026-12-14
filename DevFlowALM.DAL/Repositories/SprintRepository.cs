using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Repositories;

/// <summary>
/// Repository truy vấn bảng Sprints và bảng phân bổ quỹ giờ SprintAllocations (Phân hệ TV2)
/// </summary>
public class SprintRepository : ISprintRepository
{
    private readonly DevFlowDbContext _context;

    public SprintRepository(DevFlowDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lấy danh sách Sprint của Dự án, ưu tiên sắp xếp: Active lên đầu -> Planned -> Closed,
    /// giúp ComboBox trên màn hình TV2 luôn tự chọn sẵn Sprint đang chạy hiện tại.
    /// </summary>
    public async Task<List<Sprint>> GetByProjectAsync(int projectId)
    {
        var query = from s in _context.Sprints.Include(x => x.WorkItems)
                    where s.ProjectId == projectId
                    orderby s.Status == SprintStatus.Active ? 0 : (s.Status == SprintStatus.Planned ? 1 : 2),
                            s.StartDate descending
                    select s;

        return await query.AsNoTracking().ToListAsync();
    }

    public async Task<Sprint?> GetByIdAsync(int sprintId, bool track = false)
    {
        IQueryable<Sprint> source = _context.Sprints
            .Include(x => x.WorkItems)
            .Include(x => x.SprintAllocations);

        if (!track)
        {
            source = source.AsNoTracking();
        }

        var query = from s in source
                    where s.SprintId == sprintId
                    select s;

        return await query.FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsByCodeAsync(string sprintCode, int? excludeSprintId = null)
    {
        var query = from s in _context.Sprints
                    where s.SprintCode == sprintCode
                          && (!excludeSprintId.HasValue || s.SprintId != excludeSprintId.Value)
                    select s;

        return await query.AnyAsync();
    }

    /// <summary>Kiểm tra dự án đã có Sprint nào đang Active chưa (thực thi BR-06: tối đa 1 Active/Dự án)</summary>
    public async Task<bool> HasActiveSprintAsync(int projectId, int? excludeSprintId = null)
    {
        var query = from s in _context.Sprints
                    where s.ProjectId == projectId
                          && s.Status == SprintStatus.Active
                          && (!excludeSprintId.HasValue || s.SprintId != excludeSprintId.Value)
                    select s;

        return await query.AnyAsync();
    }

    public async Task AddAsync(Sprint sprint)
    {
        await _context.Sprints.AddAsync(sprint);
    }

    /// <summary>Lấy toàn bộ dòng phân bổ Capacity của đội ngũ trong 1 Sprint (kèm thông tin Developer)</summary>
    public async Task<List<SprintAllocation>> GetAllocationsBySprintAsync(int sprintId, bool track = false)
    {
        IQueryable<SprintAllocation> source = _context.SprintAllocations
            .Include(sa => sa.Sprint)
            .Include(sa => sa.Developer);

        if (!track)
        {
            source = source.AsNoTracking();
        }

        var query = from sa in source
                    where sa.SprintId == sprintId
                    orderby sa.Developer!.EmployeeCode ascending
                    select sa;

        return await query.ToListAsync();
    }

    /// <summary>Tìm dòng quỹ giờ Capacity của đúng 1 cặp (SprintId, DeveloperId)</summary>
    public async Task<SprintAllocation?> GetAllocationAsync(int sprintId, int developerId, bool track = false)
    {
        IQueryable<SprintAllocation> source = _context.SprintAllocations
            .Include(sa => sa.Developer)
            .Include(sa => sa.Sprint);

        if (!track)
        {
            source = source.AsNoTracking();
        }

        var query = from sa in source
                    where sa.SprintId == sprintId && sa.DeveloperId == developerId
                    select sa;

        return await query.FirstOrDefaultAsync();
    }

    public async Task AddAllocationAsync(SprintAllocation allocation)
    {
        await _context.SprintAllocations.AddAsync(allocation);
    }
}
