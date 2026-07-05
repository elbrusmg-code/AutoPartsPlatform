namespace AutoParts.Business.Features.Monetization.Dtos;

public class CreateListingPromotionRequest
{
    public int UserId { get; set; }
    public int ListingId { get; set; }
    public int PromotionPackageId { get; set; }
    public int? PaymentProviderId { get; set; }
    public string? Note { get; set; }
    public string? PaymentMethod { get; set; }
}
