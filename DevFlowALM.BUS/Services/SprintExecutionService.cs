using DevFlowALM.BUS.Interfaces;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.BUS.Services;

/// <summary>
/// Cài đặt tầng Nghiệp vụ (BUS) cho Phân hệ Thành viên 2:
///   - Tạo chu kỳ Sprint kèm tự động khởi tạo bảng quỹ giờ Capacity (SprintAllocations)
///   - Transaction #2: Phân bổ hàng loạt Product Backlog vào Sprint kèm Chốt chặn Capacity Guard (BR-05)
///   - Điều phối Kanban tuân thủ đồ thị State Machine (BR-07) & ghi Audit Trail (WorkItemHistories)
///   - Transaction #3: Đóng Sprint Active và tự động Rollover các Task tồn đọng sang Sprint kế / Backlog
/// </summary>
public class SprintExecutionService : ISprintExecutionService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public SprintExecutionService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public async Task<List<SprintDto>> GetSprintsByProjectAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var sprints = await uow.Sprints.GetByProjectAsync(projectId);

        return sprints.Select(MapSprintDto).ToList();
    }

    /// <summary>
    /// Transaction khởi tạo Sprint mới kèm bảng phân bổ quỹ giờ (SprintAllocations) cho toàn bộ Developer đang Active.
    /// Đảm bảo tính nhất quán trên 2 bảng: Sprints + SprintAllocations và tuân thủ BR-06 (chỉ 1 Sprint Active / Dự án).
    /// </summary>
    public async Task<SprintDto> CreateSprintWithAllocationsAsync(
        Sprint sprint,
        List<(int DeveloperId, decimal MaxCapacityHours)>? customCapacities = null)
    {
        if (sprint == null) throw new ArgumentNullException(nameof(sprint));
        if (string.IsNullOrWhiteSpace(sprint.SprintCode))
            throw new ArgumentException("Mã Sprint không được để trống!");
        sprint.SprintCode = sprint.SprintCode.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(sprint.SprintName))
            throw new ArgumentException("Tên Sprint không được để trống!");
        sprint.SprintName = sprint.SprintName.Trim();
        sprint.SprintGoal = (sprint.SprintGoal ?? string.Empty).Trim();

        if (sprint.EndDate.Date <= sprint.StartDate.Date)
            throw new ArgumentException("Ngày kết thúc Sprint phải lớn hơn ngày bắt đầu (BR-02)!");

        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            if (await uow.Sprints.ExistsByCodeAsync(sprint.SprintCode))
            {
                throw new InvalidOperationException($"Mã Sprint '{sprint.SprintCode}' đã tồn tại (BR-01)!");
            }

            // Kiểm tra BR-06: Mỗi dự án chỉ tối đa 1 Sprint Active tại 1 thời điểm
            if (sprint.Status == SprintStatus.Active && await uow.Sprints.HasActiveSprintAsync(sprint.ProjectId))
            {
                throw new InvalidOperationException(
                    "Quy tắc BR-06: Dự án hiện đã có một Sprint đang Active! Hãy tạo ở trạng thái Planned hoặc đóng Sprint cũ trước.");
            }

            // Bước 1 (Sprints): Lưu Sprint để nhận SprintId tự tăng
            await uow.Sprints.AddAsync(sprint);
            await uow.SaveChangesAsync();

            // Bước 2 (SprintAllocations): Khởi tạo dòng quỹ giờ cho từng thành viên trong đội
            if (customCapacities != null && customCapacities.Count > 0)
            {
                foreach (var (devId, maxHours) in customCapacities)
                {
                    if (maxHours <= 0) throw new ArgumentException("Quỹ giờ Capacity phải lớn hơn 0!");
                    await uow.Sprints.AddAllocationAsync(new SprintAllocation
                    {
                        SprintId = sprint.SprintId,
                        DeveloperId = devId,
                        MaxCapacityHours = maxHours,
                        AllocatedHours = 0m,
                        LoggedHours = 0m
                    });
                }
            }
            else
            {
                var activeDevs = await uow.Developers.GetAllAsync(activeOnly: true);
                foreach (var dev in activeDevs)
                {
                    await uow.Sprints.AddAllocationAsync(new SprintAllocation
                    {
                        SprintId = sprint.SprintId,
                        DeveloperId = dev.DeveloperId,
                        MaxCapacityHours = dev.DefaultSprintCapacityHours,
                        AllocatedHours = 0m,
                        LoggedHours = 0m
                    });
                }
            }

            await uow.SaveChangesAsync();
            await uow.CommitTransactionAsync();

            var created = await uow.Sprints.GetByIdAsync(sprint.SprintId);
            return MapSprintDto(created!);
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task ActivateSprintAsync(int sprintId)
    {
        await using var uow = _uowFactory.Create();
        var sprint = await uow.Sprints.GetByIdAsync(sprintId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy Sprint!");

        if (sprint.Status != SprintStatus.Planned)
        {
            throw new InvalidOperationException("Chỉ có thể kích hoạt Sprint đang ở trạng thái Planned!");
        }

        // Quy tắc BR-06: Chặn kích hoạt nếu dự án vẫn còn Sprint Active khác chưa đóng
        if (await uow.Sprints.HasActiveSprintAsync(sprint.ProjectId, excludeSprintId: sprintId))
        {
            throw new InvalidOperationException("Quy tắc BR-06: Dự án đã có Sprint đang Active! Cần đóng Sprint hiện tại trước.");
        }

        sprint.Status = SprintStatus.Active;
        await uow.SaveChangesAsync();
    }

    public async Task<List<SprintCapacityDto>> GetSprintCapacitiesAsync(int sprintId)
    {
        await using var uow = _uowFactory.Create();
        var allocations = await uow.Sprints.GetAllocationsBySprintAsync(sprintId);

        return allocations.Select(a => new SprintCapacityDto
        {
            SprintAllocationId = a.SprintAllocationId,
            SprintId = a.SprintId,
            SprintName = a.Sprint?.SprintName ?? string.Empty,
            DeveloperId = a.DeveloperId,
            EmployeeCode = a.Developer?.EmployeeCode ?? string.Empty,
            DeveloperName = a.Developer?.FullName ?? string.Empty,
            RoleText = a.Developer?.RoleTitle.ToString() ?? string.Empty,
            MaxCapacityHours = a.MaxCapacityHours,
            AllocatedHours = a.AllocatedHours,
            LoggedHours = a.LoggedHours
        }).ToList();
    }

    /// <summary>
    /// Điều chỉnh quỹ giờ tối đa của 1 Developer trong Sprint (VD: Dev nghỉ phép 2 ngày -> giảm từ 80h xuống 64h).
    /// Chặn giảm xuống thấp hơn tổng giờ AllocatedHours đã giao cho Dev đó!
    /// </summary>
    public async Task UpsertSprintCapacityAsync(int sprintId, int developerId, decimal maxCapacityHours)
    {
        if (maxCapacityHours <= 0 || maxCapacityHours > 160)
            throw new ArgumentException("Quỹ giờ Capacity của Developer phải nằm trong khoảng 1 đến 160 giờ!");

        await using var uow = _uowFactory.Create();
        var sprint = await uow.Sprints.GetByIdAsync(sprintId)
            ?? throw new InvalidOperationException("Không tìm thấy Sprint!");

        if (sprint.Status == SprintStatus.Closed)
            throw new InvalidOperationException("Không thể điều chỉnh Capacity của Sprint đã đóng!");

        var existing = await uow.Sprints.GetAllocationAsync(sprintId, developerId, track: true);
        if (existing == null)
        {
            await uow.Sprints.AddAllocationAsync(new SprintAllocation
            {
                SprintId = sprintId,
                DeveloperId = developerId,
                MaxCapacityHours = maxCapacityHours,
                AllocatedHours = 0m,
                LoggedHours = 0m
            });
        }
        else
        {
            if (maxCapacityHours < existing.AllocatedHours)
            {
                throw new InvalidOperationException(
                    $"Quỹ giờ mới ({maxCapacityHours:0.#}h) không được nhỏ hơn tổng giờ đã giao ({existing.AllocatedHours:0.#}h)!");
            }
            existing.MaxCapacityHours = maxCapacityHours;
        }

        await uow.SaveChangesAsync();
    }

    /// <summary>
    /// TRANSACTION #2 (Phân hệ TV2 — Chốt chặn Chống quá tải Capacity Guard BR-05):
    /// Thao tác nguyên tử trên 3 bảng:
    ///   1. WorkItems         : Gán SprintId, AssigneeId, chuyển Status từ Backlog -> Todo
    ///   2. WorkItemHistories : Ghi Audit Trail cho từng hạng mục trong lô phân bổ
    ///   3. SprintAllocations : Cộng dồn AllocatedHours cho Developer
    /// Quy tắc ACID (All-or-Nothing):
    ///   Sau khi cập nhật toàn bộ lô Task và tính AllocatedHours mới, nếu vượt > MaxCapacityHours dù chỉ 0.5h,
    ///   hệ thống ném ngoại lệ và thực thi ROLLBACK -> toàn bộ 3 bảng khôi phục nguyên vẹn, không bị gán nửa vời!
    /// </summary>
    public async Task AssignBacklogItemsToSprintAsync(int sprintId, int developerId, List<int> workItemIds, string actor)
    {
        if (workItemIds == null || workItemIds.Count == 0)
            throw new ArgumentException("Vui lòng chọn ít nhất 1 hạng mục từ Product Backlog để phân bổ!");

        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            var sprint = await uow.Sprints.GetByIdAsync(sprintId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy Sprint đích!");

            if (sprint.Status == SprintStatus.Closed)
                throw new InvalidOperationException("Không thể phân bổ công việc vào Sprint đã đóng (Closed)!");

            var developer = await uow.Developers.GetByIdAsync(developerId)
                ?? throw new InvalidOperationException("Không tìm thấy Developer được chọn!");

            if (!developer.IsActive)
                throw new InvalidOperationException($"Nhân sự '{developer.FullName}' đang ở trạng thái tạm ngưng!");

            // Tải có theo dõi (track: true) toàn bộ danh sách WorkItem được tick chọn
            var items = await uow.WorkItems.GetByIdsAsync(workItemIds, track: true);
            if (items.Count != workItemIds.Distinct().Count())
                throw new InvalidOperationException("Một số hạng mục được chọn không còn tồn tại trong CSDL!");

            foreach (var item in items)
            {
                if (item.ProjectId != sprint.ProjectId)
                    throw new InvalidOperationException($"Hạng mục '{item.ItemKey}' không thuộc cùng dự án với Sprint '{sprint.SprintCode}'!");

                if (item.Status != WorkItemStatus.Backlog || item.SprintId.HasValue)
                    throw new InvalidOperationException($"Hạng mục '{item.ItemKey}' không còn ở trạng thái Product Backlog!");
            }

            // Bước 1: Lấy hoặc tự tạo dòng SprintAllocation của cặp (SprintId, DeveloperId)
            var allocation = await uow.Sprints.GetAllocationAsync(sprintId, developerId, track: true);
            if (allocation == null)
            {
                allocation = new SprintAllocation
                {
                    SprintId = sprintId,
                    DeveloperId = developerId,
                    MaxCapacityHours = developer.DefaultSprintCapacityHours,
                    AllocatedHours = 0m,
                    LoggedHours = 0m
                };
                await uow.Sprints.AddAllocationAsync(allocation);
                await uow.SaveChangesAsync();
            }

            // Bước 2: Cập nhật WorkItems + WorkItemHistories + SprintAllocation trong phạm vi Transaction đang mở
            decimal addingHours = items.Sum(i => i.EstimatedHours);
            decimal projectedAllocated = allocation.AllocatedHours + addingHours;

            foreach (var item in items)
            {
                item.SprintId = sprintId;
                item.AssigneeId = developerId;
                item.Status = WorkItemStatus.Todo;

                await uow.WorkItems.AddHistoryAsync(new WorkItemHistory
                {
                    WorkItemId = item.WorkItemId,
                    OldStatus = WorkItemStatus.Backlog,
                    NewStatus = WorkItemStatus.Todo,
                    ChangedBy = string.IsNullOrWhiteSpace(actor) ? "Scrum Master" : actor,
                    Note = $"Phân bổ vào {sprint.SprintCode} cho {developer.FullName} ({item.EstimatedHours:0.#}h)",
                    ChangedAt = DateTime.Now
                });
            }

            allocation.AllocatedHours = projectedAllocated;
            await uow.SaveChangesAsync(); // Ghi tạm trong Transaction (chưa COMMIT)

            // Bước 3: CHỐT CHẶN CAPACITY GUARD (BR-05)
            // Nếu vượt quá 100% quỹ giờ -> ném lỗi để nhánh catch() gọi RollbackTransactionAsync() hủy sạch mọi thay đổi!
            if (allocation.AllocatedHours > allocation.MaxCapacityHours)
            {
                decimal overflow = allocation.AllocatedHours - allocation.MaxCapacityHours;
                throw new InvalidOperationException(
                    $"CHỐT CHẶN CAPACITY GUARD (BR-05) — ROLLBACK GIAO DỊCH!\n" +
                    $"Developer '{developer.FullName}' sẽ bị quá tải {overflow:0.#}h " +
                    $"({allocation.AllocatedHours:0.#}h / {allocation.MaxCapacityHours:0.#}h tối đa trong {sprint.SprintCode}).\n" +
                    $"Toàn bộ {items.Count} hạng mục đã được hoàn tác về Product Backlog!");
            }

            await uow.CommitTransactionAsync(); // Hợp lệ -> COMMIT vĩnh viễn vào MySQL
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    /// <summary>
    /// Chuyển trạng thái WorkItem trên bảng Kanban — bắt buộc tuân theo đồ thị State Machine (BR-07)
    /// và luôn ghi song song 1 bản ghi kiểm toán vào bảng WorkItemHistories trong cùng Transaction.
    /// </summary>
    public async Task TransitionWorkItemStatusAsync(int workItemId, WorkItemStatus newStatus, string actor, string note)
    {
        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            var item = await uow.WorkItems.GetByIdAsync(workItemId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy hạng mục công việc!");

            if (item.Status == newStatus)
                throw new InvalidOperationException($"Hạng mục '{item.ItemKey}' đã ở trạng thái {newStatus}!");

            if (!IsValidKanbanTransition(item.Status, newStatus))
            {
                throw new InvalidOperationException(
                    $"Quy tắc State Machine (BR-07): Không thể chuyển trực tiếp từ '{item.Status}' sang '{newStatus}'!\n" +
                    $"Luồng hợp lệ: Todo → InProgress → CodeReview → QAVerify → Done (hoặc trả lại InProgress khi có lỗi).");
            }

            WorkItemStatus oldStatus = item.Status;
            item.Status = newStatus;

            await uow.WorkItems.AddHistoryAsync(new WorkItemHistory
            {
                WorkItemId = item.WorkItemId,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                ChangedBy = string.IsNullOrWhiteSpace(actor) ? "Developer" : actor,
                Note = string.IsNullOrWhiteSpace(note) ? $"Chuyển trạng thái {oldStatus} → {newStatus}" : note.Trim(),
                ChangedAt = DateTime.Now
            });

            await uow.SaveChangesAsync();
            await uow.CommitTransactionAsync();
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<List<WorkItemHistoryDto>> GetWorkItemHistoriesAsync(int workItemId)
    {
        await using var uow = _uowFactory.Create();
        var histories = await uow.WorkItems.GetHistoriesByWorkItemIdAsync(workItemId);

        return histories.Select(h => new WorkItemHistoryDto
        {
            HistoryId = h.HistoryId,
            WorkItemId = h.WorkItemId,
            ItemKey = h.WorkItem?.ItemKey ?? string.Empty,
            TransitionText = $"{h.OldStatus} → {h.NewStatus}",
            ChangedBy = h.ChangedBy,
            Note = h.Note,
            ChangedAt = h.ChangedAt
        }).ToList();
    }

    /// <summary>
    /// TRANSACTION #3 (Phân hệ TV2 — Đóng Sprint Active & Tự động Rollover Task chưa hoàn thành):
    /// Thao tác nguyên tử trên 4 bảng:
    ///   1. Sprints           : Chuyển Sprint hiện tại sang trạng thái Closed
    ///   2. WorkItems         : Quét các Task chưa đạt Done/Released -> chuyển sang Sprint kế tiếp hoặc trả về Backlog
    ///   3. SprintAllocations : Nếu Rollover sang Sprint kế tiếp, cộng dồn AllocatedHours tại Sprint đích
    ///   4. WorkItemHistories : Lưu vết Audit Trail cho từng Task bị Rollover
    /// </summary>
    public async Task<int> CloseSprintWithRolloverAsync(int sprintId, int? targetNextSprintId, string actor)
    {
        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            var sprint = await uow.Sprints.GetByIdAsync(sprintId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy Sprint cần đóng!");

            if (sprint.Status != SprintStatus.Active)
                throw new InvalidOperationException("Chỉ có thể đóng Sprint đang ở trạng thái Active!");

            Sprint? nextSprint = null;
            if (targetNextSprintId.HasValue)
            {
                if (targetNextSprintId.Value == sprintId)
                    throw new InvalidOperationException("Sprint đích Rollover không được trùng với Sprint đang đóng!");

                nextSprint = await uow.Sprints.GetByIdAsync(targetNextSprintId.Value, track: true)
                    ?? throw new InvalidOperationException("Không tìm thấy Sprint đích để Rollover!");

                if (nextSprint.ProjectId != sprint.ProjectId)
                    throw new InvalidOperationException("Sprint đích phải thuộc cùng dự án!");

                if (nextSprint.Status == SprintStatus.Closed)
                    throw new InvalidOperationException("Không thể Rollover sang một Sprint đã đóng!");
            }

            // Bước 1: Đóng Sprint hiện tại (các Task đã Done/Released sẽ nằm lại cố định làm lịch sử Sprint này)
            sprint.Status = SprintStatus.Closed;

            // Bước 2: Lọc toàn bộ Task trong Sprint chưa hoàn thành (Status < Done)
            var sprintItems = await uow.WorkItems.GetBySprintIdAsync(sprintId, track: true);
            var unfinishedItems = sprintItems
                .Where(w => w.Status != WorkItemStatus.Done && w.Status != WorkItemStatus.Released)
                .ToList();

            foreach (var item in unfinishedItems)
            {
                WorkItemStatus oldStatus = item.Status;

                if (nextSprint != null)
                {
                    // Kịch bản A: Chuyển tiếp sang Sprint Planned kế tiếp và cộng giờ vào Capacity của Sprint đó
                    item.SprintId = nextSprint.SprintId;

                    if (item.AssigneeId.HasValue)
                    {
                        var nextAlloc = await uow.Sprints.GetAllocationAsync(nextSprint.SprintId, item.AssigneeId.Value, track: true);
                        if (nextAlloc == null)
                        {
                            var dev = await uow.Developers.GetByIdAsync(item.AssigneeId.Value);
                            nextAlloc = new SprintAllocation
                            {
                                SprintId = nextSprint.SprintId,
                                DeveloperId = item.AssigneeId.Value,
                                MaxCapacityHours = dev?.DefaultSprintCapacityHours ?? 80m,
                                AllocatedHours = 0m,
                                LoggedHours = 0m
                            };
                            await uow.Sprints.AddAllocationAsync(nextAlloc);
                            await uow.SaveChangesAsync();
                        }

                        nextAlloc.AllocatedHours += item.EstimatedHours;
                    }

                    await uow.WorkItems.AddHistoryAsync(new WorkItemHistory
                    {
                        WorkItemId = item.WorkItemId,
                        OldStatus = oldStatus,
                        NewStatus = item.Status,
                        ChangedBy = string.IsNullOrWhiteSpace(actor) ? "Scrum Master" : actor,
                        Note = $"Rollover tự động từ {sprint.SprintCode} sang {nextSprint.SprintCode}",
                        ChangedAt = DateTime.Now
                    });
                }
                else
                {
                    // Kịch bản B: Trả về Product Backlog (SprintId = null, AssigneeId = null, Status = Backlog)
                    item.SprintId = null;
                    item.AssigneeId = null;
                    item.Status = WorkItemStatus.Backlog;

                    await uow.WorkItems.AddHistoryAsync(new WorkItemHistory
                    {
                        WorkItemId = item.WorkItemId,
                        OldStatus = oldStatus,
                        NewStatus = WorkItemStatus.Backlog,
                        ChangedBy = string.IsNullOrWhiteSpace(actor) ? "Scrum Master" : actor,
                        Note = $"Trả về Product Backlog khi đóng {sprint.SprintCode}",
                        ChangedAt = DateTime.Now
                    });
                }
            }

            await uow.SaveChangesAsync();
            await uow.CommitTransactionAsync();

            return unfinishedItems.Count;
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    /// <summary>
    /// Ma trận chuyển trạng thái hợp lệ (State Machine BR-07) — chặn nhảy cóc quy trình (VD: Todo -> Done)
    /// </summary>
    private static bool IsValidKanbanTransition(WorkItemStatus current, WorkItemStatus next)
    {
        return (current, next) switch
        {
            (WorkItemStatus.Todo, WorkItemStatus.InProgress) => true,       // Dev bắt đầu code
            (WorkItemStatus.InProgress, WorkItemStatus.CodeReview) => true, // Dev mở Pull Request
            (WorkItemStatus.InProgress, WorkItemStatus.Todo) => true,       // Tạm hoãn trả về Todo
            (WorkItemStatus.CodeReview, WorkItemStatus.QAVerify) => true,   // PR đã merge -> chuyển QA
            (WorkItemStatus.CodeReview, WorkItemStatus.InProgress) => true, // Review không đạt -> sửa lại
            (WorkItemStatus.QAVerify, WorkItemStatus.Done) => true,         // QA nghiệm thu đạt chuẩn
            (WorkItemStatus.QAVerify, WorkItemStatus.InProgress) => true,   // QA phát hiện bug -> trả Dev
            (WorkItemStatus.Done, WorkItemStatus.QAVerify) => true,         // Mở kiểm định lại trước Release
            _ => false
        };
    }

    private static SprintDto MapSprintDto(Sprint s) => new()
    {
        SprintId = s.SprintId,
        ProjectId = s.ProjectId,
        SprintCode = s.SprintCode,
        SprintName = s.SprintName,
        SprintGoal = s.SprintGoal,
        StartDate = s.StartDate,
        EndDate = s.EndDate,
        Status = s.Status,
        TotalItems = s.WorkItems.Count,
        DoneItems = s.WorkItems.Count(w => w.Status == WorkItemStatus.Done || w.Status == WorkItemStatus.Released)
    };
}
