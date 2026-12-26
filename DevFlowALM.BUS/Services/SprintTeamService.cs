using DevFlowALM.BUS.Interfaces;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.BUS.Services;

/// <summary>TV2 — Quản lý Nhân sự Developer &amp; Chu kỳ Sprint (Transaction Rollover 2 bảng)</summary>
public class SprintTeamService : ISprintTeamService
{
    private readonly IUnitOfWorkFactory _uowFactory;
    public SprintTeamService(IUnitOfWorkFactory uowFactory) => _uowFactory = uowFactory;

    public async Task<List<DeveloperDto>> GetDevelopersAsync(int? projectId = null, bool activeOnly = false)
    {
        await using var uow = _uowFactory.Create();
        var devs = await uow.Developers.GetAllAsync(activeOnly);
        Sprint? activeSprint = projectId.HasValue ? await uow.Sprints.GetActiveByProjectAsync(projectId.Value) : null;

        var result = new List<DeveloperDto>();
        foreach (var d in devs)
        {
            decimal assigned = activeSprint != null
                ? await uow.WorkItems.GetAssignedHoursAsync(activeSprint.SprintId, d.DeveloperId)
                : 0m;

            result.Add(new DeveloperDto
            {
                DeveloperId = d.DeveloperId,
                EmployeeCode = d.EmployeeCode,
                FullName = d.FullName,
                RoleTitle = d.RoleTitle,
                HourlyRate = d.HourlyRate,
                CapacityHours = d.CapacityHours,
                AssignedHoursInActiveSprint = assigned,
                IsActive = d.IsActive
            });
        }
        return result;
    }

    public async Task<DeveloperDto> CreateDeveloperAsync(Developer dev)
    {
        ValidateDeveloper(dev);
        await using var uow = _uowFactory.Create();
        if (await uow.Developers.ExistsCodeAsync(dev.EmployeeCode))
            throw new InvalidOperationException($"Mã nhân viên '{dev.EmployeeCode}' đã tồn tại!");

        dev.IsActive = true;
        await uow.Developers.AddAsync(dev);
        await uow.SaveChangesAsync();

        return new DeveloperDto
        {
            DeveloperId = dev.DeveloperId,
            EmployeeCode = dev.EmployeeCode,
            FullName = dev.FullName,
            RoleTitle = dev.RoleTitle,
            HourlyRate = dev.HourlyRate,
            CapacityHours = dev.CapacityHours,
            IsActive = dev.IsActive
        };
    }

