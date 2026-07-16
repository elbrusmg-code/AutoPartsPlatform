namespace AutoParts.Business.Features.Monetization.Dtos;

public sealed class PromotionShopPackageDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string PackageType { get; set; } = string.Empty;
    public string TargetType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<string> Benefits { get; set; } = [];
    public int DisplayPriority { get; set; }
    public string? AllowedSellerType { get; set; }
    public string Status { get; set; } = "Active";
    public List<PromotionShopPlanDto> Plans { get; set; } = [];
}

public sealed class PromotionShopPlanDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = "AZN";
    public int? DurationDays { get; set; }
    public int? ManualBumpCreditAmount { get; set; }
    public int? AutoBumpIntervalMinutes { get; set; }
    public int? AutoBumpMaxCount { get; set; }
    public bool EnablesVip { get; set; }
    public bool EnablesPremium { get; set; }
    public bool EnablesSearchBoost { get; set; }
    public bool MakesFeatured { get; set; }
    public bool HighlightsListing { get; set; }
    public bool IsPopular { get; set; }
    public bool IsRecommended { get; set; }
    public string? Notes { get; set; }
    public string? DisabledReason { get; set; }
}

public sealed class PromotionShopDto
{
    public List<PromotionShopPackageDto> Packages { get; set; } = [];
}

public sealed class ActivatePromotionShopRequest
{
    public int PlanId { get; set; }
    public int? ListingId { get; set; }
    public List<int>? SelectedListingIds { get; set; }
    public string IdempotencyKey { get; set; } = string.Empty;
}

public sealed class PromotionShopActivationDto
{
    public int PurchaseId { get; set; }
    public string EntitlementType { get; set; } = string.Empty;
    public int? EntitlementId { get; set; }
    public bool WasIdempotentReplay { get; set; }
    public string Message { get; set; } = string.Empty;
}

public sealed class PromotionEntitlementsDto
{
    public ManualBumpEntitlementDto ManualBump { get; set; } = new();
    public List<SellerAutoBumpEntitlementDto> AutoBumpSubscriptions { get; set; } = [];
    public List<SellerListingPromotionEntitlementDto> ListingPromotions { get; set; } = [];
    public SellerStoreEntitlementDto? StoreSubscription { get; set; }
}

public sealed class ManualBumpEntitlementDto
{
    public int Balance { get; set; }
    public int UsedCount { get; set; }
    public DateTime? LastUsedAt { get; set; }
}

public sealed class PromotionListingOptionDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
}

public sealed class SellerAutoBumpEntitlementDto
{
    public int Id { get; set; }
    public string PackageName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public int IntervalMinutes { get; set; }
    public int MaxBumpCount { get; set; }
    public int CompletedBumpCount { get; set; }
    public int ActiveListingCount { get; set; }
    public int ListingCapacity { get; set; }
    public int CapacityRemaining { get; set; }
    public DateTime NextRunAt { get; set; }
    public DateTime EndsAt { get; set; }
    public List<PromotionListingOptionDto> Listings { get; set; } = [];
}

public sealed class SellerListingPromotionEntitlementDto
{
    public int Id { get; set; }
    public string ListingTitle { get; set; } = string.Empty;
    public string ListingSlug { get; set; } = string.Empty;
    public string PackageName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public DateTime? StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }
    public string? RejectionReason { get; set; }
}

public sealed class SellerStoreEntitlementDto
{
    public string PackageName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public DateTime EndsAt { get; set; }
    public List<string> Benefits { get; set; } = [];
}
