namespace AutoParts.Business.Features.Monetization.Dtos;

public class CreatePaymentTransactionRequest
{
    public int? UserId { get; set; }
    public int? PaymentProviderId { get; set; }

    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "AZN";

    public string PurposeType { get; set; } = string.Empty;
    public int? RelatedEntityId { get; set; }
}
