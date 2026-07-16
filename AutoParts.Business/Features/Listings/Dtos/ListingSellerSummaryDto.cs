namespace AutoParts.Business.Features.Listings.Dtos;

public class ListingSellerSummaryDto
{
    public int? SellerProfileId { get; set; }
    public string? SellerName { get; set; }
    public string? SellerSlug { get; set; }
    public string? SellerLogoUrl { get; set; }
    public string? SellerTypeName { get; set; }
    public bool IsVerified { get; set; }
    public bool IsStorePremium { get; set; }
    public string? StoreBadgeLabel { get; set; }
}
