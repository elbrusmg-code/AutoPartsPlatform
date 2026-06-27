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
            TargetType = entity.TargetType,
            DurationDays = entity.DurationDays,
            Price = entity.Price,
            CurrencyId = entity.CurrencyId,
            MakesVip = entity.MakesVip,
            MakesFeatured = entity.MakesFeatured,
            MovesToTop = entity.MovesToTop,
            HighlightsListing = entity.HighlightsListing,
            AllowsStatistics = entity.AllowsStatistics,
            AllowsPartRequestOffers = entity.AllowsPartRequestOffers,
            ListingLimit = entity.ListingLimit
        };
    }

    public static ListingPromotionDto ToDto(this ListingPromotion entity)
    {
        return new ListingPromotionDto
        {
            Id = entity.Id,
            ListingId = entity.ListingId,
            PromotionPackageId = entity.PromotionPackageId,
            PackageName = entity.PromotionPackage?.Name,
            StatusCode = entity.IsActive ? "active" : entity.PaymentTransactionId.HasValue ? "pending_payment" : "inactive",
            StartsAt = entity.StartsAt,
            EndsAt = entity.EndsAt,
            Amount = entity.PromotionPackage?.Price ?? 0m,
            PaymentTransactionId = entity.PaymentTransactionId
        };
    }

    public static SellerSubscriptionDto ToDto(this SellerSubscription entity)
    {
        return new SellerSubscriptionDto
        {
            Id = entity.Id,
            SellerProfileId = entity.SellerProfileId,
            PromotionPackageId = entity.PromotionPackageId,
            PackageName = entity.PromotionPackage?.Name,
            StatusCode = entity.IsActive ? "active" : entity.PaymentTransactionId.HasValue ? "pending_payment" : "inactive",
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
}
