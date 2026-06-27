namespace AutoParts.Business.Features.Monetization.Dtos;

public class AdCampaignDto
{
    public int Id { get; set; }
    public int AdPlacementId { get; set; }
    public string? PlacementCode { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? TargetUrl { get; set; }

    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }

    public string? StatusCode { get; set; }
    public decimal? Amount { get; set; }
    public int? PaymentTransactionId { get; set; }
}
