using AutoParts.Core.Entities.Admin;
using AutoParts.Core.Enums;
using AutoParts.Data.Context;
using AutoParts.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Repositories.Implementations;

public class AdminRepository : IAdminRepository
{
    private readonly AutoPartsDbContext _context;

    public AdminRepository(AutoPartsDbContext context)
    {
        _context = context;
    }

    public async Task<List<Report>> GetPendingReportsAsync(int take, CancellationToken cancellationToken = default)
    {
        return await _context.Reports
            .AsNoTracking()
            .Include(report => report.ReportReasonType)
            .Where(report => report.Status == ModerationStatus.Pending)
            .OrderBy(report => report.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Report>> GetReportsAsync(
        ModerationStatus? status,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Reports
            .AsNoTracking()
            .Include(report => report.ReportReasonType)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(report => report.Status == status.Value);

        return await query
            .OrderByDescending(report => report.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<Report?> GetReportDetailAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Reports
            .AsNoTracking()
            .Include(report => report.ReportReasonType)
            .Include(report => report.StatusHistories)
            .AsSplitQuery()
            .FirstOrDefaultAsync(report => report.Id == id, cancellationToken);
    }

    public async Task<SystemSetting?> GetSettingByKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        return await _context.SystemSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(setting => setting.Key == key, cancellationToken);
    }

    public async Task<List<SystemSetting>> GetPublicSettingsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SystemSettings
            .AsNoTracking()
            .Where(setting => setting.IsPublic)
            .OrderBy(setting => setting.GroupName)
            .ThenBy(setting => setting.Key)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<BlockedKeyword>> GetActiveBlockedKeywordsAsync(string? scopeCode = null, CancellationToken cancellationToken = default)
    {
        return await _context.BlockedKeywords
            .AsNoTracking()
            .Where(keyword => keyword.IsActive &&
                (scopeCode == null || keyword.ScopeCode == scopeCode || keyword.ScopeCode == "all"))
            .OrderBy(keyword => keyword.Keyword)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AdminActionLog>> GetLatestAdminActionsAsync(int take, CancellationToken cancellationToken = default)
    {
        return await _context.AdminActionLogs
            .AsNoTracking()
            .OrderByDescending(log => log.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AuditLog>> GetLatestAuditLogsAsync(int take, CancellationToken cancellationToken = default)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .OrderByDescending(log => log.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }
}
