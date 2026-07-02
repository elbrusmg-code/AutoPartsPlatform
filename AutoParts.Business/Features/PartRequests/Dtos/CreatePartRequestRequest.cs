namespace AutoParts.Business.Features.PartRequests.Dtos;

public class CreatePartRequestRequest
{
    public int UserId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;
    public string? Description { get; set; }

    public int? BrandId { get; set; }
    public int? CarModelId { get; set; }
    public int? CarGenerationId { get; set; }
    public int? BodyCodeId { get; set; }
    public int? EngineCodeId { get; set; }

    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }

    public int? PartCategoryId { get; set; }
    public int? PartSubCategoryId { get; set; }

    public int CityId { get; set; }

    public decimal? MaxBudget { get; set; }
    public int? CurrencyId { get; set; }

    public string? ContactName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? WhatsAppNumber { get; set; }
    public string? Email { get; set; }

    public List<PartRequestImageInputDto> Images { get; set; } = new();
}
