namespace AutoParts.Business.Features.Listings.Dtos;

public class TrackListingViewRequest
{
    public int ListingId { get; set; }
    public int? UserId { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
}
