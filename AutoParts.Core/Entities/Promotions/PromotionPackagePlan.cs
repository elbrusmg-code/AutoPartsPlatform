using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Promotions;

public sealed class PromotionPackagePlan : SoftDeleteEntity
{
    public int PromotionPackageId { get; set; }
    public PromotionPackage PromotionPackage { get; set; } = null!;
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
