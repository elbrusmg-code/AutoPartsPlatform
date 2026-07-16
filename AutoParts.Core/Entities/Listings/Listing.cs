using AutoParts.Core.Common;
using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Entities.Vehicle;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Listings;

public class Listing : SoftDeleteEntity
{
    // OwnerUserId can be null for guest listings.
    // Later this can reference AppUser when identity is added.
    public int? OwnerUserId { get; set; }

    // SellerProfileId can be null for normal user or guest listings.
    // SellerProfile entity will be added in a later stage.
    public int? SellerProfileId { get; set; }

    public string Title { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string? Description { get; set; }
    public string PartName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int CurrencyId { get; set; }
    public Currency Currency { get; set; } = null!;

    public int? CityId { get; set; }
    public City? City { get; set; }

    public int? PartCategoryId { get; set; }
    public PartCategory? PartCategory { get; set; }

    public int? PartSubCategoryId { get; set; }
    public PartSubCategory? PartSubCategory { get; set; }

    public int? BrandId { get; set; }
    public Brand? Brand { get; set; }

    public int? CarModelId { get; set; }
    public CarModel? CarModel { get; set; }

    public int? CarGenerationId { get; set; }
    public CarGeneration? CarGeneration { get; set; }

    public int? BodyCodeId { get; set; }
    public BodyCode? BodyCode { get; set; }

    public int? EngineCodeId { get; set; }
    public EngineCode? EngineCode { get; set; }

    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }

    // Example: original, used original, new aftermarket.
    // Keep as string for now. Later we can move to database-managed ListingCondition table if needed.
    public string? ConditionName { get; set; }

    // OEM/part number entered by seller/user. Full OEM catalog comes later.
    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }

    public ListingStatus Status { get; set; } = ListingStatus.PendingApproval;

    public bool IsGuestListing { get; set; }
    public bool IsNegotiable { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsVip { get; set; }

    public int ViewCount { get; set; }
    public int WhatsAppClickCount { get; set; }
    public int PhoneClickCount { get; set; }

    public DateTime? ApprovedAt { get; set; }
    public int? ApprovedByUserId { get; set; }

    public DateTime? RejectedAt { get; set; }
    public int? RejectedByUserId { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime? ExpiresAt { get; set; }
    public DateTime? LastBumpedAt { get; set; }

    public ListingContact? Contact { get; set; }

    public ICollection<ListingFitment> Fitments { get; set; } = new List<ListingFitment>();
    public ICollection<ListingImage> Images { get; set; } = new List<ListingImage>();
    public ICollection<ListingFavorite> Favorites { get; set; } = new List<ListingFavorite>();
    public ICollection<ListingStatusHistory> StatusHistories { get; set; } = new List<ListingStatusHistory>();
    public ICollection<ListingView> Views { get; set; } = new List<ListingView>();
}
