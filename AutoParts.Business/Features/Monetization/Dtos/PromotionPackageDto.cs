namespace AutoParts.Business.Features.Monetization.Dtos;

public class PromotionPackageDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string? TargetType { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? PromotionTypeCode { get; set; }
    public string? Placement { get; set; }
    public string PackageType { get; set; } = "Featured";
    public int? DurationDays { get; set; }
    public int? ManualBumpCreditAmount { get; set; }
    public int? AutoBumpIntervalMinutes { get; set; }
    public int? AutoBumpMaxCount { get; set; }

    public decimal Price { get; set; }
    public decimal? FuturePrice { get; set; }
    public bool IsFreeCurrently { get; set; } = true;
    public int? CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public string? CurrencySymbol { get; set; }

    public bool MakesVip { get; set; }
    public bool EnablesVip { get; set; }
    public bool EnablesPremium { get; set; }
    public bool EnablesSearchBoost { get; set; }
    public bool MakesFeatured { get; set; }
    public bool MovesToTop { get; set; }
    public bool HighlightsListing { get; set; }
    public bool AllowsStatistics { get; set; }
    public bool AllowsPartRequestOffers { get; set; }

    public int? ListingLimit { get; set; }
    public int DisplayPriority { get; set; }
    public string? AllowedSellerType { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; }
    public List<PromotionPackagePlanDto> Plans { get; set; } = [];
}

public sealed class PromotionPackagePlanDto
{
    public int Id { get; set; }
    public int PromotionPackageId { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int CurrencyId { get; set; }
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
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public string? Notes { get; set; }
}

public sealed class UpsertPromotionPackagePlanRequest
{
    public int AdminUserId { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int CurrencyId { get; set; }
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
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
}