    public async Task UpdateDeveloperAsync(Developer dev)
    {
        ValidateDeveloper(dev);
        await using var uow = _uowFactory.Create();
        var existing = await uow.Developers.GetByIdAsync(dev.DeveloperId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy nhân sự!");

        existing.FullName = dev.FullName;
        existing.RoleTitle = dev.RoleTitle;
        existing.HourlyRate = dev.HourlyRate;
        existing.CapacityHours = dev.CapacityHours;
        existing.IsActive = dev.IsActive;
        await uow.SaveChangesAsync();
    }

    public async Task ToggleDeveloperActiveAsync(int developerId)
    {
        await using var uow = _uowFactory.Create();
        var existing = await uow.Developers.GetByIdAsync(developerId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy nhân sự!");

        existing.IsActive = !existing.IsActive;
        await uow.SaveChangesAsync();
    }

    public async Task<List<SprintDto>> GetSprintsByProjectAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.Sprints.GetByProjectAsync(projectId);
        return list.Select(s => new SprintDto
        {
            SprintId = s.SprintId,
            ProjectId = s.ProjectId,
            SprintCode = s.SprintCode,
            SprintName = s.SprintName,
            StartDate = s.StartDate,
            EndDate = s.EndDate,
            Status = s.Status,
            TotalItems = s.WorkItems.Count,
            DoneItems = s.WorkItems.Count(w => w.Status == WorkItemStatus.Done || w.Status == WorkItemStatus.Released)
        }).ToList();
    }

    public async Task<SprintDto> CreateSprintAsync(Sprint sprint)
    {
        sprint.SprintCode = (sprint.SprintCode ?? string.Empty).Trim().ToUpperInvariant();
        sprint.SprintName = (sprint.SprintName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(sprint.SprintCode)) throw new ArgumentException("Mã Sprint không được để trống!");
        if (string.IsNullOrWhiteSpace(sprint.SprintName)) throw new ArgumentException("Tên Sprint không được để trống!");
        if (sprint.EndDate <= sprint.StartDate) throw new ArgumentException("Ngày kết thúc phải sau ngày bắt đầu!");

        await using var uow = _uowFactory.Create();
        if (await uow.Sprints.ExistsCodeAsync(sprint.SprintCode))
            throw new InvalidOperationException($"Mã Sprint '{sprint.SprintCode}' đã tồn tại!");

        sprint.Status = SprintStatus.Planned;
        await uow.Sprints.AddAsync(sprint);
        await uow.SaveChangesAsync();

        return new SprintDto
        {
            SprintId = sprint.SprintId,
            ProjectId = sprint.ProjectId,
            SprintCode = sprint.SprintCode,
            SprintName = sprint.SprintName,
            StartDate = sprint.StartDate,
            EndDate = sprint.EndDate,
            Status = sprint.Status
        };
    }

    public async Task ActivateSprintAsync(int sprintId)
    {
        await using var uow = _uowFactory.Create();
        var sprint = await uow.Sprints.GetByIdAsync(sprintId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy Sprint!");

        if (sprint.Status != SprintStatus.Planned)
            throw new InvalidOperationException("Chỉ được kích hoạt Sprint ở trạng thái Planned!");

        if (await uow.Sprints.HasOtherActiveAsync(sprint.ProjectId, sprintId))
            throw new InvalidOperationException("Mỗi dự án chỉ được phép có 1 Sprint đang Active!");

        sprint.Status = SprintStatus.Active;
        await uow.SaveChangesAsync();
    }

    /// <summary>TRANSACTION #2 (TV2 — 2 bảng): Đóng Sprint &amp; tự chuyển các việc chưa xong về Backlog</summary>
    public async Task<int> CloseSprintAndRolloverAsync(int sprintId)
    {
        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            var sprint = await uow.Sprints.GetByIdAsync(sprintId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy Sprint!");

            if (sprint.Status != SprintStatus.Active)
                throw new InvalidOperationException("Chỉ đóng được Sprint đang Active!");

            sprint.Status = SprintStatus.Closed;

            var tasks = await uow.WorkItems.GetBySprintAsync(sprintId, track: true);
            int rolledCount = 0;
            foreach (var task in tasks)
            {
                if (task.Status != WorkItemStatus.Done && task.Status != WorkItemStatus.Released)
                {
                    task.SprintId = null;
                    task.AssigneeId = null;
                    task.Status = WorkItemStatus.Backlog;
                    rolledCount++;
                }
            }

            await uow.SaveChangesAsync();
            await uow.CommitTransactionAsync();
            return rolledCount;
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    private static void ValidateDeveloper(Developer d)
    {
        d.EmployeeCode = (d.EmployeeCode ?? string.Empty).Trim().ToUpperInvariant();
        d.FullName = (d.FullName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(d.EmployeeCode)) throw new ArgumentException("Mã nhân viên không được để trống!");
        if (string.IsNullOrWhiteSpace(d.FullName)) throw new ArgumentException("Họ tên nhân viên không được để trống!");
        if (d.HourlyRate <= 0) throw new ArgumentException("Đơn giá giờ công phải lớn hơn 0!");
        if (d.CapacityHours <= 0 || d.CapacityHours > 160) throw new ArgumentException("Quỹ giờ Capacity phải trong khoảng 1..160h!");
    }
}
