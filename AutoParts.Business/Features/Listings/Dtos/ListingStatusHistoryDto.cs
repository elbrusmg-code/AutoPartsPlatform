namespace AutoParts.Business.Features.Listings.Dtos;

public class ListingStatusHistoryDto
{
    public int Id { get; set; }
    public int ListingId { get; set; }

    public string? OldStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;

    public string? Reason { get; set; }
    public string? Note { get; set; }

    public int? ChangedByUserId { get; set; }
    public DateTime ChangedAt { get; set; }
}
