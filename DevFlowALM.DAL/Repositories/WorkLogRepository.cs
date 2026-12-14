using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Repositories;

/// <summary>
/// Repository truy vấn và ghi nhận bảng WorkLogs (Phân hệ TV3 — Timesheet & Khấu trừ Ngân sách)
/// </summary>
public class WorkLogRepository : IWorkLogRepository
{
    private readonly DevFlowDbContext _context;

    public WorkLogRepository(DevFlowDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lấy danh sách WorkLog thuộc dự án bằng LINQ kết hợp Navigation Property WorkItem.ProjectId,
    /// sắp xếp bản ghi mới nhất lên đầu.
    /// </summary>
    public async Task<List<WorkLog>> GetByProjectAsync(int projectId, int? sprintId = null)
    {
        var query = from l in _context.WorkLogs
                        .Include(x => x.WorkItem)
                        .Include(x => x.Developer)
                    where l.WorkItem!.ProjectId == projectId
                          && (!sprintId.HasValue || l.WorkItem.SprintId == sprintId.Value)
                    orderby l.WorkDate descending, l.WorkLogId descending
                    select l;

        return await query.AsNoTracking().ToListAsync();
    }

    public async Task AddAsync(WorkLog workLog)
    {
        await _context.WorkLogs.AddAsync(workLog);
    }
}
