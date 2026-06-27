namespace AutoParts.Business.Features.PartRequests.Dtos;

public class SellerOfferDetailDto : SellerOfferCardDto
{
    public string? DeliveryNote { get; set; }
    public int? ListingId { get; set; }
    public List<SellerOfferImageDto> Images { get; set; } = new();
}
