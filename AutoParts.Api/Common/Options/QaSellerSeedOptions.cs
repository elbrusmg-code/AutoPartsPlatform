namespace AutoParts.Api.Common.Options;

public class QaSellerSeedOptions
{
    public bool Enabled { get; set; }
    public string Email { get; set; } = "qa.seller@autoparts.local";
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = "QA Stage 22A Seller";
    public string StoreName { get; set; } = "QA Stage 22A Store";
    public string Slug { get; set; } = "qa-stage-22a-store";
}
