namespace AutoParts.Business.Features.PartRequests.Dtos;

public class CreateSellerOfferRequest
{
    public int UserId { get; set; }
    public int PartRequestId { get; set; }
    public int SellerProfileId { get; set; }

    public decimal? Price { get; set; }
    public int? CurrencyId { get; set; }

    public string? Message { get; set; }
    public string? DeliveryNote { get; set; }
    public int? ListingId { get; set; }

    public List<SellerOfferImageInputDto> Images { get; set; } = new();
}
