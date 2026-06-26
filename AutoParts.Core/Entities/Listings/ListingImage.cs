using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Listings;

public class ListingImage : SoftDeleteEntity
{
    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;

    public string Url { get; set; } = null!;
    public string? PublicId { get; set; }

    public string? AltText { get; set; }

    public bool IsMain { get; set; }
    public int DisplayOrder { get; set; }
}
