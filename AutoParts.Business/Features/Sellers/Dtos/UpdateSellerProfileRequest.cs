namespace AutoParts.Business.Features.Sellers.Dtos;

public class UpdateSellerProfileRequest
{
    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public string? BannerUrl { get; set; }

    public int SellerProfileTypeId { get; set; }
    public int CityId { get; set; }

    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? WhatsAppNumber { get; set; }
    public string? Email { get; set; }
    public string? WebsiteUrl { get; set; }

    // Social links — previously orphan entity fields, now round-tripped.
    public string? InstagramUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? TikTokUrl { get; set; }

    // Optional map coordinates. Kept simple; no external map integration.
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public List<int> BrandIds { get; set; } = new();
}
