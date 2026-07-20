using AutoParts.Core.Entities.Admin;
using AutoParts.Core.Enums;

namespace AutoParts.Data.Repositories.Interfaces;

public interface IAdminRepository
{
    Task<List<Report>> GetPendingReportsAsync(int take, CancellationToken cancellationToken = default);

    Task<List<Report>> GetReportsAsync(ModerationStatus? status, int take, CancellationToken cancellationToken = default);

    Task<Report?> GetReportDetailAsync(int id, CancellationToken cancellationToken = default);

    Task<SystemSetting?> GetSettingByKeyAsync(string key, CancellationToken cancellationToken = default);

    Task<List<SystemSetting>> GetPublicSettingsAsync(CancellationToken cancellationToken = default);

    Task<List<BlockedKeyword>> GetActiveBlockedKeywordsAsync(string? scopeCode = null, CancellationToken cancellationToken = default);

    Task<List<AdminActionLog>> GetLatestAdminActionsAsync(int take, CancellationToken cancellationToken = default);

    Task<List<AuditLog>> GetLatestAuditLogsAsync(int take, CancellationToken cancellationToken = default);
}
