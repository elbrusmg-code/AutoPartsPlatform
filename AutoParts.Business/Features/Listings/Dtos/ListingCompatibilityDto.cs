namespace AutoParts.Business.Features.Listings.Dtos;

public class ListingCompatibilityDto
{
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
}
