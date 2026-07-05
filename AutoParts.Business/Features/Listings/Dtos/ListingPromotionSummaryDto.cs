namespace AutoParts.Business.Features.Listings.Dtos;

public class ListingPromotionSummaryDto
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? PackageName { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }
}
