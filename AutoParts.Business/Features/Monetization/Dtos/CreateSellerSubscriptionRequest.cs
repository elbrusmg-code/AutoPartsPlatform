namespace AutoParts.Business.Features.Monetization.Dtos;

public class CreateSellerSubscriptionRequest
{
    public int UserId { get; set; }
    public int SellerProfileId { get; set; }
    public int PromotionPackageId { get; set; }
    public int? PaymentProviderId { get; set; }
}
