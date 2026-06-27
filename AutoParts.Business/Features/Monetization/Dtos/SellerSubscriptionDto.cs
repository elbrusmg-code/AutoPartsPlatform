namespace AutoParts.Business.Features.Monetization.Dtos;

public class SellerSubscriptionDto
{
    public int Id { get; set; }
    public int SellerProfileId { get; set; }
    public int PromotionPackageId { get; set; }

    public string? PackageName { get; set; }
    public string? StatusCode { get; set; }

    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }

    public decimal Amount { get; set; }
    public int? PaymentTransactionId { get; set; }
}
