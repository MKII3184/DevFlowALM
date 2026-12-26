using System.Text;
using DevFlowALM.BUS.Interfaces;
using DevFlowALM.DAL.Interfaces;
using DevFlowALM.Entities;
using DevFlowALM.Entities.DTOs;
using DevFlowALM.Entities.Enums;

namespace DevFlowALM.BUS.Services;

/// <summary>TV4 — Đóng gói Release, Deploy Staging -> Production, Rollback &amp; Báo cáo KPI</summary>
public class ReleaseReportService : IReleaseReportService
{
    private readonly IUnitOfWorkFactory _uowFactory;
    public ReleaseReportService(IUnitOfWorkFactory uowFactory) => _uowFactory = uowFactory;

    public async Task<List<WorkItemDto>> GetDoneUnpackagedItemsAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.WorkItems.GetDoneUnpackagedAsync(projectId);
        return list.Select(ProjectBacklogService.MapWorkItem).ToList();
    }

    public async Task<List<ReleaseDto>> GetReleasesAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.Releases.GetByProjectAsync(projectId);
        return list.Select(r => new ReleaseDto
        {
            ReleaseId = r.ReleaseId,
            ProjectId = r.ProjectId,
            VersionTag = r.VersionTag,
            Title = r.Title,
            ReleaseNotes = r.ReleaseNotes,
            Status = r.Status,
            ItemCount = r.WorkItems.Count,
            CreatedAt = r.CreatedAt,
            DeployedAt = r.DeployedAt
        }).ToList();
    }

    /// <summary>TRANSACTION #4a (TV4 — 2 bảng: Releases + WorkItems): Đóng gói các việc đã Done</summary>
    public async Task<ReleaseDto> CreateReleaseAsync(int projectId, string versionTag, string title, List<int> doneItemIds)
    {
        versionTag = (versionTag ?? string.Empty).Trim();
        title = (title ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(versionTag)) throw new ArgumentException("Version (vd: v1.1.0) không được để trống!");
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Tiêu đề phát hành không được để trống!");
        if (doneItemIds == null || doneItemIds.Count == 0) throw new ArgumentException("Hãy tick chọn ít nhất 1 công việc đã Done!");

        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            if (await uow.Releases.ExistsVersionAsync(projectId, versionTag))
                throw new InvalidOperationException($"Phiên bản '{versionTag}' đã tồn tại!");

            var items = await uow.WorkItems.GetByIdsAsync(doneItemIds, track: true);
            var sb = new StringBuilder();
            foreach (var item in items)
            {
                if (item.Status != WorkItemStatus.Done || item.ReleaseId.HasValue)
                    throw new InvalidOperationException($"Công việc '{item.ItemKey}' phải ở trạng thái Done và chưa đóng gói!");
                sb.AppendLine($"- [{item.ItemKey}] {item.Title}");
            }

            var rel = new Release
            {
                ProjectId = projectId,
                VersionTag = versionTag,
                Title = title,
                ReleaseNotes = sb.ToString().Trim(),
                Status = ReleaseStatus.Draft,
                CreatedAt = DateTime.Now
            };
            await uow.Releases.AddAsync(rel);
            await uow.SaveChangesAsync();

            foreach (var item in items)
            {
                item.ReleaseId = rel.ReleaseId;
                item.Status = WorkItemStatus.Released;
            }

            await uow.SaveChangesAsync();
            await uow.CommitTransactionAsync();

            return new ReleaseDto
            {
                ReleaseId = rel.ReleaseId,
                ProjectId = rel.ProjectId,
                VersionTag = rel.VersionTag,
                Title = rel.Title,
                ReleaseNotes = rel.ReleaseNotes,
                Status = rel.Status,
                ItemCount = items.Count,
                CreatedAt = rel.CreatedAt
            };
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task DeployToStagingAsync(int releaseId)
    {
        await using var uow = _uowFactory.Create();
        var rel = await uow.Releases.GetByIdAsync(releaseId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy bản phát hành!");

        if (rel.Status != ReleaseStatus.Draft)
            throw new InvalidOperationException("Chỉ triển khai lên Staging các bản ở trạng thái Draft!");

        rel.Status = ReleaseStatus.Staging;
        rel.DeployedAt = DateTime.Now;
        await uow.SaveChangesAsync();
    }

    public async Task DeployToProductionAsync(int releaseId)
    {
        await using var uow = _uowFactory.Create();
        var rel = await uow.Releases.GetByIdAsync(releaseId, track: true)
            ?? throw new InvalidOperationException("Không tìm thấy bản phát hành!");

        // Quality Gate: bắt buộc qua Staging trước khi lên Production
        if (rel.Status != ReleaseStatus.Staging)
            throw new InvalidOperationException("BẮT BUỘC triển khai qua STAGING trước khi đưa lên PRODUCTION!");

        rel.Status = ReleaseStatus.Production;
        rel.DeployedAt = DateTime.Now;
        await uow.SaveChangesAsync();
    }

    /// <summary>TRANSACTION #4b (TV4 — 2 bảng: Releases + WorkItems): Rollback bản lỗi &amp; mở lại Task về InProgress</summary>
    public async Task RollbackReleaseAsync(int releaseId)
    {
        await using var uow = _uowFactory.Create();
        await uow.BeginTransactionAsync();
        try
        {
            var rel = await uow.Releases.GetByIdAsync(releaseId, track: true)
                ?? throw new InvalidOperationException("Không tìm thấy bản phát hành!");

            if (rel.Status != ReleaseStatus.Production)
                throw new InvalidOperationException("Chỉ Rollback bản đang chạy ở Production!");

            rel.Status = ReleaseStatus.RolledBack;

            var items = await uow.WorkItems.GetByReleaseAsync(releaseId, track: true);
            foreach (var item in items)
            {
                item.ReleaseId = null;
                item.Status = WorkItemStatus.InProgress;
            }

            await uow.SaveChangesAsync();
            await uow.CommitTransactionAsync();
        }
        catch
        {
            await uow.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<ProjectKpiDto> GetProjectKpiAsync(int projectId)
    {
        await using var uow = _uowFactory.Create();
        var project = await uow.Projects.GetByIdAsync(projectId);
        var items = await uow.WorkItems.GetFilteredAsync(projectId);
        var releases = await uow.Releases.GetByProjectAsync(projectId);
        var live = releases.FirstOrDefault(r => r.Status == ReleaseStatus.Production);

        return new ProjectKpiDto
        {
            TotalBudget = project?.TotalBudget ?? 0m,
            SpentBudget = project?.SpentBudget ?? 0m,
            TotalTasks = items.Count,
            DoneTasks = items.Count(i => i.Status == WorkItemStatus.Done || i.Status == WorkItemStatus.Released),
            TotalReleases = releases.Count,
            LiveProdVersion = live?.VersionTag ?? "(Chưa có)"
        };
    }
}
