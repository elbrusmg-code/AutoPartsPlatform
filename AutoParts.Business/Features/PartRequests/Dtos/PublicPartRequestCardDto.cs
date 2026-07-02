namespace AutoParts.Business.Features.PartRequests.Dtos;

public class PublicPartRequestCardDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;

    public int? CityId { get; set; }
    public string? CityName { get; set; }

    public int? BrandId { get; set; }
    public string? BrandName { get; set; }

    public int? CarModelId { get; set; }
    public string? CarModelName { get; set; }

    public int? CarGenerationId { get; set; }
    public string? CarGenerationName { get; set; }

    public int? PartCategoryId { get; set; }
    public string? PartCategoryName { get; set; }
    public string? CategoryName { get; set; }

    public int? PartSubCategoryId { get; set; }
    public string? PartSubCategoryName { get; set; }
    public string? SubCategoryName { get; set; }

    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }

    public decimal? BudgetMin { get; set; }
    public decimal? BudgetMax { get; set; }
    public decimal? MaxBudget { get; set; }
    public int? CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public string? CurrencySymbol { get; set; }

    public List<PartRequestImageDto> Images { get; set; } = new();
    public int OffersCount { get; set; }
    public int OfferCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsGuestRequest { get; set; }
}
