namespace AutoParts.Business.Features.PartRequests.Dtos;

public class PartRequestCardDto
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

    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }

    public int? PartCategoryId { get; set; }
    public string? PartCategoryName { get; set; }

    public int? CityId { get; set; }
    public string? CityName { get; set; }

    public decimal? MaxBudget { get; set; }
    public int? CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public string? CurrencySymbol { get; set; }

    public string Status { get; set; } = string.Empty;
    public int OfferCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<PartRequestImageDto> Images { get; set; } = new();
}
