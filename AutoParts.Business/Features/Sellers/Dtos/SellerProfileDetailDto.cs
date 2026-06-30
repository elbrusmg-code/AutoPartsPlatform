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

    public bool IsVerified { get; set; }
    public bool IsActive { get; set; }

    public string Status { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<SellerBranchDto> Branches { get; set; } = new();
    public List<SellerWorkingHourDto> WorkingHours { get; set; } = new();
    public List<SellerBrandDto> Brands { get; set; } = new();
}
