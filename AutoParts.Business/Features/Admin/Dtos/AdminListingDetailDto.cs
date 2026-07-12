namespace AutoParts.Business.Features.Admin.Dtos;

public class AdminListingDetailDto
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? PartName { get; set; }
    public decimal Price { get; set; }
    public string? CurrencyCode { get; set; }
    public string? Status { get; set; }
    public string? ModerationStatus { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? RejectedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string? CityName { get; set; }
    public string? PartCategoryName { get; set; }
    public string? PartSubCategoryName { get; set; }
    public string? BrandName { get; set; }
    public string? CarModelName { get; set; }
    public string? CarGenerationName { get; set; }
    public string? BodyCode { get; set; }
    public string? EngineCode { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }
    public int? SellerProfileId { get; set; }
    public string? SellerName { get; set; }
    public string? SellerSlug { get; set; }
    public int? OwnerUserId { get; set; }
    public string? OwnerName { get; set; }
    public bool IsGuestListing { get; set; }
    public string? GuestContactName { get; set; }
    public string? GuestPhoneNumber { get; set; }
    public string? GuestWhatsAppNumber { get; set; }
    public string? GuestEmail { get; set; }
    public List<AdminListingImageDto> Images { get; set; } = new();
    public List<AdminListingPromotionSummaryDto> ActivePromotions { get; set; } = new();
    public List<string> ActivePromotionTypes { get; set; } = new();
    public AdminListingReportSummaryDto Reports { get; set; } = new();
    public int UploadImageCount { get; set; }
    public List<string> StatusHistory { get; set; } = new();
}

public class AdminListingImageDto
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public bool IsMain { get; set; }
    public int DisplayOrder { get; set; }
}

public class AdminListingPromotionSummaryDto
{
    public int Id { get; set; }
    public string? PackageName { get; set; }
    public string? PromotionTypeCode { get; set; }
    public string? StatusCode { get; set; }
    public DateTime? StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }
}

public class AdminListingReportSummaryDto
{
    public int TotalCount { get; set; }
    public int PendingCount { get; set; }
    public int ResolvedCount { get; set; }
}
