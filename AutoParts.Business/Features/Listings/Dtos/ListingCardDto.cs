namespace AutoParts.Business.Features.Listings.Dtos;

public class ListingCardDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? PartName { get; set; }

    public decimal? Price { get; set; }
    public string? CurrencyCode { get; set; }
    public string? CurrencySymbol { get; set; }

    public string? MainImageUrl { get; set; }

    public int? BrandId { get; set; }
    public string? BrandName { get; set; }

    public int? CarModelId { get; set; }
    public string? CarModelName { get; set; }

    public int? PartCategoryId { get; set; }
    public string? PartCategoryName { get; set; }

    public int? PartSubCategoryId { get; set; }
    public string? PartSubCategoryName { get; set; }

    public int? CityId { get; set; }
    public string? CityName { get; set; }

    public bool IsVip { get; set; }
    public bool IsFeatured { get; set; }

    public int ViewCount { get; set; }
    public DateTime CreatedAt { get; set; }

    public ListingSellerSummaryDto? Seller { get; set; }
}
