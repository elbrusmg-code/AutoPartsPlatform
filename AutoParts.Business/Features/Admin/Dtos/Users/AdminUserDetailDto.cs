namespace AutoParts.Business.Features.Admin.Dtos.Users;

public class AdminUserDetailDto : AdminUserListItemDto
{
    public DateTime? UpdatedAt { get; set; }
    public string? BanReason { get; set; }
    public DateTime? BannedAt { get; set; }
    public AdminUserSellerProfileDto? SellerProfile { get; set; }
    public AdminUserListingSummaryDto ListingSummary { get; set; } = new();
    public List<AdminUserLatestListingDto> LatestListings { get; set; } = new();
    public AdminUserReportSummaryDto Reports { get; set; } = new();
    public AdminUserPromotionSummaryDto PromotionSummary { get; set; } = new();
    public List<AdminUserLatestPromotionDto> LatestPromotions { get; set; } = new();
    public List<AdminUserActivityLogDto> RecentActivityLogs { get; set; } = new();
}

public class AdminUserSellerProfileDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Slug { get; set; }
    public string? Status { get; set; }
    public bool IsActive { get; set; }
}

public class AdminUserListingSummaryDto
{
    public int TotalListings { get; set; }
    public int ActiveListings { get; set; }
    public int PendingListings { get; set; }
    public int RejectedListings { get; set; }
    public int BlockedListings { get; set; }
}

public class AdminUserLatestListingDto
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Slug { get; set; }
    public string? Status { get; set; }
    public decimal Price { get; set; }
    public string? CurrencyCode { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminUserReportSummaryDto
{
    public int ReportedByUserCount { get; set; }
    public int ReportsAboutUserCount { get; set; }
    public int PendingCount { get; set; }
}

public class AdminUserPromotionSummaryDto
{
    public int ActivePromotionsCount { get; set; }
    public int PendingPromotionsCount { get; set; }
}

public class AdminUserLatestPromotionDto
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
