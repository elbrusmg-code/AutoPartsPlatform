namespace AutoParts.Business.Features.Monetization.Dtos;

public class ActivateSellerPackageRequest
{
    public int SellerProfileId { get; set; }
    public int PackageId { get; set; }
    public int? DurationDays { get; set; }
    public bool? StoreBadgeEnabled { get; set; }
    public bool? StoreFeaturedEnabled { get; set; }
    public bool? StorePriorityBoostEnabled { get; set; }
    public int? MonthlyManualBumpCredits { get; set; }
    public decimal? DiscountPercent { get; set; }
    public string Reason { get; set; } = string.Empty;
    public int AdminUserId { get; set; }
}

public class SellerPackageActionRequest { public string Reason { get; set; } = string.Empty; public int AdminUserId { get; set; } }

public class SellerPackageSubscriptionDto
{
    public int Id { get; set; }
    public int SellerProfileId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public string SellerSlug { get; set; } = string.Empty;
    public int PromotionPackageId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PackageCode { get; set; } = string.Empty;
    public string PackageName { get; set; } = string.Empty;
    public string PackageType { get; set; } = string.Empty;
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public bool StoreBadgeEnabled { get; set; }
    public bool StoreFeaturedEnabled { get; set; }
    public bool StorePriorityBoostEnabled { get; set; }
    public int? MonthlyManualBumpCredits { get; set; }
    public decimal? DiscountPercent { get; set; }
    public int DisplayPriority { get; set; }
    public int GrantedManualBumpCreditsTotal { get; set; }
    public DateTime? LastCreditGrantAt { get; set; }
    public DateTime? NextCreditGrantAt { get; set; }
    public string? CancelReason { get; set; }
}
