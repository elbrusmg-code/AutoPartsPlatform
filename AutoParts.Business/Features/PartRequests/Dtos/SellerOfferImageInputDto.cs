namespace AutoParts.Business.Features.PartRequests.Dtos;

public class SellerOfferImageInputDto
{
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
}
