namespace AutoParts.Business.Features.Admin.Dtos.Dashboard;

public class AdminDashboardSummaryDto
{
    public List<AdminDashboardCountCardDto> Counts { get; set; } = new();
    public AdminDashboardPaymentSummaryDto Payments { get; set; } = new();
    public AdminDashboardModerationSummaryDto Moderation { get; set; } = new();
    public AdminDashboardMetricsDto Metrics { get; set; } = new();
    public AdminDashboardTrendsDto Trends { get; set; } = new();
    public List<AdminDashboardAttentionItemDto> AttentionQueue { get; set; } = new();
    public List<AdminDashboardRecentActivityDto> RecentActivities { get; set; } = new();
}
