using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Admin.Dtos;
using AutoParts.Business.Features.Admin.Dtos.Dashboard;
using AutoParts.Business.Features.Admin.Dtos.Users;

namespace AutoParts.Business.Features.Admin.Interfaces;

public interface IAdminService
{
    Task<ServiceResult<List<ReportDto>>> GetPendingReportsAsync(
        int take = 50,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<ReportDto>>> GetReportsAsync(
        string? status,
        int take = 50,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ReportDetailDto>> GetReportDetailAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ReportDetailDto>> ChangeReportStatusAsync(
        int reportId,
        ChangeReportStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<SystemSettingDto>>> GetPublicSettingsAsync(
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SystemSettingDto>> GetSettingByKeyAsync(
        string key,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SystemSettingDto>> UpdateSettingAsync(
        string key,
        UpdateSystemSettingRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<BlockedKeywordDto>>> GetBlockedKeywordsAsync(
        string? scopeCode = null,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<BlockedKeywordDto>> CreateBlockedKeywordAsync(
        CreateBlockedKeywordRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<BlockedKeywordDto>> UpdateBlockedKeywordAsync(
        int id,
        UpdateBlockedKeywordRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> DeleteBlockedKeywordAsync(
        int id,
        int adminUserId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<AdminActionLogDto>>> GetLatestAdminActionsAsync(
        int take = 50,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<AuditLogDto>>> GetLatestAuditLogsAsync(
        int take = 50,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AdminUploadInventoryResponse>> GetUploadInventoryAsync(
        AdminUploadInventoryQuery query,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AdminUploadReferenceSetDto>> GetUploadReferenceSetAsync(
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> LogAdminActionAsync(
        LogAdminActionRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<AdminModerationListItemDto>>> GetListingModerationQueueAsync(
        int take = 50,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AdminListingDetailDto>> GetListingDetailAsync(
        int listingId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AdminPartRequestListResponse>> GetPartRequestsAsync(
        AdminPartRequestQuery query,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AdminPartRequestDetailDto>> GetPartRequestDetailAsync(
        int partRequestId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AdminModerationResultDto>> ChangeListingModerationStatusAsync(
        int listingId,
        AdminChangeModerationStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<AdminModerationListItemDto>>> GetSellerModerationQueueAsync(
        string? statusCode = null,
        int take = 50,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AdminSellerDetailDto>> GetSellerDetailAsync(
        int sellerProfileId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AdminModerationResultDto>> ChangeSellerModerationStatusAsync(
        int sellerProfileId,
        AdminChangeModerationStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AdminDashboardSummaryDto>> GetDashboardSummaryAsync(
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<AdminUserListItemDto>>> GetLatestUsersAsync(
        int take = 50,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<AdminUserListItemDto>>> SearchUsersAsync(
        string? query,
        int take = 50,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AdminUserDetailDto>> GetUserDetailAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AdminUserMutationResultDto>> UpdateUserRoleAsync(
        int userId,
        AdminUpdateUserRoleRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AdminUserMutationResultDto>> ChangeUserBlockStatusAsync(
        int userId,
        AdminChangeUserBlockStatusRequest request,
        CancellationToken cancellationToken = default);
}
