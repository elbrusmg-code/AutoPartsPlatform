namespace AutoParts.Business.Features.Listings.Dtos;

public class CreateListingRequest
{
    public int UserId { get; set; }
    public int? SellerProfileId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string PartName { get; set; } = string.Empty;

    public decimal? Price { get; set; }
    public int? CurrencyId { get; set; }

    public int? BrandId { get; set; }
    public int? CarModelId { get; set; }
    public int? CarGenerationId { get; set; }
    public int? BodyCodeId { get; set; }
    public int? EngineCodeId { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public List<ListingFitmentInputDto> Fitments { get; set; } = new();

    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }

    public int PartCategoryId { get; set; }
    public int? PartSubCategoryId { get; set; }

    public int CityId { get; set; }

    public ListingContactInputDto Contact { get; set; } = new();
    public List<ListingImageInputDto> Images { get; set; } = new();
}
