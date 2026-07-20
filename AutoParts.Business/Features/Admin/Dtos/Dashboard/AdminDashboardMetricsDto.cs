namespace AutoParts.Business.Features.Admin.Dtos.Dashboard;

public class AdminDashboardMetricsDto
{
    public int TotalListings { get; set; }
    public int PendingListings { get; set; }
    public int ApprovedListings { get; set; }
    public int RejectedListings { get; set; }
    public int ActiveSellerProfiles { get; set; }
    public int PendingSellerProfiles { get; set; }
    public int TotalUsers { get; set; }
    public int NewUsersLast7Days { get; set; }
    public int OpenReports { get; set; }
    public int ReportsPendingReview { get; set; }
    public int TotalPartRequests { get; set; }
    public int OpenPartRequests { get; set; }
    public int ActivePromotionPackages { get; set; }
    public int ActivePremiumListings { get; set; }
    public int ActiveVipListings { get; set; }
    public int ActiveAutoBumpSubscriptions { get; set; }
    public int OemCatalogItems { get; set; }
    public int OemCatalogUnverifiedItems { get; set; }
}
