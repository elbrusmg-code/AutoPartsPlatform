using AutoParts.Business.Features.Listings.Dtos;

namespace AutoParts.Business.Features.Sellers.Dtos;

public class IndividualSellerPublicDto
{
    public string Slug { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? CityName { get; set; }
    public int ListingsCount { get; set; }
    public DateTime MemberSince { get; set; }
    public List<ListingCardDto> Listings { get; set; } = new();
}
