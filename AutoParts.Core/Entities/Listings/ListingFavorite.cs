using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Listings;

public class ListingFavorite : BaseEntity
{
    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;

    // Later this can reference AppUser when identity is added.
    public int UserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
