using AutoParts.Core.Common;
using AutoParts.Core.Entities.Listings;

namespace AutoParts.Core.Entities.Promotions;

public class ListingPromotion : SoftDeleteEntity
{
    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;

    public int PromotionPackageId { get; set; }
    public PromotionPackage PromotionPackage { get; set; } = null!;

    public DateTime StartsAt { get; set; } = DateTime.UtcNow;
    public DateTime EndsAt { get; set; }

    public bool IsActive { get; set; } = true;

    // Later this can reference a payment transaction.
    public int? PaymentTransactionId { get; set; }

}
