using AutoParts.Business.Features.Reports.Dtos;
using AutoParts.Business.Features.Reports.Interfaces;
using AutoParts.Core.Entities.Admin;
using AutoParts.Core.Entities.Identity;
using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Entities.Requests;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Enums;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Reports.Services;

public class ReportService : IReportService
{
    private const string DuplicateMessage = "Bu obyekt üçün artıq aktiv şikayətiniz var.";
    private const string SelfReportMessage = "Öz elan, mağaza və ya sorğunuzdan şikayət edə bilməzsiniz.";
    private const string NotFoundMessage = "Şikayət edilən obyekt tapılmadı və ya artıq ictimai deyil.";

    private static readonly Dictionary<string, (string Code, string Name)> Reasons =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Spam"] = ("spam", "Spam"),
            ["Fraud"] = ("fraud", "Dələduzluq şübhəsi"),
            ["WrongInformation"] = ("wrong_information", "Yanlış məlumat"),
            ["ProhibitedItem"] = ("prohibited_item", "Qadağan olunmuş məhsul"),
            ["Duplicate"] = ("duplicate", "Təkrar elan"),
            ["SellerBehavior"] = ("seller_behavior", "Satıcı davranışı"),
            ["Other"] = ("other", "Digər")
        };

    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<CreateReportResult> CreateAsync(
        int reporterUserId,
        CreateReportRequest request,
        CancellationToken cancellationToken = default)
    {
        if (reporterUserId <= 0 || request is null || request.TargetId <= 0)
            return Invalid("Şikayət məlumatları düzgün deyil.");

        var targetType = NormalizeTargetType(request.TargetType);
        if (targetType is null)
            return Invalid("Dəstəklənməyən şikayət hədəfidir.");

        if (!Reasons.TryGetValue(request.ReasonType?.Trim() ?? string.Empty, out var reasonDefinition))
            return Invalid("Şikayət səbəbi düzgün deyil.");

        var description = request.Description?.Trim();
        if (description?.Length > 3000)
            return Invalid("Əlavə məlumat 3000 simvoldan çox ola bilməz.");

        var ownerUserId = await GetVisibleTargetOwnerAsync(
            targetType,
            request.TargetId,
            cancellationToken);

        if (!ownerUserId.Exists)
            return new(CreateReportOutcome.NotFound, NotFoundMessage);

        if (ownerUserId.UserId == reporterUserId)
            return new(CreateReportOutcome.Forbidden, SelfReportMessage);

        var hasActiveReport = await _unitOfWork.Repository<Report>()
            .Query()
            .AnyAsync(report =>
                report.ReporterUserId == reporterUserId &&
                report.TargetEntityName == targetType &&
                report.TargetEntityId == request.TargetId &&
                report.Status == ModerationStatus.Pending,
                cancellationToken);

        if (hasActiveReport)
            return new(CreateReportOutcome.Duplicate, DuplicateMessage);

        var reason = await _unitOfWork.Repository<ReportReasonType>()
            .Query()
            .FirstOrDefaultAsync(item => item.Code == reasonDefinition.Code, cancellationToken);

        if (reason is null)
        {
            reason = new ReportReasonType
            {
                Code = reasonDefinition.Code,
                Name = reasonDefinition.Name,
                DisplayOrder = Reasons.Keys.ToList().FindIndex(key =>
                    string.Equals(key, request.ReasonType, StringComparison.OrdinalIgnoreCase)) + 1,
                IsActive = true
            };
            await _unitOfWork.Repository<ReportReasonType>().AddAsync(reason, cancellationToken);
        }
        else if (!reason.IsActive)
        {
            return Invalid("Bu şikayət səbəbi hazırda aktiv deyil.");
        }

        var reporter = await _unitOfWork.Repository<AppUser>()
            .Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == reporterUserId, cancellationToken);

        if (reporter is null || !reporter.IsActive || reporter.IsBanned)
            return new(CreateReportOutcome.Forbidden, "İstifadəçi hesabı aktiv deyil.");

        var report = new Report
        {
            ReporterUserId = reporterUserId,
            ReporterName = reporter.FullName,
            ReporterEmail = reporter.Email,
            ReporterPhoneNumber = reporter.PhoneNumber,
            ReportReasonType = reason,
            TargetEntityName = targetType,
            TargetEntityId = request.TargetId,
            Description = description,
            Status = ModerationStatus.Pending,
            CreatedByUserId = reporterUserId
        };

        await _unitOfWork.Repository<Report>().AddAsync(report, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new(
            CreateReportOutcome.Created,
            "Şikayətiniz adminə göndərildi.",
            new CreatedReportDto { Id = report.Id });
    }

    private async Task<(bool Exists, int? UserId)> GetVisibleTargetOwnerAsync(
        string targetType,
        int targetId,
        CancellationToken cancellationToken)
    {
        if (targetType == nameof(Listing))
        {
            var target = await _unitOfWork.Repository<Listing>().Query().AsNoTracking()
                .Where(item => item.Id == targetId && item.Status == ListingStatus.Approved)
                .Select(item => new { item.OwnerUserId })
                .FirstOrDefaultAsync(cancellationToken);
            return (target is not null, target?.OwnerUserId);
        }

        if (targetType == nameof(SellerProfile))
        {
            var target = await _unitOfWork.Repository<SellerProfile>().Query().AsNoTracking()
                .Where(item => item.Id == targetId && item.IsActive && item.Status == ModerationStatus.Approved)
                .Select(item => new { item.OwnerUserId })
                .FirstOrDefaultAsync(cancellationToken);
            return (target is not null, target?.OwnerUserId);
        }

        var request = await _unitOfWork.Repository<PartRequest>().Query().AsNoTracking()
            .Where(item => item.Id == targetId && item.Status == PartRequestStatus.Open)
            .Select(item => new { item.UserId })
            .FirstOrDefaultAsync(cancellationToken);
        return (request is not null, request?.UserId);
    }

    private static string? NormalizeTargetType(string? value) =>
        value?.Trim().ToLowerInvariant() switch
        {
            "listing" => nameof(Listing),
            "sellerprofile" => nameof(SellerProfile),
            "partrequest" => nameof(PartRequest),
            _ => null
        };

    private static CreateReportResult Invalid(string message) =>
        new(CreateReportOutcome.Invalid, message);
}
