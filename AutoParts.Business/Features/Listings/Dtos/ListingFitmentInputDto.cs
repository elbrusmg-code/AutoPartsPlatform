namespace AutoParts.Business.Features.Listings.Dtos;

public class ListingFitmentInputDto
{
    public int? BrandId { get; set; }
    public int? CarModelId { get; set; }
    public int? CarGenerationId { get; set; }
    public int? BodyCodeId { get; set; }
    public int? EngineCodeId { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
}
