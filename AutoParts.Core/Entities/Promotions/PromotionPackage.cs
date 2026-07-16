using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Promotions;

public class PromotionPackage : SoftDeleteEntity
{
    public string PackageType { get; set; } = "Featured";
    // Example: listing_vip_7_days, listing_boost_3_days, store_premium_monthly
    public string Code { get; set; } = null!;

    // Default display name. Later translations can be added.
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    // listing, seller_profile, store, banner. Keep as string for now, not enum.
    public string TargetType { get; set; } = null!;

    // Promotion type code: Vip, Featured, Bump, Premium.
    public string PromotionTypeCode { get; set; } = "Featured";

    public decimal Price { get; set; }

    // When true, this package is free and owners can request without payment.
    public bool IsFreeCurrently { get; set; } = true;

    // Future price when billing is enabled. Null = not yet priced.
    public decimal? FuturePrice { get; set; }

    public int CurrencyId { get; set; }

    // Duration in days. Example: 3, 7, 14, 30.
    public int? DurationDays { get; set; }

    public int? ManualBumpCreditAmount { get; set; }
    public int? AutoBumpIntervalMinutes { get; set; }
    public int? AutoBumpMaxCount { get; set; }

    public bool EnablesVip { get; set; }
    public bool EnablesPremium { get; set; }
    public bool EnablesSearchBoost { get; set; }

    public bool MakesVip { get; set; }
    public bool MakesFeatured { get; set; }
    public bool MovesToTop { get; set; }
    public bool HighlightsListing { get; set; }

    // For store/seller packages.
    public int? ListingLimit { get; set; }
    public bool AllowsStatistics { get; set; }
    public bool AllowsPartRequestOffers { get; set; }

    public int DisplayOrder { get; set; }
    public int DisplayPriority { get; set; }
    public string? AllowedSellerType { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<ListingPromotion> ListingPromotions { get; set; } = new List<ListingPromotion>();
    public ICollection<SellerSubscription> SellerSubscriptions { get; set; } = new List<SellerSubscription>();
    public ICollection<PromotionPackagePlan> Plans { get; set; } = new List<PromotionPackagePlan>();
}
