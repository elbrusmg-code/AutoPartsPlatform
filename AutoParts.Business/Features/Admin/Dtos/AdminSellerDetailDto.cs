namespace AutoParts.Business.Features.Admin.Dtos;

public class AdminSellerDetailDto
{
    public int Id { get; set; }
    public int SellerProfileId { get; set; }
    public string? StoreName { get; set; }
    public string? DisplayName { get; set; }
    public string? Slug { get; set; }
    public string? ProfileType { get; set; }
    public string? Status { get; set; }
    public string? ModerationStatus { get; set; }
    public string? RejectionReason { get; set; }
    public int? OwnerUserId { get; set; }
    public string? OwnerName { get; set; }
    public string? OwnerEmail { get; set; }
    public string? OwnerPhoneNumber { get; set; }
    public string? CityName { get; set; }
    public string? AddressLine { get; set; }
    public string? PhoneNumber { get; set; }
    public string? WhatsAppNumber { get; set; }
    public string? Email { get; set; }
    public string? LogoUrl { get; set; }
    public string? CoverImageUrl { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? RejectedAt { get; set; }
    public List<AdminSellerWorkingHourDto> WorkingHours { get; set; } = new();
    public AdminSellerListingSummaryDto ListingSummary { get; set; } = new();
    public List<AdminSellerLatestListingDto> LatestListings { get; set; } = new();
    public AdminSellerPromotionSummaryDto PromotionSummary { get; set; } = new();
    public List<AdminSellerLatestPromotionDto> LatestPromotions { get; set; } = new();
    public AdminSellerReportSummaryDto Reports { get; set; } = new();
    public AdminSellerUploadSummaryDto Uploads { get; set; } = new();
}

public class AdminSellerWorkingHourDto
{
    public int DayOfWeek { get; set; }
    public string? OpensAt { get; set; }
    public string? ClosesAt { get; set; }
    public bool IsClosed { get; set; }
}

public class AdminSellerListingSummaryDto
{
    public int TotalListings { get; set; }
    public int PendingListings { get; set; }
    public int ActiveListings { get; set; }
    public int RejectedListings { get; set; }
    public int BlockedListings { get; set; }
}

public class AdminSellerLatestListingDto
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Slug { get; set; }
    public string? Status { get; set; }
    public decimal Price { get; set; }
    public string? CurrencyCode { get; set; }
    public string? MainImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminSellerPromotionSummaryDto
{
    public int ActivePromotionsCount { get; set; }
    public int PendingPromotionsCount { get; set; }
}

public class AdminSellerLatestPromotionDto
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public string? ListingTitle { get; set; }
    public string? PackageName { get; set; }
    public string? PromotionTypeCode { get; set; }
    public string? StatusCode { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }
}

public class AdminSellerReportSummaryDto
{
    public int TotalCount { get; set; }
    public int PendingCount { get; set; }
}

public class AdminSellerUploadSummaryDto
{
    public bool HasLogo { get; set; }
    public bool HasCover { get; set; }
    public int ListingImageCount { get; set; }
}
