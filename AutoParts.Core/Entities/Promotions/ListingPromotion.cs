using AutoParts.Core.Common;
using AutoParts.Core.Entities.Listings;

namespace AutoParts.Core.Entities.Promotions;

public class ListingPromotion : SoftDeleteEntity
{
    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;

    public int PromotionPackageId { get; set; }
    public PromotionPackage PromotionPackage { get; set; } = null!;

    // Free promotion workflow status. One of: Pending, Active, Rejected, Expired, Cancelled.
    // Replaces payment-status-derived logic. IsActive is kept for backwards compat with old queries.
    public string PromotionStatus { get; set; } = "Pending";

    public DateTime? StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }

    // IsActive kept for backwards-compatible DB queries. Set to true when PromotionStatus = Active.
    public bool IsActive { get; set; } = false;

    // User who requested the promotion.
    public int? RequestedByUserId { get; set; }

    // Admin approval tracking.
    public DateTime? ApprovedAt { get; set; }
    public int? ApprovedByAdminId { get; set; }

    // Rejection reason stored directly (no payment required).
    public string? RejectionReason { get; set; }

    // Whether this promotion was free at the time of request.
    public bool IsFree { get; set; } = true;

    // Future-ready: will reference a payment transaction when paid promotions are added.
    public int? PaymentTransactionId { get; set; }
    public string? PaymentStatus { get; set; }
}
