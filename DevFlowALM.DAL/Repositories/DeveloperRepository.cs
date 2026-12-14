using DevFlowALM.DAL.Context;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevFlowALM.DAL.Repositories;

/// <summary>
/// Repository truy vấn & cập nhật bảng Developers bằng LINQ bất đồng bộ
/// </summary>
public class DeveloperRepository : IDeveloperRepository
{
    private readonly DevFlowDbContext _context;

    public DeveloperRepository(DevFlowDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lấy danh sách Developer (kèm .Include(AssignedWorkItems) để đếm số Task đang đảm nhận),
    /// hỗ trợ lọc chỉ lấy nhân sự đang hoạt động (activeOnly = true) cho ComboBox & khởi tạo Sprint.
    /// </summary>
    public async Task<List<Developer>> GetAllAsync(bool activeOnly = false)
    {
        var query = from d in _context.Developers.Include(x => x.AssignedWorkItems)
                    where !activeOnly || d.IsActive
                    orderby d.EmployeeCode ascending
                    select d;

        return await query.AsNoTracking().ToListAsync();
    }

    public async Task<Developer?> GetByIdAsync(int developerId, bool track = false)
    {
        IQueryable<Developer> source = _context.Developers;
        if (!track)
        {
            source = source.AsNoTracking();
        }

        var query = from d in source
                    where d.DeveloperId == developerId
                    select d;

        return await query.FirstOrDefaultAsync();
    }

    /// <summary>Kiểm tra trùng mã nhân viên EmployeeCode (BR-01)</summary>
    public async Task<bool> ExistsByCodeAsync(string employeeCode, int? excludeDeveloperId = null)
    {
        var query = from d in _context.Developers
                    where d.EmployeeCode == employeeCode
                          && (!excludeDeveloperId.HasValue || d.DeveloperId != excludeDeveloperId.Value)
                    select d;

        return await query.AnyAsync();
    }

    public async Task AddAsync(Developer developer)
    {
        await _context.Developers.AddAsync(developer);
    }
}
