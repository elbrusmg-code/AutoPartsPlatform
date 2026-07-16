using AutoParts.Business.Features.Monetization.Dtos;
using AutoParts.Core.Entities.Payments;
using AutoParts.Core.Entities.Promotions;

namespace AutoParts.Business.Features.Monetization.Mappings;

public static class MonetizationMappingExtensions
{
    public static PromotionPackageDto ToDto(this PromotionPackage entity)
    {
        return new PromotionPackageDto
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            Description = entity.Description,
            PackageType = entity.PackageType,
            TargetType = entity.TargetType,
            Type = ResolvePromotionType(entity),
            PromotionTypeCode = entity.PromotionTypeCode,
            Placement = ResolvePromotionPlacement(entity),
            DurationDays = entity.DurationDays,
            Price = entity.Price,
            FuturePrice = entity.FuturePrice,
            IsFreeCurrently = entity.IsFreeCurrently,
            CurrencyId = entity.CurrencyId,
            MakesVip = entity.MakesVip,
            EnablesVip = entity.EnablesVip,
            EnablesPremium = entity.EnablesPremium,
            EnablesSearchBoost = entity.EnablesSearchBoost,
            MakesFeatured = entity.MakesFeatured,
            MovesToTop = entity.MovesToTop,
            HighlightsListing = entity.HighlightsListing,
            AllowsStatistics = entity.AllowsStatistics,
            AllowsPartRequestOffers = entity.AllowsPartRequestOffers,
            ListingLimit = entity.ListingLimit,
            DisplayPriority = entity.DisplayPriority,
            AllowedSellerType = entity.AllowedSellerType,
            Notes = entity.Notes,
            IsActive = entity.IsActive
            ,Plans = entity.Plans.OrderBy(x=>x.DisplayOrder).Select(x=>x.ToDto()).ToList()
        };
    }

    public static PromotionPackagePlanDto ToDto(this PromotionPackagePlan x)=>new(){Id=x.Id,PromotionPackageId=x.PromotionPackageId,Label=x.Label,Code=x.Code,Price=x.Price,CurrencyId=x.CurrencyId,DurationDays=x.DurationDays,ManualBumpCreditAmount=x.ManualBumpCreditAmount,AutoBumpIntervalMinutes=x.AutoBumpIntervalMinutes,AutoBumpMaxCount=x.AutoBumpMaxCount,EnablesVip=x.EnablesVip,EnablesPremium=x.EnablesPremium,EnablesSearchBoost=x.EnablesSearchBoost,MakesFeatured=x.MakesFeatured,HighlightsListing=x.HighlightsListing,IsPopular=x.IsPopular,IsRecommended=x.IsRecommended,DisplayOrder=x.DisplayOrder,IsActive=x.IsActive,Notes=x.Notes};

    public static ListingPromotionDto ToDto(this ListingPromotion entity)
    {
        return new ListingPromotionDto
        {
            Id = entity.Id,
            ListingId = entity.ListingId,
            PromotionPackageId = entity.PromotionPackageId,
            PackageName = entity.PromotionPackage?.Name,
            PackageCode = entity.PromotionPackage?.Code,
            PromotionTypeCode = entity.PromotionPackage?.PromotionTypeCode,
            DurationDays = entity.PromotionPackage?.DurationDays,
            Type = ResolvePromotionType(entity.PromotionPackage),
            // Use PromotionStatus directly (no payment dependency for free promotions)
            StatusCode = entity.PromotionStatus,
            RejectionReason = entity.RejectionReason,
            StartsAt = entity.StartsAt,
            EndsAt = entity.EndsAt,
            Amount = entity.PromotionPackage?.Price ?? 0m,
            FuturePrice = entity.PromotionPackage?.FuturePrice,
            IsFree = entity.IsFree,
            IsFreeCurrently = entity.PromotionPackage?.IsFreeCurrently ?? entity.IsFree,
            MakesVip = entity.PromotionPackage?.MakesVip ?? false,
            MakesFeatured = entity.PromotionPackage?.MakesFeatured ?? false,
            MovesToTop = entity.PromotionPackage?.MovesToTop ?? false,
            HighlightsListing = entity.PromotionPackage?.HighlightsListing ?? false,
            PaymentTransactionId = entity.PaymentTransactionId,
            ApprovedAt = entity.ApprovedAt,
            ApprovedByAdminId = entity.ApprovedByAdminId,
            RequestedByUserId = entity.RequestedByUserId,
            OwnerUserId = entity.Listing?.OwnerUserId,
            SellerProfileId = entity.Listing?.SellerProfileId,
            ListingTitle = entity.Listing?.Title,
            ListingSlug = entity.Listing?.Slug,
            CreatedAt = entity.CreatedAt
        };
    }

    public static SellerSubscriptionDto ToDto(this SellerSubscription entity)
    {
        return new SellerSubscriptionDto
        {
            Id = entity.Id,
            SellerProfileId = entity.SellerProfileId,
            PromotionPackageId = entity.PromotionPackageId,
            PackageName = string.IsNullOrWhiteSpace(entity.PackageNameSnapshot) ? entity.PromotionPackage?.Name : entity.PackageNameSnapshot,
            StatusCode = entity.Status,
            StartsAt = entity.StartsAt,
            EndsAt = entity.EndsAt,
            Amount = entity.PromotionPackage?.Price ?? 0m,
            PaymentTransactionId = entity.PaymentTransactionId
        };
    }

    public static AdPlacementDto ToDto(this AdPlacement entity)
    {
        return new AdPlacementDto
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            Description = entity.Description,
            Platform = entity.Platform,
            IsActive = entity.IsActive
        };
    }

    public static AdCampaignDto ToDto(this AdCampaign entity)
    {
        return new AdCampaignDto
        {
            Id = entity.Id,
            AdPlacementId = entity.AdPlacementId,
            PlacementCode = entity.AdPlacement?.Code,
            Title = entity.Title,
            ImageUrl = entity.ImageUrl,
            TargetUrl = entity.TargetUrl,
            StartsAt = entity.StartsAt,
            EndsAt = entity.EndsAt,
            StatusCode = entity.IsActive ? "active" : entity.PaymentTransactionId.HasValue ? "pending_payment" : "inactive",
            PaymentTransactionId = entity.PaymentTransactionId
        };
    }

    public static PaymentProviderDto ToDto(this PaymentProvider entity)
    {
        return new PaymentProviderDto
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            IsActive = entity.IsActive,
            IsManual = entity.IsManual,
            Supports3DSecure = entity.Supports3DSecure
        };
    }

    public static PaymentTransactionDto ToDto(this PaymentTransaction entity)
    {
        return new PaymentTransactionDto
        {
            Id = entity.Id,
            TransactionNumber = entity.TransactionNumber,
            UserId = entity.UserId,
            PaymentProviderId = entity.PaymentProviderId,
            ProviderName = entity.PaymentProvider?.Name,
            Amount = entity.Amount,
            PurposeType = entity.PurposeType,
            RelatedEntityId = entity.ListingPromotionId ?? entity.SellerSubscriptionId ?? entity.AdCampaignId,
            StatusCode = entity.StatusCode,
            ProviderReference = entity.ProviderReference,
            FailureReason = entity.FailureReason,
            CreatedAt = entity.CreatedAt,
            PaidAt = entity.PaidAt
        };
    }

    public static PaymentTransactionMutationResultDto ToMutationResultDto(this PaymentTransaction entity)
    {
        return new PaymentTransactionMutationResultDto
        {
            Id = entity.Id,
            TransactionNumber = entity.TransactionNumber
        };
    }

    public static string ResolvePromotionType(PromotionPackage? package)
    {
        if (package is null)
            return "Featured";

        if (package.EnablesPremium)
            return "Premium";

        if (package.EnablesVip || package.MakesVip)
            return "VIP";

        if (package.MakesFeatured && package.Code.Contains("home", StringComparison.OrdinalIgnoreCase))
            return "Homepage";

        if (package.EnablesSearchBoost || package.MovesToTop)
            return "SearchBoost";

        if (package.MakesFeatured || package.HighlightsListing)
            return "Featured";

        return "Featured";
    }

    public static string? ResolvePromotionPlacement(PromotionPackage? package)
    {
        if (package is null)
            return null;

        if (package.Code.Contains("home", StringComparison.OrdinalIgnoreCase))
            return "Homepage";

        if (package.MovesToTop)
            return "Search";

        if (package.MakesVip)
            return "VIP";

        return package.MakesFeatured ? "Featured" : null;
    }

    public static string ResolvePromotionStatus(ListingPromotion entity, string? paymentStatus)
    {
        var utcNow = DateTime.UtcNow;

        if (entity.IsActive && entity.StartsAt <= utcNow && entity.EndsAt > utcNow)
            return "Active";

        if (entity.IsActive && entity.EndsAt <= utcNow)
            return "Expired";

        return paymentStatus?.Trim().ToLowerInvariant() switch
        {
            "failed" => "Rejected",
            "cancelled" => "Cancelled",
            "refunded" => "Cancelled",
            _ => "Pending"
        };
    }
}
