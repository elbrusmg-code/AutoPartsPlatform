namespace AutoParts.Business.Features.PartRequests.Dtos;

public class PartRequestDetailDto
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;
    public string? Description { get; set; }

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

    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }

    public int? PartCategoryId { get; set; }
    public string? PartCategoryName { get; set; }

    public int? PartSubCategoryId { get; set; }
    public string? PartSubCategoryName { get; set; }

    public int? CityId { get; set; }
    public string? CityName { get; set; }

    public decimal? MaxBudget { get; set; }
    public int? CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public string? CurrencySymbol { get; set; }

    public string? ContactName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? WhatsAppNumber { get; set; }
    public string? Email { get; set; }

    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public List<PartRequestImageDto> Images { get; set; } = new();

    // Offers use the detail DTO (extends the card DTO) so the owner-facing
    // comparison view can show delivery notes and offer images. Extra fields
    // are additive for existing consumers of the card shape.
    public List<SellerOfferDetailDto> Offers { get; set; } = new();
}
