using AutoParts.Core.Common;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Listings;

public class ListingStatusHistory : BaseEntity
{
    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;

    public ListingStatus OldStatus { get; set; }
    public ListingStatus NewStatus { get; set; }

    public string? Reason { get; set; }

    public int? ChangedByUserId { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
