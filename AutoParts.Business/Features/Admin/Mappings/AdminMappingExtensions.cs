using AutoParts.Business.Features.Admin.Dtos;
using AutoParts.Core.Entities.Admin;

namespace AutoParts.Business.Features.Admin.Mappings;

public static class AdminMappingExtensions
{
    public static ReportDto ToDto(this Report report)
    {
        return new ReportDto
        {
            Id = report.Id,
            ReporterUserId = report.ReporterUserId,
            TargetType = report.TargetEntityName,
            TargetId = report.TargetEntityId,
            ReasonName = report.ReportReasonType?.Name,
            Description = report.Description,
            StatusCode = report.Status.ToString().ToLowerInvariant(),
            ReporterName = report.ReporterName,
            ReporterEmail = report.ReporterEmail,
            ReporterPhoneNumber = report.ReporterPhoneNumber,
            UpdatedAt = report.UpdatedAt,
            CreatedAt = report.CreatedAt
        };
    }

    public static ReportDetailDto ToDetailDto(this Report report)
    {
        return new ReportDetailDto
        {
            Id = report.Id,
            ReporterUserId = report.ReporterUserId,
            TargetType = report.TargetEntityName,
            TargetId = report.TargetEntityId,
            ReasonName = report.ReportReasonType?.Name,
            Description = report.Description,
            StatusCode = report.Status.ToString().ToLowerInvariant(),
            ReporterName = report.ReporterName,
            ReporterEmail = report.ReporterEmail,
            ReporterPhoneNumber = report.ReporterPhoneNumber,
            UpdatedAt = report.UpdatedAt,
            CreatedAt = report.CreatedAt,
            ReviewedByUserId = report.ReviewedByUserId,
            ReviewedAt = report.ReviewedAt,
            ReviewNote = report.ReviewNote,
            StatusHistory = report.StatusHistories
                .OrderBy(history => history.ChangedAt)
                .Select(history => string.IsNullOrWhiteSpace(history.Reason)
                    ? $"{history.ChangedAt:O}: {history.OldStatus} -> {history.NewStatus}"
                    : $"{history.ChangedAt:O}: {history.OldStatus} -> {history.NewStatus} ({history.Reason})")
                .ToList()
        };
    }

    public static SystemSettingDto ToDto(this SystemSetting setting)
    {
        return new SystemSettingDto
        {
            Id = setting.Id,
            Key = setting.Key,
            Value = setting.Value,
            ValueType = setting.ValueType,
            Description = setting.Description,
            IsPublic = setting.IsPublic
        };
    }

    public static BlockedKeywordDto ToDto(this BlockedKeyword keyword)
    {
        return new BlockedKeywordDto
        {
            Id = keyword.Id,
            Keyword = keyword.Keyword,
            ScopeCode = keyword.ScopeCode,
            IsActive = keyword.IsActive,
            CreatedAt = keyword.CreatedAt
        };
    }

    public static AdminActionLogDto ToDto(this AdminActionLog log)
    {
        return new AdminActionLogDto
        {
            Id = log.Id,
            AdminUserId = log.AdminUserId,
            ActionCode = log.ActionCode,
            EntityName = log.TargetEntityName,
            EntityId = log.TargetEntityId,
            Description = log.Description,
            CreatedAt = log.CreatedAt
        };
    }

    public static AuditLogDto ToDto(this AuditLog log)
    {
        return new AuditLogDto
        {
            Id = log.Id,
            EntityName = log.EntityName,
            EntityId = log.EntityId,
            ActionCode = log.ActionCode,
            UserId = log.UserId,
            OldValues = log.OldValuesJson,
            NewValues = log.NewValuesJson,
            CreatedAt = log.CreatedAt
        };
    }

    public static BlockedKeyword ToEntity(this CreateBlockedKeywordRequest request)
    {
        var keyword = request.Keyword.Trim();

        return new BlockedKeyword
        {
            Keyword = keyword,
            NormalizedKeyword = NormalizeKeyword(keyword),
            ScopeCode = NormalizeScope(request.ScopeCode),
            IsActive = request.IsActive,
            CreatedByUserId = request.AdminUserId
        };
    }

    public static void ApplyUpdate(this BlockedKeyword entity, UpdateBlockedKeywordRequest request)
    {
        var keyword = request.Keyword.Trim();

        entity.Keyword = keyword;
        entity.NormalizedKeyword = NormalizeKeyword(keyword);
        entity.ScopeCode = NormalizeScope(request.ScopeCode);
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedByUserId = request.AdminUserId;
    }

    public static AdminActionLog ToEntity(this LogAdminActionRequest request)
    {
        return new AdminActionLog
        {
            AdminUserId = request.AdminUserId,
            ActionCode = request.ActionCode.Trim(),
            TargetEntityName = request.EntityName?.Trim(),
            TargetEntityId = request.EntityId,
            Description = request.Description?.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }

    private static string NormalizeKeyword(string keyword)
    {
        return keyword.Trim().ToLowerInvariant();
    }

    private static string NormalizeScope(string? scopeCode)
    {
        return string.IsNullOrWhiteSpace(scopeCode)
            ? "all"
            : scopeCode.Trim().ToLowerInvariant();
    }
}
