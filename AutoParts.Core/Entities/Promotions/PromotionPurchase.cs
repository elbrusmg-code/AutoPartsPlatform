using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Promotions;

public class PromotionPurchase : AuditableEntity
{
    public int PurchaserUserId { get; set; }
    public int? SellerProfileId { get; set; }
    public string TargetType { get; set; } = null!;
    public int? TargetListingId { get; set; }
    public int? TargetSellerProfileId { get; set; }
    public int? TargetStoreSellerProfileId { get; set; }
    public int PromotionPackageId { get; set; }
    public PromotionPackage PromotionPackage { get; set; } = null!;
    public int? PromotionPackagePlanId { get; set; }
    public PromotionPackagePlan? PromotionPackagePlan { get; set; }
    public string PackageCodeSnapshot { get; set; } = null!;
    public string PackageNameSnapshot { get; set; } = null!;
    public string PackageTypeSnapshot { get; set; } = null!;
    public string? PlanCodeSnapshot { get; set; }
    public string? PlanLabelSnapshot { get; set; }
    public string TargetTypeSnapshot { get; set; } = null!;
    public decimal PriceSnapshot { get; set; }
    public string CurrencySnapshot { get; set; } = null!;
    public int? DurationDaysSnapshot { get; set; }
    public int? ManualBumpCreditAmountSnapshot { get; set; }
    public int? AutoBumpIntervalMinutesSnapshot { get; set; }
    public int? AutoBumpMaxCountSnapshot { get; set; }
    public bool EnablesVipSnapshot { get; set; }
    public bool EnablesPremiumSnapshot { get; set; }
    public bool EnablesSearchBoostSnapshot { get; set; }
    public bool MakesFeaturedSnapshot { get; set; }
    public bool HighlightsListingSnapshot { get; set; }
    public bool MovesToTopSnapshot { get; set; }
    public int? PaymentTransactionId { get; set; }
    public string Status { get; set; } = "Draft";
    public string? IdempotencyKey { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime? FulfilledAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public DateTime? RefundedAt { get; set; }
    public string? AdminNote { get; set; }
}
