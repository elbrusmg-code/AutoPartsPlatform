using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Admin;

public class AdminActionLog : BaseEntity
{
    // Later this can reference AppUser.
    public int? AdminUserId { get; set; }

    // Example: listing_approved, listing_rejected, seller_approved, user_blocked.
    // Keep as string for flexibility.
    public string ActionCode { get; set; } = null!;

    // Example: Listing, SellerProfile, User, PartRequest.
    public string? TargetEntityName { get; set; }

    public int? TargetEntityId { get; set; }

    public string? Description { get; set; }
    public string? Reason { get; set; }

    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
