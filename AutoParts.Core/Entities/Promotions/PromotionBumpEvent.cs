using AutoParts.Core.Common;
using AutoParts.Core.Entities.Listings;

namespace AutoParts.Core.Entities.Promotions;

public class PromotionBumpEvent : BaseEntity
{
    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;
    public int? PromotionCreditAccountId { get; set; }
    public PromotionCreditAccount? PromotionCreditAccount { get; set; }
    public int? PromotionCreditLedgerEntryId { get; set; }
    public PromotionCreditLedgerEntry? PromotionCreditLedgerEntry { get; set; }
    public int? PromotionPurchaseId { get; set; }
    public PromotionPurchase? PromotionPurchase { get; set; }
    public int? AutoBumpSubscriptionId { get; set; }
    public ListingAutoBumpSubscription? AutoBumpSubscription { get; set; }
    public int? WorkerRunId { get; set; }
    public PromotionWorkerRun? WorkerRun { get; set; }
    public string Source { get; set; } = "Manual";
    public DateTime BumpedAt { get; set; }
    public DateTime? PreviousLastBumpedAt { get; set; }
    public DateTime NewLastBumpedAt { get; set; }
    public string? IdempotencyKey { get; set; }
    public int? ActorUserId { get; set; }
    public int? SellerProfileId { get; set; }
    public string Outcome { get; set; } = "Succeeded";
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
