namespace AutoParts.Business.Features.Monetization.Dtos;

public class PaymentTransactionDto
{
    public int Id { get; set; }
    public string TransactionNumber { get; set; } = string.Empty;

    public int? UserId { get; set; }
    public int? PaymentProviderId { get; set; }
    public string? ProviderName { get; set; }

    public decimal Amount { get; set; }
    public string? CurrencyCode { get; set; }

    public string? PurposeType { get; set; }
    public int? RelatedEntityId { get; set; }

    public string? StatusCode { get; set; }
    public string? ProviderReference { get; set; }
    public string? FailureReason { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}
