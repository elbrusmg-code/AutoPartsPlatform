namespace AutoParts.Business.Features.Admin.Dtos.Dashboard;

public class AdminDashboardModerationSummaryDto
{
    public int PendingListings { get; set; }
    public int ApprovedListings { get; set; }
    public int RejectedListings { get; set; }
    public int BlockedListings { get; set; }

    public int PendingSellers { get; set; }
    public int ApprovedSellers { get; set; }
    public int RejectedSellers { get; set; }
    public int BlockedSellers { get; set; }
}
