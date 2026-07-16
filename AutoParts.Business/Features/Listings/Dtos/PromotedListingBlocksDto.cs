namespace AutoParts.Business.Features.Listings.Dtos;

public class PromotedListingBlocksDto
{
    public List<ListingCardDto> PremiumListings { get; set; } = new();
    public List<ListingCardDto> VipListings { get; set; } = new();
    public List<ListingCardDto> FeaturedListings { get; set; } = new();
    public long RotationBucket { get; set; }
}
