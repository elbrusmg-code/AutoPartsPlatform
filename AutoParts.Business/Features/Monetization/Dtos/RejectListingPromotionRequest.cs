namespace AutoParts.Business.Features.Monetization.Dtos;

public class RejectListingPromotionRequest
{
    public int AdminUserId { get; set; }
    public string? Reason { get; set; }
}
