using DevFlowALM.BUS.Interfaces;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.BUS.Services;

/// <summary>TV3 — Giao việc vào Sprint (Capacity Guard), Kanban &amp; Chấm công WorkLog trừ Ngân sách</summary>
public class TaskBoardService : ITaskBoardService
{
    private readonly IUnitOfWorkFactory _uowFactory;
    public TaskBoardService(IUnitOfWorkFactory uowFactory) => _uowFactory = uowFactory;

    public async Task<List<WorkItemDto>> GetBacklogItemsAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.WorkItems.GetBacklogAsync(projectId);
        return list.Select(ProjectBacklogService.MapWorkItem).ToList();
    }

    public async Task<List<WorkItemDto>> GetSprintTasksAsync(int sprintId)
    {
        await using var uow = _uowFactory.Create();
        var sprint = await uow.Sprints.GetByIdAsync(sprintId);
        if (sprint == null) return new List<WorkItemDto>();

        var list = await uow.WorkItems.GetFilteredAsync(sprint.ProjectId, sprintId: sprintId);
        return list.Select(ProjectBacklogService.MapWorkItem).ToList();
    }

    /// <summary>TRANSACTION #3a (TV3 — Capacity Guard): Vượt quỹ giờ Dev -> Rollback toàn bộ lô giao việc</summary>
    public async Task AssignTasksToSprintAsync(int sprintId, int developerId, List<int> workItemIds)
    {
        if (workItemIds == null || workItemIds.Count == 0)
            throw new ArgumentException("Hãy chọn ít nhất 1 công việc từ Backlog!");

        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            var sprint = await uow.Sprints.GetByIdAsync(sprintId)
                ?? throw new InvalidOperationException("Không tìm thấy Sprint!");
            if (sprint.Status == SprintStatus.Closed)
                throw new InvalidOperationException("Không thể giao việc vào Sprint đã đóng!");

            var dev = await uow.Developers.GetByIdAsync(developerId)
                ?? throw new InvalidOperationException("Không tìm thấy Developer!");
            if (!dev.IsActive)
                throw new InvalidOperationException($"Nhân sự '{dev.FullName}' đang tạm ngưng!");

            var items = await uow.WorkItems.GetByIdsAsync(workItemIds, track: true);
            if (items.Count == 0)
                throw new InvalidOperationException("Không tìm thấy công việc đã chọn!");

            decimal currentHours = await uow.WorkItems.GetAssignedHoursAsync(sprintId, developerId);
            decimal addingHours = items.Sum(i => i.EstimatedHours);

            foreach (var item in items)
            {
                if (item.Status != WorkItemStatus.Backlog || item.SprintId.HasValue)
                    throw new InvalidOperationException($"Công việc '{item.ItemKey}' không còn ở Backlog!");

                item.SprintId = sprintId;
                item.AssigneeId = developerId;
                item.Status = WorkItemStatus.Todo;
            }

            await uow.SaveChangesAsync();

            if (currentHours + addingHours > dev.CapacityHours)
            {
                throw new InvalidOperationException(
                    $"VƯỢT QUÁ TẢI (CAPACITY GUARD)!\n" +
                    $"{dev.FullName}: đang giao {currentHours:0.#}h + thêm {addingHours:0.#}h = {currentHours + addingHours:0.#}h > tối đa {dev.CapacityHours:0.#}h.\n" +
                    $"Đã Rollback toàn bộ lô công việc về Backlog!");
            }

            await uow.CommitTransactionAsync();
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task ChangeTaskStatusAsync(int workItemId, WorkItemStatus newStatus)
    {
        await using var uow = _uowFactory.Create();
        var item = await uow.WorkItems.GetByIdAsync(workItemId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy công việc!");

        if (item.Status == WorkItemStatus.Released)
            throw new InvalidOperationException("Công việc đã phát hành, không đổi trạng thái ở đây!");
        if (item.Status == WorkItemStatus.Backlog)
            throw new InvalidOperationException("Hãy giao công việc vào Sprint trước khi đổi trạng thái!");
        if (item.Status == WorkItemStatus.Todo && newStatus == WorkItemStatus.Done)
            throw new InvalidOperationException("Không thể nhảy cóc từ Todo lên Done! Hãy qua InProgress trước.");

        item.Status = newStatus;
        await uow.SaveChangesAsync();
    }

    public async Task<List<WorkLogDto>> GetWorkLogsAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var logs = await uow.WorkLogs.GetByProjectAsync(projectId);
        return logs.Select(l => new WorkLogDto
        {
            WorkLogId = l.WorkLogId,
            ItemKey = l.WorkItem?.ItemKey ?? "",
            DeveloperName = l.Developer?.FullName ?? "",
            WorkDate = l.WorkDate,
            HoursSpent = l.HoursSpent,
            CostAmount = l.CostAmount,
            Note = l.Note
        }).ToList();
    }

    /// <summary>TRANSACTION #3b (TV3 — 3 bảng: WorkLogs + WorkItems + Projects): Chấm công trừ ngân sách</summary>
    public async Task<WorkLogDto> LogWorkAsync(int workItemId, int developerId, DateTime workDate, decimal hours, string note)
    {
        if (hours <= 0 || hours > 16) throw new ArgumentException("Số giờ chấm công phải từ 0.5 đến 16 giờ!");
        if (workDate.Date > DateTime.Today) throw new ArgumentException("Ngày làm việc không được ở tương lai!");

        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            var item = await uow.WorkItems.GetByIdAsync(workItemId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy công việc!");
            if (item.Status == WorkItemStatus.Backlog || item.Status == WorkItemStatus.Released)
                throw new InvalidOperationException("Chỉ chấm công cho việc đang chạy trong Sprint!");

            var dev = await uow.Developers.GetByIdAsync(developerId)
                ?? throw new InvalidOperationException("Không tìm thấy Developer!");
            var project = await uow.Projects.GetByIdAsync(item.ProjectId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy Dự án!");

            decimal cost = Math.Round(hours * dev.HourlyRate, 2);

            // Bảng 1: WorkLogs
            var log = new WorkLog
            {
                WorkItemId = workItemId,
                DeveloperId = developerId,
                WorkDate = workDate.Date,
                HoursSpent = hours,
                CostAmount = cost,
                Note = string.IsNullOrWhiteSpace(note) ? "Thực hiện công việc" : note.Trim()
            };
            await uow.WorkLogs.AddAsync(log);

            // Bảng 2: WorkItems (cộng giờ thực tế & tự chuyển Todo -> InProgress)
            item.ActualHours += hours;
            if (item.Status == WorkItemStatus.Todo)
                item.Status = WorkItemStatus.InProgress;

            // Bảng 3: Projects (khấu trừ ngân sách & chặn vượt trần)
            project.SpentBudget += cost;
            await uow.SaveChangesAsync();

            if (project.SpentBudget > project.TotalBudget)
            {
                throw new InvalidOperationException(
                    $"VƯỢT NGÂN SÁCH DỰ ÁN!\n" +
                    $"Tổng chi mới ({project.SpentBudget:N0}đ) > Ngân sách ({project.TotalBudget:N0}đ).\n" +
                    $"Đã Rollback toàn bộ 3 bảng!");
            }

            await uow.CommitTransactionAsync();

            return new WorkLogDto
            {
                WorkLogId = log.WorkLogId,
                ItemKey = item.ItemKey,
                DeveloperName = dev.FullName,
                WorkDate = log.WorkDate,
                HoursSpent = log.HoursSpent,
                CostAmount = log.CostAmount,
                Note = log.Note
            };
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }
}
