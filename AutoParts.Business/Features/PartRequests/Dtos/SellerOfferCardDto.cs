namespace AutoParts.Business.Features.PartRequests.Dtos;

public class SellerOfferCardDto
{
    public int Id { get; set; }
    public int PartRequestId { get; set; }
    public int SellerProfileId { get; set; }

    public string? SellerName { get; set; }
    public string? SellerSlug { get; set; }
    public string? SellerLogoUrl { get; set; }
    public string? SellerCityName { get; set; }
    public bool SellerIsVerified { get; set; }

    public decimal? Price { get; set; }
    public int? CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public string? CurrencySymbol { get; set; }

    public string? Message { get; set; }
    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
