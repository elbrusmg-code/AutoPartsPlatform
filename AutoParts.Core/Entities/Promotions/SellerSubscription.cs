using AutoParts.Core.Common;
using AutoParts.Core.Entities.Sellers;

namespace AutoParts.Core.Entities.Promotions;

public class SellerSubscription : SoftDeleteEntity
{
    public int SellerProfileId { get; set; }
    public SellerProfile SellerProfile { get; set; } = null!;

    public int PromotionPackageId { get; set; }
    public PromotionPackage PromotionPackage { get; set; } = null!;

    public DateTime StartsAt { get; set; } = DateTime.UtcNow;
    public DateTime EndsAt { get; set; }

    public bool IsActive { get; set; } = true;
    public bool AutoRenew { get; set; }

    public int? PaymentTransactionId { get; set; }

}
