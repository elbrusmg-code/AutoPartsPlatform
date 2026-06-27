namespace AutoParts.Business.Features.Monetization.Dtos;

public class ChangePaymentStatusRequest
{
    public string NewStatusCode { get; set; } = string.Empty;
    public string? ProviderReference { get; set; }
    public string? Note { get; set; }
}
