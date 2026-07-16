namespace AutoParts.Business.Features.Listings.Dtos;

public class ListingDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? PartName { get; set; }

    public decimal? Price { get; set; }
    public int? CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public string? CurrencySymbol { get; set; }

    public int? BrandId { get; set; }
    public string? BrandName { get; set; }

    public int? CarModelId { get; set; }
    public string? CarModelName { get; set; }

    public int? CarGenerationId { get; set; }
    public string? CarGenerationName { get; set; }

    public int? BodyCodeId { get; set; }
    public string? BodyCode { get; set; }

    public int? EngineCodeId { get; set; }
    public string? EngineCode { get; set; }

    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }

    public int? PartCategoryId { get; set; }
    public string? PartCategoryName { get; set; }

    public int? PartSubCategoryId { get; set; }
    public string? PartSubCategoryName { get; set; }

    public int? CityId { get; set; }
    public string? CityName { get; set; }

    public bool IsVip { get; set; }
    public bool IsPremium { get; set; }
    public bool IsFeatured { get; set; }
    public List<string> ActivePromotionTypes { get; set; } = new();
    public List<ListingPromotionSummaryDto> ActivePromotions { get; set; } = new();
    public bool CanPromote { get; set; }
    public string? Status { get; set; }
    public string? StatusLabel { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime? LastModeratedAt { get; set; }
    public bool IsPublic { get; set; }
    public bool CanEdit { get; set; }
    public bool CanResubmit { get; set; }

    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }
    public List<string> OemNumbers { get; set; } = new();
    public List<string> AlternativePartNumbers { get; set; } = new();
    public List<ListingCompatibilityDto> Compatibilities { get; set; } = new();

    public int ViewCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastBumpedAt { get; set; }

    public ListingSellerSummaryDto? Seller { get; set; }
    public ListingContactDto? Contact { get; set; }
    public string? SellerType { get; set; }
    public string? SellerDisplayName { get; set; }
    public string? SellerCityName { get; set; }
    public string? SellerSlug { get; set; }
    public string? SellerLogoUrl { get; set; }
    public decimal? SellerLatitude { get; set; }
    public decimal? SellerLongitude { get; set; }
    public string? IndividualSellerSlug { get; set; }
    public bool IsVerifiedSeller { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhoneMasked { get; set; }
    public string? ContactPhone { get; set; }
    public string? WhatsappNumber { get; set; }
    public bool CanRevealPhone { get; set; }
    public bool CanOpenWhatsapp { get; set; }
    public List<ListingImageDto> Images { get; set; } = new();
    public List<ListingStatusHistoryDto> StatusHistory { get; set; } = new();
}
