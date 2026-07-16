namespace AutoParts.Business.Features.Sellers.Dtos;

public class SellerProfileDetailDto
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public string? BannerUrl { get; set; }

    public int? SellerProfileTypeId { get; set; }
    public string? SellerTypeName { get; set; }

    public int? CityId { get; set; }
    public string? CityName { get; set; }

    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? WhatsAppNumber { get; set; }
    public string? Email { get; set; }
    public string? WebsiteUrl { get; set; }

    public string? InstagramUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? TikTokUrl { get; set; }

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public bool IsVerified { get; set; }
    public bool IsPremium { get; set; }
    public bool IsStorePremium { get; set; }
    public string? StoreBadgeLabel { get; set; }
    public DateTime? StoreFeaturedUntil { get; set; }
    public int StorePriority { get; set; }
    public DateTime? ActiveSellerSubscriptionEndsAt { get; set; }
    public bool IsActive { get; set; }

    public string Status { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }

    // Read-only public stats. Never editable via update DTO.
    public int ViewCount { get; set; }
    public int PhoneClickCount { get; set; }
    public int WhatsAppClickCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<SellerBranchDto> Branches { get; set; } = new();
    public List<SellerWorkingHourDto> WorkingHours { get; set; } = new();
    public List<SellerBrandDto> Brands { get; set; } = new();
}
