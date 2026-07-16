namespace AutoParts.Business.Features.Sellers.Dtos;

public class SellerProfileCardDto
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }

    public int? SellerProfileTypeId { get; set; }
    public string? SellerTypeName { get; set; }

    public int? CityId { get; set; }
    public string? CityName { get; set; }

    public string? PhoneNumber { get; set; }
    public string? WhatsAppNumber { get; set; }

    public int ListingsCount { get; set; }
    public bool IsVerified { get; set; }
    public bool IsStorePremium { get; set; }
    public string? StoreBadgeLabel { get; set; }
    public int StorePriority { get; set; }
    public DateTime CreatedAt { get; set; }
}
