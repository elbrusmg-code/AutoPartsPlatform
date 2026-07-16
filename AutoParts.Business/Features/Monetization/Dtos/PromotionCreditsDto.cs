namespace AutoParts.Business.Features.Monetization.Dtos;

public class PromotionCreditsDto
{
    public int ManualListingBumpBalance { get; set; }
    public List<PromotionCreditLedgerEntryDto> RecentLedgerEntries { get; set; } = new();
}

public class PromotionCreditLedgerEntryDto
{
    public int Id { get; set; }
    public string EntryType { get; set; } = string.Empty;
    public int QuantitySigned { get; set; }
    public int BalanceAfter { get; set; }
    public int? ListingId { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ManualBumpResultDto
{
    public int ListingId { get; set; }
    public int RemainingBalance { get; set; }
    public DateTime LastBumpedAt { get; set; }
    public int BumpEventId { get; set; }
    public bool WasIdempotentReplay { get; set; }
}

public class AdminGrantPromotionCreditsRequest
{
    public int AdminUserId { get; set; }
    public int? UserId { get; set; }
    public int? SellerProfileId { get; set; }
    public string CreditType { get; set; } = "ManualListingBump";
    public int Quantity { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? IdempotencyKey { get; set; }
}

public class PromotionCreditGrantResultDto
{
    public int AccountId { get; set; }
    public int Balance { get; set; }
    public int LedgerEntryId { get; set; }
    public bool WasIdempotentReplay { get; set; }
}
