using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Admin.Dtos;
using AutoParts.Business.Features.Admin.Dtos.Dashboard;
using AutoParts.Business.Features.Admin.Dtos.Users;
using AutoParts.Business.Features.Admin.Interfaces;
using AutoParts.Business.Features.Admin.Mappings;
using AutoParts.Core.Entities.Admin;
using AutoParts.Core.Entities.Identity;
using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Entities.Messaging;
using AutoParts.Core.Entities.Payments;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Entities.Promotions;
using AutoParts.Core.Entities.Requests;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Enums;
using AutoParts.Data.Repositories.Interfaces;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Admin.Services;

public class AdminService : IAdminService
{
    private static readonly Dictionary<string, ModerationStatus> ReportStatusMap =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["pending"] = ModerationStatus.Pending,
            ["reviewing"] = ModerationStatus.Pending,
            ["resolved"] = ModerationStatus.Approved,
            ["approved"] = ModerationStatus.Approved,
            ["rejected"] = ModerationStatus.Rejected,
            ["closed"] = ModerationStatus.Blocked,
            ["blocked"] = ModerationStatus.Blocked
        };

    private static readonly Dictionary<string, ModerationStatus> ModerationStatusMap =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["pending"] = ModerationStatus.Pending,
            ["approved"] = ModerationStatus.Approved,
            ["rejected"] = ModerationStatus.Rejected,
            ["blocked"] = ModerationStatus.Blocked
        };

    private static readonly Dictionary<string, ListingStatus> ListingModerationStatusMap =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["pending"] = ListingStatus.PendingApproval,
            ["pendingapproval"] = ListingStatus.PendingApproval,
            ["approved"] = ListingStatus.Approved,
            ["rejected"] = ListingStatus.Rejected,
            ["blocked"] = ListingStatus.Blocked
        };

    private readonly IAdminRepository _adminRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBusinessLocalizer _localizer;

    public AdminService(
        IAdminRepository adminRepository,
        IUnitOfWork unitOfWork,
        IBusinessLocalizer localizer)
    {
        _adminRepository = adminRepository;
        _unitOfWork = unitOfWork;
        _localizer = localizer;
    }

    public async Task<ServiceResult<List<ReportDto>>> GetPendingReportsAsync(
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        take = NormalizeTake(take);

        var reports = await _adminRepository.GetPendingReportsAsync(take, cancellationToken);

        return ServiceResult<List<ReportDto>>.Success(
            reports.Select(report => report.ToDto()).ToList(),
            _localizer["Admin.ReportsLoaded"]);
    }

    public async Task<ServiceResult<List<ReportDto>>> GetReportsAsync(
        string? status,
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        take = NormalizeTake(take);
        ModerationStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            if (!TryParseReportStatus(status, out var value))
                return ServiceResult<List<ReportDto>>.Failure(_localizer["Admin.InvalidReportStatus"]);
            parsedStatus = value;
        }

        var reports = await _adminRepository.GetReportsAsync(parsedStatus, take, cancellationToken);
        return ServiceResult<List<ReportDto>>.Success(
            reports.Select(report => report.ToDto()).ToList(),
            _localizer["Admin.ReportsLoaded"]);
    }

    public async Task<ServiceResult<ReportDetailDto>> GetReportDetailAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var report = await _adminRepository.GetReportDetailAsync(id, cancellationToken);
        if (report is null)
            return ServiceResult<ReportDetailDto>.Failure(_localizer["Admin.ReportNotFound"]);

        return ServiceResult<ReportDetailDto>.Success(
            await EnrichReportDetailAsync(report.ToDetailDto(), cancellationToken),
            _localizer["Admin.ReportLoaded"]);
    }

    public async Task<ServiceResult<ReportDetailDto>> ChangeReportStatusAsync(
        int reportId,
        ChangeReportStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        if (reportId <= 0)
            return ServiceResult<ReportDetailDto>.Failure(_localizer["Admin.ReportNotFound"]);

        if (request is null ||
            request.AdminUserId <= 0 ||
            string.IsNullOrWhiteSpace(request.NewStatusCode) ||
            !TryParseReportStatus(request.NewStatusCode, out var newStatus))
        {
            return ServiceResult<ReportDetailDto>.Failure(_localizer["Admin.InvalidReportStatus"]);
        }

        var report = await _unitOfWork.Repository<Report>()
            .Query()
            .Include(item => item.ReportReasonType)
            .Include(item => item.StatusHistories)
            .FirstOrDefaultAsync(item => item.Id == reportId, cancellationToken);

        if (report is null)
            return ServiceResult<ReportDetailDto>.Failure(_localizer["Admin.ReportNotFound"]);

        var oldStatus = report.Status;
        var now = DateTime.UtcNow;

        report.Status = newStatus;
        report.ReviewedByUserId = request.AdminUserId;
        report.ReviewedAt = now;
        report.ReviewNote = request.Note?.Trim();
        report.UpdatedAt = now;
        report.UpdatedByUserId = request.AdminUserId;

        report.StatusHistories.Add(new ReportStatusHistory
        {
            ReportId = report.Id,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            Reason = request.Note?.Trim(),
            ChangedByUserId = request.AdminUserId,
            ChangedAt = now
        });

        await AddAdminActionLogAsync(
            request.AdminUserId,
            "report_status_changed",
            nameof(Report),
            report.Id,
            request.Note,
            cancellationToken);

        _unitOfWork.Repository<Report>().Update(report);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<ReportDetailDto>.Success(
            await EnrichReportDetailAsync(report.ToDetailDto(), cancellationToken),
            _localizer["Admin.ReportStatusChanged"]);
    }

    public async Task<ServiceResult<List<SystemSettingDto>>> GetPublicSettingsAsync(
        CancellationToken cancellationToken = default)
    {
        var settings = await _adminRepository.GetPublicSettingsAsync(cancellationToken);

        return ServiceResult<List<SystemSettingDto>>.Success(
            settings.Select(setting => setting.ToDto()).ToList(),
            _localizer["Admin.SettingsLoaded"]);
    }

    public async Task<ServiceResult<SystemSettingDto>> GetSettingByKeyAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(key))
            return ServiceResult<SystemSettingDto>.Failure(_localizer["Admin.SettingKeyRequired"]);

        var setting = await _adminRepository.GetSettingByKeyAsync(key.Trim(), cancellationToken);
        if (setting is null)
            return ServiceResult<SystemSettingDto>.Failure(_localizer["Admin.SettingNotFound"]);

        return ServiceResult<SystemSettingDto>.Success(
            setting.ToDto(),
            _localizer["Admin.SettingLoaded"]);
    }

    public async Task<ServiceResult<SystemSettingDto>> UpdateSettingAsync(
        string key,
        UpdateSystemSettingRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(key))
            return ServiceResult<SystemSettingDto>.Failure(_localizer["Admin.SettingKeyRequired"]);

        if (request is null || request.AdminUserId <= 0)
            return ServiceResult<SystemSettingDto>.Failure(_localizer["Common.ValidationFailed"]);

        var setting = await _unitOfWork.Repository<SystemSetting>()
            .FirstOrDefaultAsync(item => item.Key == key.Trim(), cancellationToken);

        if (setting is null)
            return ServiceResult<SystemSettingDto>.Failure(_localizer["Admin.SettingNotFound"]);

        setting.Value = request.Value.Trim();
        setting.UpdatedAt = DateTime.UtcNow;
        setting.UpdatedByUserId = request.AdminUserId;

        await AddAdminActionLogAsync(
            request.AdminUserId,
            "system_setting_updated",
            nameof(SystemSetting),
            setting.Id,
            setting.Key,
            cancellationToken);

        _unitOfWork.Repository<SystemSetting>().Update(setting);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<SystemSettingDto>.Success(
            setting.ToDto(),
            _localizer["Admin.SettingUpdated"]);
    }

    public async Task<ServiceResult<List<BlockedKeywordDto>>> GetBlockedKeywordsAsync(
        string? scopeCode = null,
        CancellationToken cancellationToken = default)
    {
        var keywords = await _adminRepository.GetActiveBlockedKeywordsAsync(
            string.IsNullOrWhiteSpace(scopeCode) ? null : scopeCode.Trim().ToLowerInvariant(),
            cancellationToken);

        return ServiceResult<List<BlockedKeywordDto>>.Success(
            keywords.Select(keyword => keyword.ToDto()).ToList(),
            _localizer["Admin.BlockedKeywordsLoaded"]);
    }

    public async Task<ServiceResult<BlockedKeywordDto>> CreateBlockedKeywordAsync(
        CreateBlockedKeywordRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateBlockedKeywordRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<BlockedKeywordDto>.Failure(validationErrors);

        var keyword = request.ToEntity();

        await _unitOfWork.Repository<BlockedKeyword>().AddAsync(keyword, cancellationToken);
        await AddAdminActionLogAsync(
            request.AdminUserId,
            "blocked_keyword_created",
            nameof(BlockedKeyword),
            null,
            keyword.Keyword,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<BlockedKeywordDto>.Success(
            keyword.ToDto(),
            _localizer["Admin.BlockedKeywordCreated"]);
    }

    public async Task<ServiceResult<BlockedKeywordDto>> UpdateBlockedKeywordAsync(
        int id,
        UpdateBlockedKeywordRequest request,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return ServiceResult<BlockedKeywordDto>.Failure(_localizer["Admin.BlockedKeywordNotFound"]);

        var validationErrors = ValidateBlockedKeywordRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<BlockedKeywordDto>.Failure(validationErrors);

        var keyword = await _unitOfWork.Repository<BlockedKeyword>()
            .GetByIdAsync(id, cancellationToken);

        if (keyword is null)
            return ServiceResult<BlockedKeywordDto>.Failure(_localizer["Admin.BlockedKeywordNotFound"]);

        keyword.ApplyUpdate(request);

        await AddAdminActionLogAsync(
            request.AdminUserId,
            "blocked_keyword_updated",
            nameof(BlockedKeyword),
            keyword.Id,
            keyword.Keyword,
            cancellationToken);

        _unitOfWork.Repository<BlockedKeyword>().Update(keyword);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<BlockedKeywordDto>.Success(
            keyword.ToDto(),
            _localizer["Admin.BlockedKeywordUpdated"]);
    }

    public async Task<ServiceResult<bool>> DeleteBlockedKeywordAsync(
        int id,
        int adminUserId,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return ServiceResult<bool>.Failure(_localizer["Admin.BlockedKeywordNotFound"]);

        if (adminUserId <= 0)
            return ServiceResult<bool>.Failure(_localizer["Common.ValidationFailed"]);

        var keyword = await _unitOfWork.Repository<BlockedKeyword>()
            .GetByIdAsync(id, cancellationToken);

        if (keyword is null)
            return ServiceResult<bool>.Failure(_localizer["Admin.BlockedKeywordNotFound"]);

        _unitOfWork.Repository<BlockedKeyword>().Remove(keyword);

        await AddAdminActionLogAsync(
            adminUserId,
            "blocked_keyword_deleted",
            nameof(BlockedKeyword),
            keyword.Id,
            keyword.Keyword,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Success(true, _localizer["Admin.BlockedKeywordDeleted"]);
    }

    public async Task<ServiceResult<List<AdminActionLogDto>>> GetLatestAdminActionsAsync(
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        take = NormalizeTake(take);

        var logs = await _adminRepository.GetLatestAdminActionsAsync(take, cancellationToken);

        return ServiceResult<List<AdminActionLogDto>>.Success(
            logs.Select(log => log.ToDto()).ToList(),
            _localizer["Admin.ActionsLoaded"]);
    }

    public async Task<ServiceResult<List<AuditLogDto>>> GetLatestAuditLogsAsync(
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        take = NormalizeTake(take);

        var logs = await _adminRepository.GetLatestAuditLogsAsync(take, cancellationToken);

        return ServiceResult<List<AuditLogDto>>.Success(
            logs.Select(log => log.ToDto()).ToList(),
            _localizer["Admin.AuditLogsLoaded"]);
    }

    public async Task<ServiceResult<AdminUploadInventoryResponse>> GetUploadInventoryAsync(
        AdminUploadInventoryQuery query,
        CancellationToken cancellationToken = default)
    {
        query ??= new AdminUploadInventoryQuery();
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var items = new List<AdminUploadInventoryItemDto>();

        items.AddRange(await _unitOfWork.Repository<ListingImage>()
            .Query()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Select(image => new AdminUploadInventoryItemDto
            {
                Id = "listing-image-" + image.Id,
                SourceType = "ListingImage",
                Url = image.Url,
                PublicId = image.PublicId,
                FileName = null,
                ContentType = null,
                SizeInBytes = null,
                RelatedEntityType = "Listing",
                RelatedEntityId = image.ListingId,
                RelatedTitle = image.Listing.Title,
                RelatedSlug = image.Listing.Slug,
                OwnerUserId = image.Listing.OwnerUserId,
                SellerProfileId = image.Listing.SellerProfileId,
                ListingId = image.ListingId,
                ListingSlug = image.Listing.Slug,
                CreatedAt = image.CreatedAt,
                IsDeleted = image.IsDeleted,
                IsActive = !image.IsDeleted,
                IsPrivateMetadataOnly = false
            })
            .ToListAsync(cancellationToken));

        items.AddRange(await _unitOfWork.Repository<PartRequestImage>()
            .Query()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Select(image => new AdminUploadInventoryItemDto
            {
                Id = "part-request-image-" + image.Id,
                SourceType = "PartRequestImage",
                Url = image.Url,
                PublicId = image.PublicId,
                FileName = null,
                ContentType = null,
                SizeInBytes = null,
                RelatedEntityType = "PartRequest",
                RelatedEntityId = image.PartRequestId,
                RelatedTitle = image.PartRequest.PartName,
                OwnerUserId = image.PartRequest.UserId,
                PartRequestId = image.PartRequestId,
                CreatedAt = image.CreatedAt,
                IsDeleted = image.IsDeleted,
                IsActive = !image.IsDeleted,
                IsPrivateMetadataOnly = false
            })
            .ToListAsync(cancellationToken));

        items.AddRange(await _unitOfWork.Repository<SellerOfferImage>()
            .Query()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Select(image => new AdminUploadInventoryItemDto
            {
                Id = "seller-offer-image-" + image.Id,
                SourceType = "SellerOfferImage",
                Url = image.Url,
                PublicId = image.PublicId,
                FileName = null,
                ContentType = null,
                SizeInBytes = null,
                RelatedEntityType = "SellerOffer",
                RelatedEntityId = image.SellerOfferId,
                RelatedTitle = image.SellerOffer.Title,
                SellerProfileId = image.SellerOffer.SellerProfileId,
                SellerSlug = image.SellerOffer.SellerProfile.Slug,
                PartRequestId = image.SellerOffer.PartRequestId,
                SellerOfferId = image.SellerOfferId,
                CreatedAt = image.CreatedAt,
                IsDeleted = image.IsDeleted,
                IsActive = !image.IsDeleted,
                IsPrivateMetadataOnly = false
            })
            .ToListAsync(cancellationToken));

        var sellerProfiles = await _unitOfWork.Repository<SellerProfile>()
            .Query()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(seller => !string.IsNullOrWhiteSpace(seller.LogoUrl) ||
                !string.IsNullOrWhiteSpace(seller.CoverImageUrl))
            .Select(seller => new
            {
                seller.Id,
                seller.Name,
                seller.Slug,
                seller.OwnerUserId,
                seller.LogoUrl,
                seller.CoverImageUrl,
                seller.CreatedAt,
                seller.IsDeleted
            })
            .ToListAsync(cancellationToken);

        foreach (var seller in sellerProfiles)
        {
            if (!string.IsNullOrWhiteSpace(seller.LogoUrl))
            {
                items.Add(new AdminUploadInventoryItemDto
                {
                    Id = "seller-logo-" + seller.Id,
                    SourceType = "SellerLogo",
                    Url = seller.LogoUrl,
                    RelatedEntityType = "SellerProfile",
                    RelatedEntityId = seller.Id,
                    RelatedTitle = seller.Name,
                    RelatedSlug = seller.Slug,
                    OwnerUserId = seller.OwnerUserId,
                    SellerProfileId = seller.Id,
                    SellerSlug = seller.Slug,
                    CreatedAt = seller.CreatedAt,
                    IsDeleted = seller.IsDeleted,
                    IsActive = !seller.IsDeleted,
                    IsPrivateMetadataOnly = false
                });
            }

            if (!string.IsNullOrWhiteSpace(seller.CoverImageUrl))
            {
                items.Add(new AdminUploadInventoryItemDto
                {
                    Id = "seller-cover-" + seller.Id,
                    SourceType = "SellerCover",
                    Url = seller.CoverImageUrl,
                    RelatedEntityType = "SellerProfile",
                    RelatedEntityId = seller.Id,
                    RelatedTitle = seller.Name,
                    RelatedSlug = seller.Slug,
                    OwnerUserId = seller.OwnerUserId,
                    SellerProfileId = seller.Id,
                    SellerSlug = seller.Slug,
                    CreatedAt = seller.CreatedAt,
                    IsDeleted = seller.IsDeleted,
                    IsActive = !seller.IsDeleted,
                    IsPrivateMetadataOnly = false
                });
            }
        }

        items.AddRange(await _unitOfWork.Repository<MessageAttachment>()
            .Query()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Select(attachment => new AdminUploadInventoryItemDto
            {
                Id = "message-attachment-" + attachment.Id,
                SourceType = "MessageAttachmentMetadata",
                Url = null,
                PublicId = null,
                FileName = attachment.FileName,
                ContentType = attachment.ContentType,
                SizeInBytes = attachment.SizeInBytes,
                RelatedEntityType = "Message",
                RelatedEntityId = attachment.MessageId,
                RelatedTitle = "Private attachment metadata",
                CreatedAt = attachment.CreatedAt,
                IsDeleted = attachment.IsDeleted,
                IsActive = !attachment.IsDeleted,
                IsPrivateMetadataOnly = true
            })
            .ToListAsync(cancellationToken));

        var filtered = FilterUploadInventory(items, query)
            .OrderByDescending(item => item.CreatedAt ?? DateTime.MinValue)
            .ThenByDescending(item => item.Id, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var totalCount = filtered.Count;
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)pageSize);

        var response = new AdminUploadInventoryResponse
        {
            Items = filtered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };

        return ServiceResult<AdminUploadInventoryResponse>.Success(
            response,
            "Upload inventory loaded.");
    }

    public async Task<ServiceResult<AdminUploadReferenceSetDto>> GetUploadReferenceSetAsync(
        CancellationToken cancellationToken = default)
    {
        var references = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        AddReferences(
            references,
            await _unitOfWork.Repository<ListingImage>()
                .Query()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Select(image => new[] { image.Url, image.PublicId })
                .ToListAsync(cancellationToken));

        AddReferences(
            references,
            await _unitOfWork.Repository<PartRequestImage>()
                .Query()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Select(image => new[] { image.Url, image.PublicId })
                .ToListAsync(cancellationToken));

        AddReferences(
            references,
            await _unitOfWork.Repository<SellerOfferImage>()
                .Query()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Select(image => new[] { image.Url, image.PublicId })
                .ToListAsync(cancellationToken));

        AddReferences(
            references,
            await _unitOfWork.Repository<SellerProfile>()
                .Query()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Select(seller => new[] { seller.LogoUrl, seller.CoverImageUrl })
                .ToListAsync(cancellationToken));

        AddReferences(
            references,
            await _unitOfWork.Repository<MessageAttachment>()
                .Query()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Select(attachment => new[] { attachment.Url, attachment.PublicId })
                .ToListAsync(cancellationToken));

        return ServiceResult<AdminUploadReferenceSetDto>.Success(
            new AdminUploadReferenceSetDto { References = references },
            "Upload references loaded.");
    }

    public async Task<ServiceResult<bool>> LogAdminActionAsync(
        LogAdminActionRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null ||
            request.AdminUserId <= 0 ||
            string.IsNullOrWhiteSpace(request.ActionCode))
        {
            return ServiceResult<bool>.Failure(_localizer["Common.ValidationFailed"]);
        }

        await _unitOfWork.Repository<AdminActionLog>().AddAsync(request.ToEntity(), cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Success(true, _localizer["Admin.ActionLogged"]);
    }

    public async Task<ServiceResult<AdminDashboardSummaryDto>> GetDashboardSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var sevenDaysAgo = now.AddDays(-7);
        var listings = _unitOfWork.Repository<Listing>()
            .Query()
            .AsNoTracking()
            .Where(listing => !listing.IsDeleted);

        var sellers = _unitOfWork.Repository<SellerProfile>()
            .Query()
            .AsNoTracking()
            .Where(seller => !seller.IsDeleted);

        var partRequests = _unitOfWork.Repository<PartRequest>()
            .Query()
            .AsNoTracking()
            .Where(request => !request.IsDeleted);

        var reports = _unitOfWork.Repository<Report>()
            .Query()
            .AsNoTracking()
            .Where(report => !report.IsDeleted);

        var listingCounts = await listings.GroupBy(_ => 1).Select(group => new
        {
            Total = group.Count(),
            Pending = group.Count(x => x.Status == ListingStatus.PendingApproval),
            Approved = group.Count(x => x.Status == ListingStatus.Approved),
            Rejected = group.Count(x => x.Status == ListingStatus.Rejected),
            Blocked = group.Count(x => x.Status == ListingStatus.Blocked),
            NewLast7Days = group.Count(x => x.CreatedAt >= sevenDaysAgo)
        }).FirstOrDefaultAsync(cancellationToken);

        var sellerCounts = await sellers.GroupBy(_ => 1).Select(group => new
        {
            Active = group.Count(x => x.Status == ModerationStatus.Approved && x.IsActive),
            Pending = group.Count(x => x.Status == ModerationStatus.Pending),
            Approved = group.Count(x => x.Status == ModerationStatus.Approved),
            Rejected = group.Count(x => x.Status == ModerationStatus.Rejected),
            Blocked = group.Count(x => x.Status == ModerationStatus.Blocked)
        }).FirstOrDefaultAsync(cancellationToken);

        var userCounts = await _unitOfWork.Repository<AppUser>().Query().AsNoTracking()
            .Where(user => !user.IsDeleted).GroupBy(_ => 1).Select(group => new
            {
                Total = group.Count(),
                NewLast7Days = group.Count(x => x.CreatedAt >= sevenDaysAgo)
            }).FirstOrDefaultAsync(cancellationToken);

        var reportCounts = await reports.GroupBy(_ => 1).Select(group => new
        {
            Open = group.Count(x => x.Status == ModerationStatus.Pending),
            Pending = group.Count(x => x.Status == ModerationStatus.Pending),
            NewLast7Days = group.Count(x => x.CreatedAt >= sevenDaysAgo)
        }).FirstOrDefaultAsync(cancellationToken);

        var requestCounts = await partRequests.GroupBy(_ => 1).Select(group => new
        {
            Total = group.Count(),
            Open = group.Count(x => x.Status == PartRequestStatus.Open || x.Status == PartRequestStatus.OfferReceived),
            NewLast7Days = group.Count(x => x.CreatedAt >= sevenDaysAgo)
        }).FirstOrDefaultAsync(cancellationToken);

        var paymentCounts = await _unitOfWork.Repository<PaymentTransaction>().Query().AsNoTracking()
            .Where(x => !x.IsDeleted).GroupBy(_ => 1).Select(group => new
            {
                Total = group.Count(),
                Pending = group.Count(x => x.StatusCode.ToLower() == "pending"),
                Paid = group.Count(x => x.StatusCode.ToLower() == "paid"),
                Failed = group.Count(x => x.StatusCode.ToLower() == "failed"),
                PaidAmount = group.Where(x => x.StatusCode.ToLower() == "paid").Sum(x => (decimal?)x.Amount) ?? 0m
            }).FirstOrDefaultAsync(cancellationToken);

        var activePromotionPackages = await _unitOfWork.Repository<PromotionPackage>().Query().AsNoTracking()
            .CountAsync(x => !x.IsDeleted && x.IsActive, cancellationToken);
        var pendingPromotionRequests = await _unitOfWork.Repository<ListingPromotion>().Query().AsNoTracking()
            .CountAsync(x => !x.IsDeleted && x.PromotionStatus == "Pending", cancellationToken);
        var activePremiumListings = await _unitOfWork.Repository<ListingPromotion>().Query().AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsActive && x.PromotionStatus == "Active" && x.StartsAt <= now && x.EndsAt > now && x.PromotionPackage.EnablesPremium)
            .Select(x => x.ListingId).Distinct().CountAsync(cancellationToken);
        var activeVipListings = await _unitOfWork.Repository<ListingPromotion>().Query().AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsActive && x.PromotionStatus == "Active" && x.StartsAt <= now && x.EndsAt > now && (x.PromotionPackage.EnablesVip || x.PromotionPackage.MakesVip))
            .Select(x => x.ListingId).Distinct().CountAsync(cancellationToken);
        var activeAutoBumps = await _unitOfWork.Repository<ListingAutoBumpSubscription>().Query().AsNoTracking()
            .CountAsync(x => x.Status == "Active" && x.StartsAt <= now && x.EndsAt > now, cancellationToken);

        var oemCounts = await _unitOfWork.Repository<PartCodeCatalogItem>().Query().AsNoTracking()
            .Where(x => !x.IsDeleted).GroupBy(_ => 1).Select(group => new
            {
                Total = group.Count(),
                Unverified = group.Count(x => x.VerificationStatus == PartCodeVerificationStatus.Unverified)
            }).FirstOrDefaultAsync(cancellationToken);

        var pendingListings = listingCounts?.Pending ?? 0;
        var pendingSellers = sellerCounts?.Pending ?? 0;
        var pendingReports = reportCounts?.Pending ?? 0;
        var openPartRequests = requestCounts?.Open ?? 0;
        var unverifiedOem = oemCounts?.Unverified ?? 0;

        var summary = new AdminDashboardSummaryDto
        {
            Counts =
            [
                new() { Code = "listings_total", Label = "Total listings", Count = listingCounts?.Total ?? 0 },
                new() { Code = "listings_pending", Label = "Pending listings", Count = pendingListings },
                new() { Code = "sellers_pending", Label = "Pending sellers", Count = pendingSellers },
                new() { Code = "part_requests_total", Label = "Total part requests", Count = requestCounts?.Total ?? 0 },
                new() { Code = "payments_pending", Label = "Pending payments", Count = paymentCounts?.Pending ?? 0 },
                new() { Code = "reports_pending", Label = "Pending reports", Count = pendingReports }
            ],
            Payments = new AdminDashboardPaymentSummaryDto
            {
                TotalTransactions = paymentCounts?.Total ?? 0,
                PendingTransactions = paymentCounts?.Pending ?? 0,
                PaidTransactions = paymentCounts?.Paid ?? 0,
                FailedTransactions = paymentCounts?.Failed ?? 0,
                TotalPaidAmount = paymentCounts?.PaidAmount ?? 0m,
                CurrencyCode = "AZN"
            },
            Moderation = new AdminDashboardModerationSummaryDto
            {
                PendingListings = pendingListings,
                ApprovedListings = listingCounts?.Approved ?? 0,
                RejectedListings = listingCounts?.Rejected ?? 0,
                BlockedListings = listingCounts?.Blocked ?? 0,
                PendingSellers = pendingSellers,
                ApprovedSellers = sellerCounts?.Approved ?? 0,
                RejectedSellers = sellerCounts?.Rejected ?? 0,
                BlockedSellers = sellerCounts?.Blocked ?? 0
            },
            Metrics = new AdminDashboardMetricsDto
            {
                TotalListings = listingCounts?.Total ?? 0,
                PendingListings = pendingListings,
                ApprovedListings = listingCounts?.Approved ?? 0,
                RejectedListings = listingCounts?.Rejected ?? 0,
                ActiveSellerProfiles = sellerCounts?.Active ?? 0,
                PendingSellerProfiles = pendingSellers,
                TotalUsers = userCounts?.Total ?? 0,
                NewUsersLast7Days = userCounts?.NewLast7Days ?? 0,
                OpenReports = reportCounts?.Open ?? 0,
                ReportsPendingReview = pendingReports,
                TotalPartRequests = requestCounts?.Total ?? 0,
                OpenPartRequests = openPartRequests,
                ActivePromotionPackages = activePromotionPackages,
                ActivePremiumListings = activePremiumListings,
                ActiveVipListings = activeVipListings,
                ActiveAutoBumpSubscriptions = activeAutoBumps,
                OemCatalogItems = oemCounts?.Total ?? 0,
                OemCatalogUnverifiedItems = unverifiedOem
            },
            Trends = new AdminDashboardTrendsDto
            {
                NewListingsLast7Days = listingCounts?.NewLast7Days ?? 0,
                NewUsersLast7Days = userCounts?.NewLast7Days ?? 0,
                NewReportsLast7Days = reportCounts?.NewLast7Days ?? 0,
                NewPartRequestsLast7Days = requestCounts?.NewLast7Days ?? 0
            },
            AttentionQueue =
            [
                Attention("pending_listings", "Gözləyən elanlar", pendingListings, "/admin/listings?status=pending", "high"),
                Attention("pending_sellers", "Gözləyən mağazalar", pendingSellers, "/admin/sellers?status=pending", "high"),
                Attention("pending_reports", "Yoxlanacaq şikayətlər", pendingReports, "/admin/reports?status=pending", "high"),
                Attention("open_reports", "Açıq şikayətlər", reportCounts?.Open ?? 0, "/admin/reports?status=pending", "medium"),
                Attention("pending_promotions", "Gözləyən doping sorğuları", pendingPromotionRequests, "/admin/promotions", "medium"),
                Attention("unverified_oem", "Yoxlanmamış OEM məlumatı", unverifiedOem, "/admin/part-codes?status=unverified", "medium"),
                Attention("open_part_requests", "Açıq hissə sorğuları", openPartRequests, "/admin/requests", "low")
            ],
            RecentActivities = await GetRecentDashboardActivitiesAsync(cancellationToken)
        };

        return ServiceResult<AdminDashboardSummaryDto>.Success(
            summary,
            _localizer["Admin.DashboardLoaded"]);
    }

    public async Task<ServiceResult<List<AdminUserListItemDto>>> GetLatestUsersAsync(
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        take = NormalizeTake(take);

        var users = await _unitOfWork.Repository<AppUser>()
            .Query()
            .AsNoTracking()
            .Where(user => !user.IsDeleted)
            .OrderByDescending(user => user.CreatedAt)
            .ThenByDescending(user => user.Id)
            .Take(take)
            .ToListAsync(cancellationToken);

        return ServiceResult<List<AdminUserListItemDto>>.Success(
            users.Select(ToAdminUserListItemDto).ToList(),
            _localizer["Admin.UsersLoaded"]);
    }

    public async Task<ServiceResult<List<AdminUserListItemDto>>> SearchUsersAsync(
        string? query,
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return await GetLatestUsersAsync(take, cancellationToken);

        take = NormalizeTake(take);
        var normalizedQuery = query.Trim().ToLowerInvariant();

        var users = await _unitOfWork.Repository<AppUser>()
            .Query()
            .AsNoTracking()
            .Where(user => !user.IsDeleted &&
                ((user.FullName != null && user.FullName.ToLower().Contains(normalizedQuery)) ||
                 (user.Email != null && user.Email.ToLower().Contains(normalizedQuery)) ||
                 (user.PhoneNumber != null && user.PhoneNumber.Contains(normalizedQuery))))
            .OrderByDescending(user => user.CreatedAt)
            .ThenByDescending(user => user.Id)
            .Take(take)
            .ToListAsync(cancellationToken);

        return ServiceResult<List<AdminUserListItemDto>>.Success(
            users.Select(ToAdminUserListItemDto).ToList(),
            _localizer["Admin.UsersLoaded"]);
    }

    public async Task<ServiceResult<AdminUserDetailDto>> GetUserDetailAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            return ServiceResult<AdminUserDetailDto>.Failure(_localizer["Admin.UserNotFound"]);

        var user = await _unitOfWork.Repository<AppUser>()
            .Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == userId && !item.IsDeleted, cancellationToken);

        if (user is null)
            return ServiceResult<AdminUserDetailDto>.Failure(_localizer["Admin.UserNotFound"]);

        var sellerProfile = await _unitOfWork.Repository<SellerProfile>()
            .Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                seller => seller.OwnerUserId == userId && !seller.IsDeleted,
                cancellationToken);

        var listings = await _unitOfWork.Repository<Listing>()
            .Query()
            .AsNoTracking()
            .Include(listing => listing.Currency)
            .Where(listing => !listing.IsDeleted &&
                (listing.OwnerUserId == userId ||
                 (sellerProfile != null && listing.SellerProfileId == sellerProfile.Id)))
            .OrderByDescending(listing => listing.CreatedAt)
            .ThenByDescending(listing => listing.Id)
            .ToListAsync(cancellationToken);

        var listingIds = listings.Select(listing => listing.Id).ToList();
        var latestPromotions = listingIds.Count == 0
            ? new List<ListingPromotion>()
            : await _unitOfWork.Repository<ListingPromotion>()
                .Query()
                .AsNoTracking()
                .Include(promotion => promotion.PromotionPackage)
                .Include(promotion => promotion.Listing)
                .Where(promotion => !promotion.IsDeleted &&
                    listingIds.Contains(promotion.ListingId))
                .OrderByDescending(promotion => promotion.CreatedAt)
                .ThenByDescending(promotion => promotion.Id)
                .Take(10)
                .ToListAsync(cancellationToken);

        var reportsByUser = await _unitOfWork.Repository<Report>()
            .Query()
            .AsNoTracking()
            .Where(report => !report.IsDeleted && report.ReporterUserId == userId)
            .ToListAsync(cancellationToken);

        var reportsAboutUser = await _unitOfWork.Repository<Report>()
            .Query()
            .AsNoTracking()
            .Where(report => !report.IsDeleted &&
                ((report.TargetEntityName == nameof(AppUser) && report.TargetEntityId == userId) ||
                 (report.TargetEntityName == "User" && report.TargetEntityId == userId) ||
                 (sellerProfile != null &&
                  (report.TargetEntityName == nameof(SellerProfile) ||
                   report.TargetEntityName == "SellerProfile" ||
                   report.TargetEntityName == "Seller") &&
                  report.TargetEntityId == sellerProfile.Id)))
            .ToListAsync(cancellationToken);

        var activityLogs = await _unitOfWork.Repository<UserActivityLog>()
            .Query()
            .AsNoTracking()
            .Where(log => log.AppUserId == userId)
            .OrderByDescending(log => log.CreatedAt)
            .ThenByDescending(log => log.Id)
            .Take(10)
            .ToListAsync(cancellationToken);

        var detail = ToAdminUserDetailDto(user);
        detail.SellerProfile = sellerProfile is null
            ? null
            : new AdminUserSellerProfileDto
            {
                Id = sellerProfile.Id,
                Name = sellerProfile.Name,
                Slug = sellerProfile.Slug,
                Status = sellerProfile.Status.ToString(),
                IsActive = sellerProfile.IsActive
            };
        detail.ListingSummary = new AdminUserListingSummaryDto
        {
            TotalListings = listings.Count,
            ActiveListings = listings.Count(listing => listing.Status == ListingStatus.Approved),
            PendingListings = listings.Count(listing => listing.Status == ListingStatus.PendingApproval),
            RejectedListings = listings.Count(listing => listing.Status == ListingStatus.Rejected),
            BlockedListings = listings.Count(listing => listing.Status == ListingStatus.Blocked)
        };
        detail.LatestListings = listings
            .Take(8)
            .Select(listing => new AdminUserLatestListingDto
            {
                Id = listing.Id,
                Title = listing.Title,
                Slug = listing.Slug,
                Status = listing.Status.ToString(),
                Price = listing.Price,
                CurrencyCode = listing.Currency?.Code,
                CreatedAt = listing.CreatedAt
            })
            .ToList();
        detail.Reports = new AdminUserReportSummaryDto
        {
            ReportedByUserCount = reportsByUser.Count,
            ReportsAboutUserCount = reportsAboutUser.Count,
            PendingCount = reportsByUser.Concat(reportsAboutUser)
                .Count(report => report.Status == ModerationStatus.Pending)
        };
        var now = DateTime.UtcNow;
        detail.PromotionSummary = new AdminUserPromotionSummaryDto
        {
            ActivePromotionsCount = latestPromotions.Count(promotion =>
                promotion.IsActive &&
                string.Equals(promotion.PromotionStatus, "Active", StringComparison.OrdinalIgnoreCase) &&
                (!promotion.StartsAt.HasValue || promotion.StartsAt.Value <= now) &&
                (!promotion.EndsAt.HasValue || promotion.EndsAt.Value > now)),
            PendingPromotionsCount = latestPromotions.Count(promotion =>
                string.Equals(promotion.PromotionStatus, "Pending", StringComparison.OrdinalIgnoreCase))
        };
        detail.LatestPromotions = latestPromotions
            .Select(promotion => new AdminUserLatestPromotionDto
            {
                Id = promotion.Id,
                ListingId = promotion.ListingId,
                ListingTitle = promotion.Listing?.Title,
                PackageName = promotion.PromotionPackage?.Name,
                PromotionTypeCode = promotion.PromotionPackage?.PromotionTypeCode,
                StatusCode = promotion.PromotionStatus,
                CreatedAt = promotion.CreatedAt,
                StartsAt = promotion.StartsAt,
                EndsAt = promotion.EndsAt
            })
            .ToList();
        detail.RecentActivityLogs = activityLogs
            .Select(ToAdminUserActivityLogDto)
            .ToList();

        return ServiceResult<AdminUserDetailDto>.Success(
            detail,
            _localizer["Admin.UserLoaded"]);
    }

    public async Task<ServiceResult<AdminUserMutationResultDto>> UpdateUserRoleAsync(
        int userId,
        AdminUpdateUserRoleRequest request,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            return ServiceResult<AdminUserMutationResultDto>.Failure(_localizer["Admin.UserNotFound"]);

        if (request is null ||
            request.AdminUserId <= 0 ||
            string.IsNullOrWhiteSpace(request.RoleCode) ||
            !TryParseUserRole(request.RoleCode, out var role))
        {
            return ServiceResult<AdminUserMutationResultDto>.Failure(_localizer["Admin.InvalidUserRole"]);
        }

        if (userId == request.AdminUserId)
            return ServiceResult<AdminUserMutationResultDto>.Failure(_localizer["Admin.CannotModifySelf"]);

        var user = await _unitOfWork.Repository<AppUser>()
            .FirstOrDefaultAsync(item => item.Id == userId && !item.IsDeleted, cancellationToken);

        if (user is null)
            return ServiceResult<AdminUserMutationResultDto>.Failure(_localizer["Admin.UserNotFound"]);

        user.Role = role;
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedByUserId = request.AdminUserId;

        await AddAdminActionLogAsync(
            request.AdminUserId,
            "user_role_updated",
            nameof(AppUser),
            user.Id,
            role.ToString(),
            cancellationToken);

        _unitOfWork.Repository<AppUser>().Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<AdminUserMutationResultDto>.Success(
            ToAdminUserMutationResultDto(user),
            _localizer["Admin.UserRoleUpdated"]);
    }

    public async Task<ServiceResult<AdminUserMutationResultDto>> ChangeUserBlockStatusAsync(
        int userId,
        AdminChangeUserBlockStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            return ServiceResult<AdminUserMutationResultDto>.Failure(_localizer["Admin.UserNotFound"]);

        if (request is null || request.AdminUserId <= 0)
            return ServiceResult<AdminUserMutationResultDto>.Failure(_localizer["Common.ValidationFailed"]);

        if (userId == request.AdminUserId)
            return ServiceResult<AdminUserMutationResultDto>.Failure(_localizer["Admin.CannotModifySelf"]);

        var user = await _unitOfWork.Repository<AppUser>()
            .FirstOrDefaultAsync(item => item.Id == userId && !item.IsDeleted, cancellationToken);

        if (user is null)
            return ServiceResult<AdminUserMutationResultDto>.Failure(_localizer["Admin.UserNotFound"]);

        var now = DateTime.UtcNow;

        user.IsBanned = request.IsBlocked;
        user.IsActive = !request.IsBlocked;
        user.UpdatedAt = now;
        user.UpdatedByUserId = request.AdminUserId;

        if (request.IsBlocked)
        {
            user.BanReason = request.Reason?.Trim();
            user.BannedAt = now;
            user.BannedByUserId = request.AdminUserId;
        }
        else
        {
            user.BanReason = null;
            user.BannedAt = null;
            user.BannedByUserId = null;
        }

        await AddAdminActionLogAsync(
            request.AdminUserId,
            request.IsBlocked ? "user_blocked" : "user_unblocked",
            nameof(AppUser),
            user.Id,
            request.Reason,
            cancellationToken);

        _unitOfWork.Repository<AppUser>().Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<AdminUserMutationResultDto>.Success(
            ToAdminUserMutationResultDto(user),
            _localizer["Admin.UserBlockStatusUpdated"]);
    }

    public async Task<ServiceResult<List<AdminModerationListItemDto>>> GetListingModerationQueueAsync(
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        take = NormalizeTake(take);

        var listings = await _unitOfWork.Repository<Listing>()
            .Query()
            .AsNoTracking()
            .Include(listing => listing.Contact)
            .Include(listing => listing.Images)
            .Include(listing => listing.Currency)
            .Include(listing => listing.City)
            .Include(listing => listing.Brand)
            .Include(listing => listing.CarModel)
            .Include(listing => listing.CarGeneration)
            .Include(listing => listing.BodyCode)
            .Include(listing => listing.EngineCode)
            .Include(listing => listing.PartCategory)
            .Include(listing => listing.PartSubCategory)
            .Include(listing => listing.StatusHistories)
            .OrderByDescending(listing => listing.CreatedAt)
            .ThenByDescending(listing => listing.Id)
            .Take(take)
            .ToListAsync(cancellationToken);

        var ownerIds = listings
            .Select(listing => listing.OwnerUserId)
            .Where(ownerUserId => ownerUserId.HasValue)
            .Select(ownerUserId => ownerUserId!.Value)
            .Distinct()
            .ToList();

        var sellerProfileIds = listings
            .Select(listing => listing.SellerProfileId)
            .Where(sellerProfileId => sellerProfileId.HasValue)
            .Select(sellerProfileId => sellerProfileId!.Value)
            .Distinct()
            .ToList();

        var owners = ownerIds.Count == 0
            ? new Dictionary<int, AppUser>()
            : await _unitOfWork.Repository<AppUser>()
                .Query()
                .AsNoTracking()
                .Where(user => ownerIds.Contains(user.Id))
                .ToDictionaryAsync(user => user.Id, cancellationToken);

        var sellers = sellerProfileIds.Count == 0
            ? new Dictionary<int, SellerProfile>()
            : await _unitOfWork.Repository<SellerProfile>()
                .Query()
                .AsNoTracking()
                .Where(seller => sellerProfileIds.Contains(seller.Id))
                .ToDictionaryAsync(seller => seller.Id, cancellationToken);

        var result = listings
            .Select(listing => ToListingModerationItem(listing, owners, sellers))
            .ToList();

        return ServiceResult<List<AdminModerationListItemDto>>.Success(
            result,
            _localizer["Admin.ListingModerationLoaded"]);
    }

    public async Task<ServiceResult<AdminListingDetailDto>> GetListingDetailAsync(
        int listingId,
        CancellationToken cancellationToken = default)
    {
        if (listingId <= 0)
            return ServiceResult<AdminListingDetailDto>.Failure(_localizer["Listings.NotFound"]);

        var listing = await _unitOfWork.Repository<Listing>()
            .Query()
            .AsNoTracking()
            .Include(item => item.Contact)
            .Include(item => item.Images)
            .Include(item => item.Currency)
            .Include(item => item.City)
            .Include(item => item.Brand)
            .Include(item => item.CarModel)
            .Include(item => item.CarGeneration)
            .Include(item => item.BodyCode)
            .Include(item => item.EngineCode)
            .Include(item => item.PartCategory)
            .Include(item => item.PartSubCategory)
            .Include(item => item.StatusHistories)
            .FirstOrDefaultAsync(item => item.Id == listingId, cancellationToken);

        if (listing is null)
            return ServiceResult<AdminListingDetailDto>.Failure(_localizer["Listings.NotFound"]);

        var owner = listing.OwnerUserId.HasValue
            ? await _unitOfWork.Repository<AppUser>()
                .Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.Id == listing.OwnerUserId.Value, cancellationToken)
            : null;

        var seller = listing.SellerProfileId.HasValue
            ? await _unitOfWork.Repository<SellerProfile>()
                .Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(profile => profile.Id == listing.SellerProfileId.Value, cancellationToken)
            : null;

        var now = DateTime.UtcNow;
        var activePromotions = await _unitOfWork.Repository<ListingPromotion>()
            .Query()
            .AsNoTracking()
            .Include(promotion => promotion.PromotionPackage)
            .Where(promotion =>
                promotion.ListingId == listing.Id &&
                !promotion.IsDeleted &&
                promotion.IsActive &&
                promotion.PromotionStatus == "Active" &&
                (!promotion.StartsAt.HasValue || promotion.StartsAt <= now) &&
                (!promotion.EndsAt.HasValue || promotion.EndsAt > now))
            .OrderBy(promotion => promotion.EndsAt)
            .ToListAsync(cancellationToken);

        var reports = await _unitOfWork.Repository<Report>()
            .Query()
            .AsNoTracking()
            .Where(report =>
                !report.IsDeleted &&
                report.TargetEntityId == listing.Id &&
                (report.TargetEntityName == nameof(Listing) ||
                    report.TargetEntityName == "Listing"))
            .ToListAsync(cancellationToken);

        var detail = new AdminListingDetailDto
        {
            Id = listing.Id,
            Title = listing.Title,
            Slug = listing.Slug,
            Description = listing.Description,
            PartName = listing.PartName,
            Price = listing.Price,
            CurrencyCode = listing.Currency?.Code,
            Status = listing.Status.ToString().ToLowerInvariant(),
            ModerationStatus = listing.Status.ToString().ToLowerInvariant(),
            RejectionReason = listing.RejectionReason,
            CreatedAt = listing.CreatedAt,
            UpdatedAt = listing.UpdatedAt,
            ApprovedAt = listing.ApprovedAt,
            RejectedAt = listing.RejectedAt,
            ExpiresAt = listing.ExpiresAt,
            CityName = listing.City?.Name,
            PartCategoryName = listing.PartCategory?.Name,
            PartSubCategoryName = listing.PartSubCategory?.Name,
            BrandName = listing.Brand?.Name,
            CarModelName = listing.CarModel?.Name,
            CarGenerationName = listing.CarGeneration?.Name,
            BodyCode = listing.BodyCode?.Code,
            EngineCode = listing.EngineCode?.Code,
            YearFrom = listing.YearFrom,
            YearTo = listing.YearTo,
            OemCode = listing.OemCode,
            AlternativeCode = listing.AlternativeCode,
            SellerProfileId = listing.SellerProfileId,
            SellerName = seller?.Name,
            SellerSlug = seller?.Slug,
            OwnerUserId = listing.OwnerUserId,
            OwnerName = owner?.FullName ?? owner?.Email,
            IsGuestListing = listing.IsGuestListing,
            GuestContactName = listing.Contact?.ContactName,
            GuestPhoneNumber = listing.Contact?.PhoneNumber,
            GuestWhatsAppNumber = listing.Contact?.WhatsAppNumber,
            GuestEmail = listing.Contact?.Email,
            Images = listing.Images
                .OrderByDescending(image => image.IsMain)
                .ThenBy(image => image.DisplayOrder)
                .Select(image => new AdminListingImageDto
                {
                    Id = image.Id,
                    Url = image.Url,
                    AltText = image.AltText,
                    IsMain = image.IsMain,
                    DisplayOrder = image.DisplayOrder
                })
                .ToList(),
            ActivePromotions = activePromotions.Select(promotion => new AdminListingPromotionSummaryDto
                {
                    Id = promotion.Id,
                    PackageName = promotion.PromotionPackage.Name,
                    PromotionTypeCode = promotion.PromotionPackage.PromotionTypeCode,
                    StatusCode = promotion.PromotionStatus,
                    StartsAt = promotion.StartsAt,
                    EndsAt = promotion.EndsAt
                })
                .ToList(),
            ActivePromotionTypes = activePromotions
                .Select(promotion => promotion.PromotionPackage.PromotionTypeCode)
                .Where(type => !string.IsNullOrWhiteSpace(type))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList(),
            Reports = new AdminListingReportSummaryDto
            {
                TotalCount = reports.Count,
                PendingCount = reports.Count(report => report.Status == ModerationStatus.Pending),
                ResolvedCount = reports.Count(report => report.Status == ModerationStatus.Approved)
            },
            UploadImageCount = listing.Images.Count,
            StatusHistory = listing.StatusHistories
                .OrderByDescending(history => history.ChangedAt)
                .ThenByDescending(history => history.Id)
                .Select(history => string.IsNullOrWhiteSpace(history.Reason)
                    ? $"{history.ChangedAt:O}: {history.OldStatus} -> {history.NewStatus}"
                    : $"{history.ChangedAt:O}: {history.OldStatus} -> {history.NewStatus} ({history.Reason})")
                .ToList()
        };

        return ServiceResult<AdminListingDetailDto>.Success(
            detail,
            _localizer["Admin.ListingModerationLoaded"]);
    }

    public async Task<ServiceResult<AdminModerationResultDto>> ChangeListingModerationStatusAsync(
        int listingId,
        AdminChangeModerationStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        if (listingId <= 0)
            return ServiceResult<AdminModerationResultDto>.Failure(_localizer["Listings.NotFound"]);

        if (request is null ||
            request.AdminUserId <= 0 ||
            string.IsNullOrWhiteSpace(request.NewStatusCode) ||
            !TryParseListingModerationStatus(request.NewStatusCode, out var newStatus))
        {
            return ServiceResult<AdminModerationResultDto>.Failure(_localizer["Admin.InvalidModerationStatus"]);
        }

        var listing = await _unitOfWork.Repository<Listing>()
            .GetByIdAsync(listingId, cancellationToken);

        if (listing is null)
            return ServiceResult<AdminModerationResultDto>.Failure(_localizer["Listings.NotFound"]);

        var oldStatus = listing.Status;
        var now = DateTime.UtcNow;
        var reason = ResolveModerationReason(request);

        listing.Status = newStatus;
        listing.UpdatedAt = now;
        listing.UpdatedByUserId = request.AdminUserId;

        if (newStatus == ListingStatus.Approved)
        {
            listing.ApprovedAt = now;
            listing.ApprovedByUserId = request.AdminUserId;
            listing.RejectedAt = null;
            listing.RejectedByUserId = null;
            listing.RejectionReason = null;
        }

        if (newStatus == ListingStatus.Rejected)
        {
            listing.RejectedAt = now;
            listing.RejectedByUserId = request.AdminUserId;
            listing.RejectionReason = reason;
        }

        await _unitOfWork.Repository<ListingStatusHistory>().AddAsync(
            new ListingStatusHistory
            {
                ListingId = listing.Id,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                Reason = reason,
                ChangedByUserId = request.AdminUserId,
                ChangedAt = now
            },
            cancellationToken);

        await AddAdminActionLogAsync(
            request.AdminUserId,
            "listing_moderation_status_changed",
            nameof(Listing),
            listing.Id,
            reason,
            cancellationToken);

        _unitOfWork.Repository<Listing>().Update(listing);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<AdminModerationResultDto>.Success(
            new AdminModerationResultDto
            {
                Id = listing.Id,
                TargetType = nameof(Listing),
                OwnerUserId = listing.OwnerUserId,
                SellerProfileId = listing.SellerProfileId,
                RejectionReason = listing.Status == ListingStatus.Rejected ? listing.RejectionReason : null,
                Status = listing.Status.ToString().ToLowerInvariant()
            },
            _localizer["Admin.ListingModerationUpdated"]);
    }

    public async Task<ServiceResult<AdminPartRequestListResponse>> GetPartRequestsAsync(
        AdminPartRequestQuery query,
        CancellationToken cancellationToken = default)
    {
        query ??= new AdminPartRequestQuery();
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var requestsQuery = _unitOfWork.Repository<PartRequest>()
            .Query()
            .AsNoTracking()
            .Include(request => request.Currency)
            .Include(request => request.City)
            .Include(request => request.Brand)
            .Include(request => request.CarModel)
            .Include(request => request.PartCategory)
            .Include(request => request.Images)
            .Include(request => request.Offers)
            .Where(request => !request.IsDeleted);

        if (!string.IsNullOrWhiteSpace(query.Status) &&
            Enum.TryParse<PartRequestStatus>(query.Status.Trim(), ignoreCase: true, out var status))
        {
            requestsQuery = requestsQuery.Where(request => request.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLowerInvariant();
            requestsQuery = requestsQuery.Where(request =>
                request.Id.ToString().Contains(search) ||
                (request.UserId.HasValue && request.UserId.Value.ToString().Contains(search)) ||
                request.PartName.ToLower().Contains(search) ||
                (request.Description != null && request.Description.ToLower().Contains(search)) ||
                request.ContactName.ToLower().Contains(search));
        }

        var totalCount = await requestsQuery.CountAsync(cancellationToken);
        var requests = await requestsQuery
            .OrderByDescending(request => request.CreatedAt)
            .ThenByDescending(request => request.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var requestIds = requests.Select(request => request.Id).ToList();
        var reportCounts = await GetReportCountsByTargetAsync("PartRequest", requestIds, cancellationToken);

        var response = new AdminPartRequestListResponse
        {
            Items = requests
                .Select(request => ToAdminPartRequestListItemDto(
                    request,
                    reportCounts.GetValueOrDefault(request.Id)))
                .ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize)
        };

        return ServiceResult<AdminPartRequestListResponse>.Success(
            response,
            "Part requests loaded.");
    }

    public async Task<ServiceResult<AdminPartRequestDetailDto>> GetPartRequestDetailAsync(
        int partRequestId,
        CancellationToken cancellationToken = default)
    {
        if (partRequestId <= 0)
            return ServiceResult<AdminPartRequestDetailDto>.Failure("Part request not found.");

        var request = await _unitOfWork.Repository<PartRequest>()
            .Query()
            .AsNoTracking()
            .Include(item => item.Currency)
            .Include(item => item.City)
            .Include(item => item.Brand)
            .Include(item => item.CarModel)
            .Include(item => item.CarGeneration)
            .Include(item => item.BodyCode)
            .Include(item => item.EngineCode)
            .Include(item => item.PartCategory)
            .Include(item => item.PartSubCategory)
            .Include(item => item.Images)
            .Include(item => item.Offers)
                .ThenInclude(offer => offer.Currency)
            .Include(item => item.Offers)
                .ThenInclude(offer => offer.SellerProfile)
            .Include(item => item.Offers)
                .ThenInclude(offer => offer.Images)
            .FirstOrDefaultAsync(
                item => item.Id == partRequestId && !item.IsDeleted,
                cancellationToken);

        if (request is null)
            return ServiceResult<AdminPartRequestDetailDto>.Failure("Part request not found.");

        var reportCount = await _unitOfWork.Repository<Report>()
            .Query()
            .AsNoTracking()
            .CountAsync(report => !report.IsDeleted &&
                report.TargetEntityName == "PartRequest" &&
                report.TargetEntityId == request.Id,
                cancellationToken);

        return ServiceResult<AdminPartRequestDetailDto>.Success(
            ToAdminPartRequestDetailDto(request, reportCount),
            "Part request loaded.");
    }

    public async Task<ServiceResult<List<AdminModerationListItemDto>>> GetSellerModerationQueueAsync(
        string? statusCode = null,
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        take = NormalizeTake(take);

        var query = _unitOfWork.Repository<SellerProfile>()
            .Query()
            .AsNoTracking()
            .Include(seller => seller.SellerProfileType)
            .Include(seller => seller.City)
            .Include(seller => seller.StatusHistories)
            .Where(seller => !seller.IsDeleted);

        if (!string.IsNullOrWhiteSpace(statusCode) &&
            !statusCode.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            if (!TryParseModerationStatus(statusCode, out var status))
                return ServiceResult<List<AdminModerationListItemDto>>.Failure(_localizer["Admin.InvalidModerationStatus"]);

            query = query.Where(seller => seller.Status == status);
        }

        var sellerProfiles = await query
            .OrderByDescending(seller => seller.CreatedAt)
            .ThenByDescending(seller => seller.Id)
            .Take(take)
            .ToListAsync(cancellationToken);

        var sellers = sellerProfiles
            .Select(seller => new AdminModerationListItemDto
            {
                Id = seller.Id,
                SellerProfileId = seller.Id,
                TargetType = nameof(SellerProfile),
                Title = seller.Name,
                OwnerUserId = seller.OwnerUserId,
                SellerName = seller.Name,
                OwnerName = seller.Name,
                CityName = seller.City != null ? seller.City.Name : null,
                ProfileType = seller.SellerProfileType.Name,
                PhoneNumber = seller.PhoneNumber,
                Email = seller.Email,
                LogoUrl = seller.LogoUrl,
                CoverUrl = seller.CoverImageUrl,
                Status = seller.Status.ToString().ToLowerInvariant(),
                ModerationStatus = seller.Status.ToString().ToLowerInvariant(),
                RejectionReason = seller.RejectionReason,
                MainImageUrl = seller.LogoUrl,
                ImageUrls = new List<string?> { seller.LogoUrl, seller.CoverImageUrl }
                    .Where(url => !string.IsNullOrWhiteSpace(url))
                    .Select(url => url!)
                    .ToList(),
                StatusHistory = seller.StatusHistories
                    .OrderByDescending(history => history.ChangedAt)
                    .ThenByDescending(history => history.Id)
                    .Select(history => string.IsNullOrWhiteSpace(history.Reason)
                        ? $"{history.ChangedAt:O}: {history.OldStatus} -> {history.NewStatus}"
                        : $"{history.ChangedAt:O}: {history.OldStatus} -> {history.NewStatus} ({history.Reason})")
                    .ToList(),
                ApprovedAt = seller.ApprovedAt,
                RejectedAt = seller.RejectedAt,
                CreatedAt = seller.CreatedAt
            })
            .ToList();

        return ServiceResult<List<AdminModerationListItemDto>>.Success(
            sellers,
            _localizer["Admin.SellerModerationLoaded"]);
    }

    public async Task<ServiceResult<AdminSellerDetailDto>> GetSellerDetailAsync(
        int sellerProfileId,
        CancellationToken cancellationToken = default)
    {
        if (sellerProfileId <= 0)
            return ServiceResult<AdminSellerDetailDto>.Failure(_localizer["Sellers.NotFound"]);

        var seller = await _unitOfWork.Repository<SellerProfile>()
            .Query()
            .AsNoTracking()
            .Include(item => item.SellerProfileType)
            .Include(item => item.City)
            .Include(item => item.WorkingHours)
            .FirstOrDefaultAsync(item => item.Id == sellerProfileId, cancellationToken);

        if (seller is null)
            return ServiceResult<AdminSellerDetailDto>.Failure(_localizer["Sellers.NotFound"]);

        var owner = seller.OwnerUserId.HasValue
            ? await _unitOfWork.Repository<AppUser>()
                .Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.Id == seller.OwnerUserId.Value, cancellationToken)
            : null;

        var listings = await _unitOfWork.Repository<Listing>()
            .Query()
            .AsNoTracking()
            .Include(listing => listing.Currency)
            .Include(listing => listing.Images)
            .Where(listing => listing.SellerProfileId == seller.Id && !listing.IsDeleted)
            .OrderByDescending(listing => listing.CreatedAt)
            .ThenByDescending(listing => listing.Id)
            .ToListAsync(cancellationToken);

        var listingIds = listings.Select(listing => listing.Id).ToList();
        var now = DateTime.UtcNow;
        var promotions = listingIds.Count == 0
            ? new List<ListingPromotion>()
            : await _unitOfWork.Repository<ListingPromotion>()
                .Query()
                .AsNoTracking()
                .Include(promotion => promotion.PromotionPackage)
                .Include(promotion => promotion.Listing)
                .Where(promotion => listingIds.Contains(promotion.ListingId) && !promotion.IsDeleted)
                .OrderByDescending(promotion => promotion.CreatedAt)
                .ThenByDescending(promotion => promotion.Id)
                .Take(20)
                .ToListAsync(cancellationToken);

        var reports = await _unitOfWork.Repository<Report>()
            .Query()
            .AsNoTracking()
            .Where(report =>
                !report.IsDeleted &&
                report.TargetEntityId == seller.Id &&
                (report.TargetEntityName == nameof(SellerProfile) ||
                    report.TargetEntityName == "SellerProfile" ||
                    report.TargetEntityName == "Seller"))
            .ToListAsync(cancellationToken);

        var listingImageCount = listings.Sum(listing => listing.Images.Count(image => !image.IsDeleted));
        var latestListings = listings
            .Take(8)
            .Select(listing =>
            {
                var mainImage = listing.Images
                    .Where(image => !image.IsDeleted)
                    .OrderByDescending(image => image.IsMain)
                    .ThenBy(image => image.DisplayOrder)
                    .FirstOrDefault();

                return new AdminSellerLatestListingDto
                {
                    Id = listing.Id,
                    Title = listing.Title,
                    Slug = listing.Slug,
                    Status = listing.Status.ToString().ToLowerInvariant(),
                    Price = listing.Price,
                    CurrencyCode = listing.Currency?.Code,
                    MainImageUrl = mainImage?.Url,
                    CreatedAt = listing.CreatedAt
                };
            })
            .ToList();

        var detail = new AdminSellerDetailDto
        {
            Id = seller.Id,
            SellerProfileId = seller.Id,
            StoreName = seller.Name,
            DisplayName = seller.Name,
            Slug = seller.Slug,
            ProfileType = seller.SellerProfileType?.Name,
            Status = seller.Status.ToString().ToLowerInvariant(),
            ModerationStatus = seller.Status.ToString().ToLowerInvariant(),
            RejectionReason = seller.RejectionReason,
            OwnerUserId = seller.OwnerUserId,
            OwnerName = owner?.FullName,
            OwnerEmail = owner?.Email,
            OwnerPhoneNumber = owner?.PhoneNumber,
            CityName = seller.City?.Name,
            AddressLine = seller.AddressLine,
            PhoneNumber = seller.PhoneNumber,
            WhatsAppNumber = seller.WhatsAppNumber,
            Email = seller.Email,
            LogoUrl = seller.LogoUrl,
            CoverImageUrl = seller.CoverImageUrl,
            Latitude = seller.Latitude,
            Longitude = seller.Longitude,
            CreatedAt = seller.CreatedAt,
            UpdatedAt = seller.UpdatedAt,
            ApprovedAt = seller.ApprovedAt,
            RejectedAt = seller.RejectedAt,
            WorkingHours = seller.WorkingHours
                .Where(hour => !hour.IsDeleted)
                .OrderBy(hour => hour.DayOfWeek)
                .Select(hour => new AdminSellerWorkingHourDto
                {
                    DayOfWeek = hour.DayOfWeek,
                    OpensAt = hour.OpensAt?.ToString(@"hh\:mm"),
                    ClosesAt = hour.ClosesAt?.ToString(@"hh\:mm"),
                    IsClosed = hour.IsClosed
                })
                .ToList(),
            ListingSummary = new AdminSellerListingSummaryDto
            {
                TotalListings = listings.Count,
                PendingListings = listings.Count(listing => listing.Status == ListingStatus.PendingApproval),
                ActiveListings = listings.Count(listing => listing.Status == ListingStatus.Approved),
                RejectedListings = listings.Count(listing => listing.Status == ListingStatus.Rejected),
                BlockedListings = listings.Count(listing => listing.Status == ListingStatus.Blocked)
            },
            LatestListings = latestListings,
            PromotionSummary = new AdminSellerPromotionSummaryDto
            {
                ActivePromotionsCount = promotions.Count(promotion =>
                    promotion.IsActive &&
                    promotion.PromotionStatus == "Active" &&
                    (!promotion.StartsAt.HasValue || promotion.StartsAt <= now) &&
                    (!promotion.EndsAt.HasValue || promotion.EndsAt > now)),
                PendingPromotionsCount = promotions.Count(promotion => promotion.PromotionStatus == "Pending")
            },
            LatestPromotions = promotions
                .Take(8)
                .Select(promotion => new AdminSellerLatestPromotionDto
                {
                    Id = promotion.Id,
                    ListingId = promotion.ListingId,
                    ListingTitle = promotion.Listing.Title,
                    PackageName = promotion.PromotionPackage.Name,
                    PromotionTypeCode = promotion.PromotionPackage.PromotionTypeCode,
                    StatusCode = promotion.PromotionStatus,
                    CreatedAt = promotion.CreatedAt,
                    StartsAt = promotion.StartsAt,
                    EndsAt = promotion.EndsAt
                })
                .ToList(),
            Reports = new AdminSellerReportSummaryDto
            {
                TotalCount = reports.Count,
                PendingCount = reports.Count(report => report.Status == ModerationStatus.Pending)
            },
            Uploads = new AdminSellerUploadSummaryDto
            {
                HasLogo = !string.IsNullOrWhiteSpace(seller.LogoUrl),
                HasCover = !string.IsNullOrWhiteSpace(seller.CoverImageUrl),
                ListingImageCount = listingImageCount
            }
        };

        return ServiceResult<AdminSellerDetailDto>.Success(
            detail,
            _localizer["Admin.SellerModerationLoaded"]);
    }

    public async Task<ServiceResult<AdminModerationResultDto>> ChangeSellerModerationStatusAsync(
        int sellerProfileId,
        AdminChangeModerationStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        if (sellerProfileId <= 0)
            return ServiceResult<AdminModerationResultDto>.Failure(_localizer["Sellers.NotFound"]);

        if (request is null ||
            request.AdminUserId <= 0 ||
            string.IsNullOrWhiteSpace(request.NewStatusCode) ||
            !TryParseModerationStatus(request.NewStatusCode, out var newStatus))
        {
            return ServiceResult<AdminModerationResultDto>.Failure(_localizer["Admin.InvalidModerationStatus"]);
        }

        var seller = await _unitOfWork.Repository<SellerProfile>()
            .GetByIdAsync(sellerProfileId, cancellationToken);

        if (seller is null)
            return ServiceResult<AdminModerationResultDto>.Failure(_localizer["Sellers.NotFound"]);

        var oldStatus = seller.Status;
        var now = DateTime.UtcNow;
        var reason = ResolveModerationReason(request);

        seller.Status = newStatus;
        seller.UpdatedAt = now;
        seller.UpdatedByUserId = request.AdminUserId;

        if (newStatus == ModerationStatus.Approved)
        {
            seller.ApprovedAt = now;
            seller.ApprovedByUserId = request.AdminUserId;
            seller.RejectedAt = null;
            seller.RejectedByUserId = null;
            seller.RejectionReason = null;
            seller.IsActive = true;
            seller.IsVerified = true;

            if (seller.OwnerUserId.HasValue)
            {
                var owner = await _unitOfWork.Repository<AppUser>()
                    .FirstOrDefaultAsync(
                        user => user.Id == seller.OwnerUserId.Value && !user.IsDeleted,
                        cancellationToken);

                if (owner is not null && owner.Role == UserRoleType.User)
                {
                    owner.Role = UserRoleType.Seller;
                    owner.UpdatedAt = now;
                    owner.UpdatedByUserId = request.AdminUserId;
                    _unitOfWork.Repository<AppUser>().Update(owner);
                }
            }
        }

        if (newStatus == ModerationStatus.Rejected)
        {
            seller.RejectedAt = now;
            seller.RejectedByUserId = request.AdminUserId;
            seller.RejectionReason = reason;
            seller.IsActive = false;
        }

        if (newStatus == ModerationStatus.Blocked)
            seller.IsActive = false;

        await _unitOfWork.Repository<SellerProfileStatusHistory>().AddAsync(
            new SellerProfileStatusHistory
            {
                SellerProfileId = seller.Id,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                Reason = reason,
                ChangedByUserId = request.AdminUserId,
                ChangedAt = now
            },
            cancellationToken);

        await AddAdminActionLogAsync(
            request.AdminUserId,
            "seller_moderation_status_changed",
            nameof(SellerProfile),
            seller.Id,
            reason,
            cancellationToken);

        _unitOfWork.Repository<SellerProfile>().Update(seller);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<AdminModerationResultDto>.Success(
            new AdminModerationResultDto
            {
                Id = seller.Id,
                TargetType = nameof(SellerProfile),
                OwnerUserId = seller.OwnerUserId,
                Status = seller.Status.ToString().ToLowerInvariant(),
                ModerationStatus = seller.Status.ToString().ToLowerInvariant()
            },
            _localizer["Admin.SellerModerationUpdated"]);
    }

    private async Task AddAdminActionLogAsync(
        int adminUserId,
        string actionCode,
        string? entityName,
        int? entityId,
        string? description,
        CancellationToken cancellationToken)
    {
        await _unitOfWork.Repository<AdminActionLog>().AddAsync(
            new AdminActionLog
            {
                AdminUserId = adminUserId,
                ActionCode = actionCode,
                TargetEntityName = entityName,
                TargetEntityId = entityId,
                Description = description?.Trim(),
                CreatedAt = DateTime.UtcNow
            },
            cancellationToken);
    }

    private static AdminModerationListItemDto ToListingModerationItem(
        Listing listing,
        IReadOnlyDictionary<int, AppUser> owners,
        IReadOnlyDictionary<int, SellerProfile> sellers)
    {
        owners.TryGetValue(listing.OwnerUserId.GetValueOrDefault(), out var owner);
        sellers.TryGetValue(listing.SellerProfileId.GetValueOrDefault(), out var seller);

        var imageUrls = listing.Images
            .OrderByDescending(image => image.IsMain)
            .ThenBy(image => image.DisplayOrder)
            .Select(image => image.Url)
            .Where(url => !string.IsNullOrWhiteSpace(url))
            .ToList();

        return new AdminModerationListItemDto
        {
            Id = listing.Id,
            TargetType = nameof(Listing),
            Title = listing.Title,
            PartName = listing.PartName,
            Slug = listing.Slug,
            OwnerName = owner?.FullName ?? owner?.Email,
            OwnerUserId = listing.OwnerUserId,
            SellerProfileId = listing.SellerProfileId,
            SellerName = seller?.Name,
            IsGuestListing = listing.IsGuestListing,
            Price = listing.Price,
            CurrencyCode = listing.Currency?.Code,
            CityName = listing.City?.Name,
            MainImageUrl = imageUrls.FirstOrDefault(),
            Status = listing.Status.ToString().ToLowerInvariant(),
            ModerationStatus = listing.Status.ToString().ToLowerInvariant(),
            RejectionReason = listing.RejectionReason,
            GuestContactName = listing.Contact?.ContactName,
            GuestPhoneNumber = listing.Contact?.PhoneNumber,
            GuestWhatsAppNumber = listing.Contact?.WhatsAppNumber,
            GuestEmail = listing.Contact?.Email,
            BrandName = listing.Brand?.Name,
            CarModelName = listing.CarModel?.Name,
            CarGenerationName = listing.CarGeneration?.Name,
            BodyCode = listing.BodyCode?.Code,
            EngineCode = listing.EngineCode?.Code,
            YearFrom = listing.YearFrom,
            YearTo = listing.YearTo,
            PartCategoryName = listing.PartCategory?.Name,
            PartSubCategoryName = listing.PartSubCategory?.Name,
            OemCode = listing.OemCode,
            AlternativeCode = listing.AlternativeCode,
            ImageUrls = imageUrls,
            StatusHistory = listing.StatusHistories
                .OrderByDescending(history => history.ChangedAt)
                .ThenByDescending(history => history.Id)
                .Select(history => string.IsNullOrWhiteSpace(history.Reason)
                    ? $"{history.ChangedAt:O}: {history.OldStatus} -> {history.NewStatus}"
                    : $"{history.ChangedAt:O}: {history.OldStatus} -> {history.NewStatus} ({history.Reason})")
                .ToList(),
            CreatedAt = listing.CreatedAt,
            UpdatedAt = listing.UpdatedAt,
            ApprovedAt = listing.ApprovedAt,
            RejectedAt = listing.RejectedAt
        };
    }

    private async Task<List<AdminDashboardRecentActivityDto>> GetRecentDashboardActivitiesAsync(
        CancellationToken cancellationToken)
    {
        const int sourceLimit = 10;
        var activities = new List<AdminDashboardRecentActivityDto>();

        activities.AddRange(await _unitOfWork.Repository<Listing>().Query().AsNoTracking()
            .Where(x => !x.IsDeleted).OrderByDescending(x => x.CreatedAt).Take(sourceLimit)
            .Select(x => Activity("listing_submitted", x.Title, x.Status.ToString(), "/admin/listings", x.CreatedAt))
            .ToListAsync(cancellationToken));

        activities.AddRange(await _unitOfWork.Repository<ListingStatusHistory>().Query().AsNoTracking()
            .Where(x => x.NewStatus == ListingStatus.Approved || x.NewStatus == ListingStatus.Rejected)
            .OrderByDescending(x => x.ChangedAt).Take(sourceLimit)
            .Select(x => Activity("listing_moderated", x.Listing.Title, x.NewStatus.ToString(), "/admin/listings", x.ChangedAt))
            .ToListAsync(cancellationToken));

        activities.AddRange(await _unitOfWork.Repository<SellerProfile>().Query().AsNoTracking()
            .Where(x => !x.IsDeleted).OrderByDescending(x => x.CreatedAt).Take(sourceLimit)
            .Select(x => Activity("seller_submitted", x.Name, x.Status.ToString(), "/admin/sellers", x.CreatedAt))
            .ToListAsync(cancellationToken));

        activities.AddRange(await _unitOfWork.Repository<SellerProfileStatusHistory>().Query().AsNoTracking()
            .Where(x => x.NewStatus == ModerationStatus.Approved || x.NewStatus == ModerationStatus.Rejected)
            .OrderByDescending(x => x.ChangedAt).Take(sourceLimit)
            .Select(x => Activity("seller_moderated", x.SellerProfile.Name, x.NewStatus.ToString(), "/admin/sellers", x.ChangedAt))
            .ToListAsync(cancellationToken));

        activities.AddRange(await _unitOfWork.Repository<Report>().Query().AsNoTracking()
            .Where(x => !x.IsDeleted).OrderByDescending(x => x.CreatedAt).Take(sourceLimit)
            .Select(x => Activity("report_created", x.ReportReasonType.Name, x.Status.ToString(), "/admin/reports", x.CreatedAt))
            .ToListAsync(cancellationToken));

        activities.AddRange(await _unitOfWork.Repository<ReportStatusHistory>().Query().AsNoTracking()
            .OrderByDescending(x => x.ChangedAt).Take(sourceLimit)
            .Select(x => Activity("report_reviewed", x.Report.ReportReasonType.Name, x.NewStatus.ToString(), "/admin/reports", x.ChangedAt))
            .ToListAsync(cancellationToken));

        activities.AddRange(await _unitOfWork.Repository<PartRequest>().Query().AsNoTracking()
            .Where(x => !x.IsDeleted).OrderByDescending(x => x.CreatedAt).Take(sourceLimit)
            .Select(x => Activity("part_request_created", x.PartName, x.Status.ToString(), "/admin/requests", x.CreatedAt))
            .ToListAsync(cancellationToken));

        activities.AddRange(await _unitOfWork.Repository<ListingPromotion>().Query().AsNoTracking()
            .Where(x => !x.IsDeleted).OrderByDescending(x => x.UpdatedAt).Take(sourceLimit)
            .Select(x => Activity("promotion_request", x.PromotionPackage.Name, x.PromotionStatus, "/admin/promotions", x.ApprovedAt ?? x.CreatedAt))
            .ToListAsync(cancellationToken));

        activities.AddRange(await _unitOfWork.Repository<PartCodeCatalogItem>().Query().AsNoTracking()
            .Where(x => !x.IsDeleted).OrderByDescending(x => x.UpdatedAt).Take(sourceLimit)
            .Select(x => Activity("oem_catalog", x.PartName + " · " + x.PrimaryCode, x.VerificationStatus.ToString(), "/admin/part-codes", x.UpdatedAt ?? x.CreatedAt))
            .ToListAsync(cancellationToken));

        return activities.OrderByDescending(x => x.CreatedAt).Take(20).ToList();
    }

    private static AdminDashboardAttentionItemDto Attention(string type, string title, int count, string adminUrl, string severity) =>
        new() { Type = type, Title = title, Count = count, AdminUrl = adminUrl, Severity = severity };

    private static AdminDashboardRecentActivityDto Activity(string type, string title, string status, string adminUrl, DateTime createdAt) =>
        new() { Type = type, Title = title, Status = status, AdminUrl = adminUrl, CreatedAt = createdAt };

    private List<string> ValidateBlockedKeywordRequest(CreateBlockedKeywordRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = new List<string>();

        if (request.AdminUserId <= 0)
            errors.Add(_localizer["Common.ValidationFailed"]);

        if (string.IsNullOrWhiteSpace(request.Keyword))
            errors.Add(_localizer["Admin.BlockedKeywordRequired"]);

        return errors;
    }

    private List<string> ValidateBlockedKeywordRequest(UpdateBlockedKeywordRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = new List<string>();

        if (request.AdminUserId <= 0)
            errors.Add(_localizer["Common.ValidationFailed"]);

        if (string.IsNullOrWhiteSpace(request.Keyword))
            errors.Add(_localizer["Admin.BlockedKeywordRequired"]);

        return errors;
    }

    private static int NormalizeTake(int take)
    {
        if (take < 1)
            return 50;

        return take > 100 ? 100 : take;
    }

    private static IEnumerable<AdminUploadInventoryItemDto> FilterUploadInventory(
        IEnumerable<AdminUploadInventoryItemDto> items,
        AdminUploadInventoryQuery query)
    {
        var result = items;

        if (!string.IsNullOrWhiteSpace(query.SourceType))
        {
            var sourceType = query.SourceType.Trim();
            result = result.Where(item =>
                item.SourceType.Equals(sourceType, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            result = result.Where(item =>
                Contains(item.Url, search) ||
                Contains(item.PublicId, search) ||
                Contains(item.FileName, search) ||
                Contains(item.RelatedTitle, search) ||
                Contains(item.RelatedSlug, search) ||
                Contains(item.ListingSlug, search) ||
                Contains(item.SellerSlug, search) ||
                Contains(item.SourceType, search) ||
                Contains(item.RelatedEntityType, search) ||
                item.RelatedEntityId.ToString().Contains(search, StringComparison.OrdinalIgnoreCase) ||
                NumberContains(item.OwnerUserId, search) ||
                NumberContains(item.SellerProfileId, search) ||
                NumberContains(item.ListingId, search) ||
                NumberContains(item.PartRequestId, search) ||
                NumberContains(item.SellerOfferId, search));
        }

        return result;
    }

    private static bool Contains(string? value, string search)
    {
        return !string.IsNullOrWhiteSpace(value) &&
            value.Contains(search, StringComparison.OrdinalIgnoreCase);
    }

    private static bool NumberContains(int? value, string search)
    {
        return value.HasValue &&
            value.Value.ToString().Contains(search, StringComparison.OrdinalIgnoreCase);
    }

    private static void AddReferences(
        HashSet<string> references,
        IEnumerable<string?[]> referenceGroups)
    {
        foreach (var referenceGroup in referenceGroups)
        {
            foreach (var reference in referenceGroup)
            {
                AddReference(references, reference);
            }
        }
    }

    private static void AddReference(HashSet<string> references, string? reference)
    {
        if (string.IsNullOrWhiteSpace(reference))
        {
            return;
        }

        var normalized = reference.Trim().Replace('\\', '/');
        references.Add(normalized);
        references.Add(normalized.TrimStart('/'));

        const string uploadsPrefix = "uploads/";
        var withoutLeadingSlash = normalized.TrimStart('/');
        if (withoutLeadingSlash.StartsWith(uploadsPrefix, StringComparison.OrdinalIgnoreCase))
        {
            references.Add(withoutLeadingSlash[uploadsPrefix.Length..]);
        }
    }

    private static bool TryParseReportStatus(string statusCode, out ModerationStatus status)
    {
        return ReportStatusMap.TryGetValue(statusCode.Trim(), out status);
    }

    private static bool TryParseModerationStatus(string statusCode, out ModerationStatus status)
    {
        return ModerationStatusMap.TryGetValue(statusCode.Trim(), out status);
    }

    private static bool TryParseListingModerationStatus(string statusCode, out ListingStatus status)
    {
        return ListingModerationStatusMap.TryGetValue(statusCode.Trim(), out status);
    }

    private static bool TryParseUserRole(string roleCode, out UserRoleType role)
    {
        var normalizedRole = roleCode.Trim();

        if (normalizedRole.Equals("Customer", StringComparison.OrdinalIgnoreCase))
        {
            role = UserRoleType.User;
            return true;
        }

        return Enum.TryParse(normalizedRole, ignoreCase: true, out role) &&
            Enum.IsDefined(typeof(UserRoleType), role);
    }

    private static string? ResolveModerationReason(AdminChangeModerationStatusRequest request)
    {
        return !string.IsNullOrWhiteSpace(request.Reason)
            ? request.Reason.Trim()
            : request.Note?.Trim();
    }

    private static AdminUserListItemDto ToAdminUserListItemDto(AppUser user)
    {
        return new AdminUserListItemDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role.ToString(),
            IsActive = user.IsActive,
            IsBlocked = user.IsBanned,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt
        };
    }

    private async Task<ReportDetailDto> EnrichReportDetailAsync(
        ReportDetailDto detail,
        CancellationToken cancellationToken)
    {
        if (detail.ReporterUserId.HasValue)
        {
            var reporter = await _unitOfWork.Repository<AppUser>()
                .Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    user => user.Id == detail.ReporterUserId.Value && !user.IsDeleted,
                    cancellationToken);

            if (reporter is not null)
            {
                detail.ReporterName ??= reporter.FullName;
                detail.ReporterEmail ??= reporter.Email;
                detail.ReporterPhoneNumber ??= reporter.PhoneNumber;
            }
        }

        if (!detail.TargetId.HasValue || string.IsNullOrWhiteSpace(detail.TargetType))
            return detail;

        detail.TargetContext = await ResolveReportTargetContextAsync(
            detail.TargetType,
            detail.TargetId.Value,
            cancellationToken);

        return detail;
    }

    private async Task<ReportTargetContextDto?> ResolveReportTargetContextAsync(
        string targetType,
        int targetId,
        CancellationToken cancellationToken)
    {
        var normalized = targetType.Trim().Replace(" ", string.Empty).ToLowerInvariant();

        if (normalized is "listing" or "listings")
        {
            var listing = await _unitOfWork.Repository<Listing>()
                .Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == targetId && !item.IsDeleted, cancellationToken);

            return listing is null
                ? null
                : new ReportTargetContextDto
                {
                    TargetType = "Listing",
                    TargetId = listing.Id,
                    Title = listing.Title,
                    Slug = listing.Slug,
                    Status = listing.Status.ToString(),
                    OwnerUserId = listing.OwnerUserId,
                    SellerProfileId = listing.SellerProfileId,
                    AdminPath = $"/admin/listings/{listing.Id}",
                    PublicPath = $"/listings/{listing.Slug}"
                };
        }

        if (normalized is "seller" or "sellerprofile" or "sellers")
        {
            var seller = await _unitOfWork.Repository<SellerProfile>()
                .Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == targetId && !item.IsDeleted, cancellationToken);

            return seller is null
                ? null
                : new ReportTargetContextDto
                {
                    TargetType = "SellerProfile",
                    TargetId = seller.Id,
                    Title = seller.Name,
                    Name = seller.Name,
                    Slug = seller.Slug,
                    Status = seller.Status.ToString(),
                    OwnerUserId = seller.OwnerUserId,
                    SellerProfileId = seller.Id,
                    SellerName = seller.Name,
                    AdminPath = $"/admin/sellers/{seller.Id}",
                    PublicPath = $"/sellers/{seller.Slug}"
                };
        }

        if (normalized is "user" or "appuser" or "users")
        {
            var user = await _unitOfWork.Repository<AppUser>()
                .Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == targetId && !item.IsDeleted, cancellationToken);

            return user is null
                ? null
                : new ReportTargetContextDto
                {
                    TargetType = "User",
                    TargetId = user.Id,
                    Title = user.FullName ?? user.Email,
                    Name = user.FullName,
                    Email = user.Email,
                    Status = user.IsBanned ? "Blocked" : user.IsActive ? "Active" : "Inactive",
                    OwnerUserId = user.Id,
                    AdminPath = $"/admin/users/{user.Id}"
                };
        }

        if (normalized is "partrequest" or "partrequests" or "request")
        {
            var request = await _unitOfWork.Repository<PartRequest>()
                .Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == targetId && !item.IsDeleted, cancellationToken);

            return request is null
                ? null
                : new ReportTargetContextDto
                {
                    TargetType = "PartRequest",
                    TargetId = request.Id,
                    Title = request.PartName,
                    Status = request.Status.ToString(),
                    CustomerUserId = request.UserId,
                    OwnerUserId = request.UserId,
                    AdminPath = $"/admin/requests/{request.Id}",
                    PublicPath = $"/requests/{request.Id}"
                };
        }

        if (normalized is "message" or "messages")
        {
            var message = await _unitOfWork.Repository<Message>()
                .Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == targetId && !item.IsDeleted, cancellationToken);

            return message is null
                ? new ReportTargetContextDto
                {
                    TargetType = "Message",
                    TargetId = targetId,
                    IsPrivateContentRedacted = true,
                    PrivacyNote = "Reported message content is not stored as a safe report snapshot, so private conversation content is hidden."
                }
                : new ReportTargetContextDto
                {
                    TargetType = "Message",
                    TargetId = message.Id,
                    Title = $"Message #{message.Id}",
                    Status = message.ReadAt.HasValue ? "Read" : "Unread",
                    OwnerUserId = message.SenderUserId,
                    IsPrivateContentRedacted = true,
                    PrivacyNote = "Only message metadata is shown. Full private conversation and message body are not exposed from admin report detail."
                };
        }

        return new ReportTargetContextDto
        {
            TargetType = targetType,
            TargetId = targetId,
            IsPrivateContentRedacted = true,
            PrivacyNote = "No safe target enrichment is available for this report target type."
        };
    }

    private static AdminPartRequestListItemDto ToAdminPartRequestListItemDto(
        PartRequest request,
        int reportCount)
    {
        return new AdminPartRequestListItemDto
        {
            Id = request.Id,
            Title = request.PartName,
            PartName = request.PartName,
            Description = request.Description,
            Status = request.Status.ToString(),
            CustomerUserId = request.UserId,
            CustomerName = request.ContactName,
            CityName = request.City?.Name,
            BrandName = request.Brand?.Name,
            CarModelName = request.CarModel?.Name,
            PartCategoryName = request.PartCategory?.Name,
            MaxBudget = request.MaxBudget,
            CurrencyCode = request.Currency?.Code,
            ImageCount = request.Images.Count(image => !image.IsDeleted),
            OfferCount = request.Offers.Count(offer => !offer.IsDeleted),
            ReportCount = reportCount,
            CreatedAt = request.CreatedAt,
            UpdatedAt = request.UpdatedAt
        };
    }

    private static AdminPartRequestDetailDto ToAdminPartRequestDetailDto(
        PartRequest request,
        int reportCount)
    {
        var dto = new AdminPartRequestDetailDto
        {
            Id = request.Id,
            Title = request.PartName,
            PartName = request.PartName,
            Description = request.Description,
            Status = request.Status.ToString(),
            CustomerUserId = request.UserId,
            CustomerName = request.ContactName,
            PhoneNumber = request.PhoneNumber,
            WhatsAppNumber = request.WhatsAppNumber,
            Email = request.Email,
            BrandId = request.BrandId,
            BrandName = request.Brand?.Name,
            CarModelId = request.CarModelId,
            CarModelName = request.CarModel?.Name,
            CarGenerationId = request.CarGenerationId,
            CarGenerationName = request.CarGeneration?.Name,
            BodyCodeId = request.BodyCodeId,
            BodyCode = request.BodyCode?.Code,
            EngineCodeId = request.EngineCodeId,
            EngineCode = request.EngineCode?.Code,
            VehicleYear = request.VehicleYear,
            PartCategoryId = request.PartCategoryId,
            PartCategoryName = request.PartCategory?.Name,
            PartSubCategoryId = request.PartSubCategoryId,
            PartSubCategoryName = request.PartSubCategory?.Name,
            CityId = request.CityId,
            CityName = request.City?.Name,
            OemCode = request.OemCode,
            AlternativeCode = request.AlternativeCode,
            PreferredConditionName = request.PreferredConditionName,
            MaxBudget = request.MaxBudget,
            CurrencyCode = request.Currency?.Code,
            IsGuestRequest = request.IsGuestRequest,
            AllowWhatsAppContact = request.AllowWhatsAppContact,
            AllowPhoneContact = request.AllowPhoneContact,
            ImageCount = request.Images.Count(image => !image.IsDeleted),
            OfferCount = request.Offers.Count(offer => !offer.IsDeleted),
            ReportCount = reportCount,
            ExpiresAt = request.ExpiresAt,
            CreatedAt = request.CreatedAt,
            UpdatedAt = request.UpdatedAt,
            Images = request.Images
                .Where(image => !image.IsDeleted)
                .OrderBy(image => image.DisplayOrder)
                .ThenBy(image => image.Id)
                .Select(image => new AdminPartRequestImageDto
                {
                    Id = image.Id,
                    Url = image.Url,
                    PublicId = image.PublicId,
                    AltText = image.AltText,
                    IsMain = image.IsMain,
                    DisplayOrder = image.DisplayOrder,
                    CreatedAt = image.CreatedAt
                })
                .ToList(),
            Offers = request.Offers
                .Where(offer => !offer.IsDeleted)
                .OrderByDescending(offer => offer.CreatedAt)
                .ThenByDescending(offer => offer.Id)
                .Select(offer => new AdminSellerOfferDto
                {
                    Id = offer.Id,
                    PartRequestId = offer.PartRequestId,
                    SellerProfileId = offer.SellerProfileId,
                    SellerName = offer.SellerProfile?.Name,
                    SellerSlug = offer.SellerProfile?.Slug,
                    SellerLogoUrl = offer.SellerProfile?.LogoUrl,
                    Title = offer.Title,
                    Description = offer.Description,
                    Price = offer.Price,
                    CurrencyCode = offer.Currency?.Code,
                    ConditionName = offer.ConditionName,
                    OemCode = offer.OemCode,
                    AlternativeCode = offer.AlternativeCode,
                    IsAvailableNow = offer.IsAvailableNow,
                    HasWarranty = offer.HasWarranty,
                    WarrantyNote = offer.WarrantyNote,
                    CanDeliver = offer.CanDeliver,
                    DeliveryNote = offer.DeliveryNote,
                    Status = offer.Status.ToString(),
                    CreatedAt = offer.CreatedAt,
                    UpdatedAt = offer.UpdatedAt,
                    ExpiresAt = offer.ExpiresAt,
                    Images = offer.Images
                        .Where(image => !image.IsDeleted)
                        .OrderBy(image => image.DisplayOrder)
                        .ThenBy(image => image.Id)
                        .Select(image => new AdminSellerOfferImageDto
                        {
                            Id = image.Id,
                            Url = image.Url,
                            PublicId = image.PublicId,
                            AltText = image.AltText,
                            IsMain = image.IsMain,
                            DisplayOrder = image.DisplayOrder,
                            CreatedAt = image.CreatedAt
                        })
                        .ToList()
                })
                .ToList()
        };

        return dto;
    }

    private async Task<Dictionary<int, int>> GetReportCountsByTargetAsync(
        string targetEntityName,
        IReadOnlyCollection<int> targetIds,
        CancellationToken cancellationToken)
    {
        if (targetIds.Count == 0)
            return new Dictionary<int, int>();

        return await _unitOfWork.Repository<Report>()
            .Query()
            .AsNoTracking()
            .Where(report => !report.IsDeleted &&
                report.TargetEntityName == targetEntityName &&
                targetIds.Contains(report.TargetEntityId))
            .GroupBy(report => report.TargetEntityId)
            .Select(group => new { TargetId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.TargetId, item => item.Count, cancellationToken);
    }

    private static AdminUserDetailDto ToAdminUserDetailDto(AppUser user)
    {
        return new AdminUserDetailDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role.ToString(),
            IsActive = user.IsActive,
            IsBlocked = user.IsBanned,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt,
            UpdatedAt = user.UpdatedAt,
            BanReason = user.BanReason,
            BannedAt = user.BannedAt
        };
    }

    private static AdminUserActivityLogDto ToAdminUserActivityLogDto(UserActivityLog log)
    {
        return new AdminUserActivityLogDto
        {
            Id = log.Id,
            Action = log.ActionCode,
            IpAddress = log.IpAddress,
            UserAgent = log.UserAgent,
            CreatedAt = log.CreatedAt
        };
    }

    private static AdminUserMutationResultDto ToAdminUserMutationResultDto(AppUser user)
    {
        return new AdminUserMutationResultDto
        {
            UserId = user.Id,
            Role = user.Role.ToString(),
            IsActive = user.IsActive,
            IsBlocked = user.IsBanned
        };
    }
}
