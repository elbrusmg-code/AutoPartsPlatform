namespace AutoParts.Data.Search.Listings;

public class ListingSearchQuery
{
    public string? Keyword { get; set; }

    public int? BrandId { get; set; }
    public int? CarModelId { get; set; }
    public int? CarGenerationId { get; set; }
    public int? BodyCodeId { get; set; }
    public int? EngineCodeId { get; set; }

    public int? PartCategoryId { get; set; }
    public int? PartSubCategoryId { get; set; }

    public int? CityId { get; set; }
    public int? SellerProfileId { get; set; }
    public int? UserId { get; set; }

    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    public string? StatusCode { get; set; }
    public string? ModerationStatusCode { get; set; }

    public bool? IsVip { get; set; }
    public bool? IsFeatured { get; set; }
    public bool? HasImages { get; set; }

    public string? OemNumber { get; set; }
    public string? PartNumber { get; set; }
    public string? AlternativePartNumber { get; set; }
    public string? PartAliasKeyword { get; set; }
    public string? CompatibilityKeyword { get; set; }

    public ListingSearchSortOption SortBy { get; set; } = ListingSearchSortOption.Newest;

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
