namespace AutoParts.Business.Features.Admin.Dtos;

public class AdminModerationListItemDto
{
    public int Id { get; set; }
    public string TargetType { get; set; } = string.Empty;

    public string? Title { get; set; }
    public string? PartName { get; set; }
    public string? Slug { get; set; }
    public string? OwnerName { get; set; }
    public int? OwnerUserId { get; set; }
    public int? SellerProfileId { get; set; }
    public string? SellerName { get; set; }
    public string? ProfileType { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? LogoUrl { get; set; }
    public string? CoverUrl { get; set; }
    public bool IsGuestListing { get; set; }

    public decimal? Price { get; set; }
    public string? CurrencyCode { get; set; }
    public string? CityName { get; set; }
    public string? MainImageUrl { get; set; }

    public string? Status { get; set; }
    public string? ModerationStatus { get; set; }
    public string? RejectionReason { get; set; }

    public string? GuestContactName { get; set; }
    public string? GuestPhoneNumber { get; set; }
    public string? GuestWhatsAppNumber { get; set; }
    public string? GuestEmail { get; set; }

    public string? BrandName { get; set; }
    public string? CarModelName { get; set; }
    public string? CarGenerationName { get; set; }
    public string? BodyCode { get; set; }
    public string? EngineCode { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public string? PartCategoryName { get; set; }
    public string? PartSubCategoryName { get; set; }
    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }

    public List<string> ImageUrls { get; set; } = new();
    public List<string> StatusHistory { get; set; } = new();

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? RejectedAt { get; set; }
}
