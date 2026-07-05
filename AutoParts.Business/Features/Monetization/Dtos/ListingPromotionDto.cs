namespace AutoParts.Business.Features.Monetization.Dtos;

public class ListingPromotionDto
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public int PromotionPackageId { get; set; }

    public string? PackageName { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? StatusCode { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime? StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }

    public decimal Amount { get; set; }
    public string? CurrencyCode { get; set; }
    public int? PaymentTransactionId { get; set; }
    public string? PaymentTransactionNumber { get; set; }
    public int? OwnerUserId { get; set; }
    public int? SellerProfileId { get; set; }
    public string? ListingTitle { get; set; }
    public string? ListingSlug { get; set; }
    public DateTime CreatedAt { get; set; }
}
