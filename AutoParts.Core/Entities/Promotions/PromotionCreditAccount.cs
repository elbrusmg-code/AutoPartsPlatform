using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Promotions;

public class PromotionCreditAccount : AuditableEntity
{
    public int? OwnerUserId { get; set; }
    public int? SellerProfileId { get; set; }
    public string CreditType { get; set; } = "ManualListingBump";
    public int Balance { get; set; }
    public uint Version { get; set; }
    public ICollection<PromotionCreditLedgerEntry> LedgerEntries { get; set; } = new List<PromotionCreditLedgerEntry>();
}
