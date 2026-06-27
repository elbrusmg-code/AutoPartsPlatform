namespace AutoParts.Business.Features.Listings.Dtos;

public class ListingStatusChangeResultDto
{
    public int ListingId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
}
