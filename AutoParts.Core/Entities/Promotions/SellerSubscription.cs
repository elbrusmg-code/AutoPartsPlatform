using AutoParts.Core.Common;
using AutoParts.Core.Entities.Sellers;

namespace AutoParts.Core.Entities.Promotions;

public class SellerSubscription : SoftDeleteEntity
{
    public int SellerProfileId { get; set; }
    public SellerProfile SellerProfile { get; set; } = null!;

    public int PromotionPackageId { get; set; }
    public PromotionPackage PromotionPackage { get; set; } = null!;
    public int? PromotionPurchaseId { get; set; }
    public PromotionPurchase? PromotionPurchase { get; set; }

    public string Status { get; set; } = "Active";
    public string PackageCodeSnapshot { get; set; } = string.Empty;
    public string PackageNameSnapshot { get; set; } = string.Empty;
    public string PackageTypeSnapshot { get; set; } = string.Empty;
    public int? DurationDaysSnapshot { get; set; }
    public bool StoreBadgeEnabled { get; set; }
    public bool StoreFeaturedEnabled { get; set; }
    public bool StorePriorityBoostEnabled { get; set; }
    public int? MonthlyManualBumpCreditsSnapshot { get; set; }
    public decimal? ListingPromotionDiscountPercentSnapshot { get; set; }
    public int DisplayPrioritySnapshot { get; set; }
    public int GrantedManualBumpCreditsTotal { get; set; }
    public DateTime? LastCreditGrantAt { get; set; }
    public DateTime? NextCreditGrantAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancelReason { get; set; }
    public string? AdminNote { get; set; }

    public DateTime StartsAt { get; set; } = DateTime.UtcNow;
    public DateTime EndsAt { get; set; }

    public bool IsActive { get; set; } = true;
    public bool AutoRenew { get; set; }

    public int? PaymentTransactionId { get; set; }

}
