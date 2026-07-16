namespace AutoParts.Business.Features.Monetization.Dtos;

public class UpsertPromotionPackageRequest
{
    public int AdminUserId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string PackageType { get; set; } = string.Empty;
    public string TargetType { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? FuturePrice { get; set; }
    public bool IsFreeCurrently { get; set; }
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
    public bool MovesToTop { get; set; }
    public int DisplayPriority { get; set; }
    public string? AllowedSellerType { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
}
