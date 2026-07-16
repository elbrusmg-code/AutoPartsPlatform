using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Promotions;

public class PromotionCreditLedgerEntry : BaseEntity
{
    public int PromotionCreditAccountId { get; set; }
    public PromotionCreditAccount PromotionCreditAccount { get; set; } = null!;
    public int? PromotionPurchaseId { get; set; }
    public PromotionPurchase? PromotionPurchase { get; set; }
    public int? ListingId { get; set; }
    public string EntryType { get; set; } = null!;
    public int QuantitySigned { get; set; }
    public int BalanceAfter { get; set; }
    public string? IdempotencyKey { get; set; }
    public int? ActorUserId { get; set; }
    public int? AdminUserId { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? ReversalOfEntryId { get; set; }
    public PromotionCreditLedgerEntry? ReversalOfEntry { get; set; }
}
