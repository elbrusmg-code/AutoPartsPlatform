using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Payments;

public class PaymentTransaction : SoftDeleteEntity
{
    public int PaymentProviderId { get; set; }
    public PaymentProvider PaymentProvider { get; set; } = null!;

    public string TransactionNumber { get; set; } = null!;

    // Example: listing_promotion, seller_subscription, ad_campaign.
    // Keep as string for now, not enum.
    public string PurposeType { get; set; } = null!;

    public int? ListingPromotionId { get; set; }
    public int? SellerSubscriptionId { get; set; }
    public int? AdCampaignId { get; set; }

    public decimal Amount { get; set; }
    public int CurrencyId { get; set; }

    // Example: pending, paid, failed, cancelled, refunded.
    // Keep as string for now, not enum, because payment statuses may vary by provider.
    public string StatusCode { get; set; } = "pending";

    public string? ProviderReference { get; set; }
    public string? ProviderResponseRaw { get; set; }

    public int? UserId { get; set; }

    public DateTime? PaidAt { get; set; }
    public DateTime? FailedAt { get; set; }
    public string? FailureReason { get; set; }
}
