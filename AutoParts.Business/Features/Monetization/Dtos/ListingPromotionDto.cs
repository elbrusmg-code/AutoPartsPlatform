namespace AutoParts.Business.Features.Monetization.Dtos;

public class ListingPromotionDto
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public int PromotionPackageId { get; set; }

    public string? PackageName { get; set; }
    public string? PackageCode { get; set; }
    public string? PromotionTypeCode { get; set; }
    public int? DurationDays { get; set; }

    // Resolved promotion type: Vip, Featured, Bump, Homepage, SearchBoost
    public string Type { get; set; } = string.Empty;

    // Status: Pending, Active, Rejected, Expired, Cancelled
    public string? StatusCode { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime? StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }

    // Financial info (kept for future when real payment is added)
    public decimal Amount { get; set; }
    public decimal? FuturePrice { get; set; }
    public string? CurrencyCode { get; set; }
    public int? PaymentTransactionId { get; set; }
    public string? PaymentTransactionNumber { get; set; }

    // Whether this promotion was free when requested
    public bool IsFree { get; set; } = true;
    public bool IsFreeCurrently { get; set; } = true;

    public bool MakesVip { get; set; }
    public bool MakesFeatured { get; set; }
    public bool MovesToTop { get; set; }
    public bool HighlightsListing { get; set; }

    // Approval tracking
    public DateTime? ApprovedAt { get; set; }
    public int? ApprovedByAdminId { get; set; }

    public int? RequestedByUserId { get; set; }
    public int? OwnerUserId { get; set; }
    public int? SellerProfileId { get; set; }
    public string? ListingTitle { get; set; }
    public string? ListingSlug { get; set; }
    public DateTime CreatedAt { get; set; }
}
