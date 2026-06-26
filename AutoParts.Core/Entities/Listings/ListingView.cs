using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Listings;

public class ListingView : BaseEntity
{
    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;

    public int? UserId { get; set; }

    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }

    public DateTime ViewedAt { get; set; } = DateTime.UtcNow;
}
