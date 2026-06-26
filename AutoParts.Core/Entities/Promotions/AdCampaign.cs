using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Promotions;

public class AdCampaign : SoftDeleteEntity
{
    public int AdPlacementId { get; set; }
    public AdPlacement AdPlacement { get; set; } = null!;

    public string Title { get; set; } = null!;
    public string? Description { get; set; }

    public string? ImageUrl { get; set; }
    public string? MobileImageUrl { get; set; }

    public string? TargetUrl { get; set; }

    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }

    public int Priority { get; set; }
    public bool IsActive { get; set; } = true;

    public int ViewCount { get; set; }
    public int ClickCount { get; set; }

    // Later this can reference a seller or payment transaction.
    public int? SellerProfileId { get; set; }
    public int? PaymentTransactionId { get; set; }
}
