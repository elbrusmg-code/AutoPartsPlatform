using AutoParts.Core.Enums;

namespace AutoParts.Business.Features.Listings.Dtos;

public class ChangeListingStatusRequest
{
    public int UserId { get; set; }
    public ListingStatus NewStatus { get; set; }
    public string? Reason { get; set; }
    public string? Note { get; set; }
}
