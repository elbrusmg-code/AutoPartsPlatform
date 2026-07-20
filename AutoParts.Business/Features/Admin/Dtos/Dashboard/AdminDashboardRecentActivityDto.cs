namespace AutoParts.Business.Features.Admin.Dtos.Dashboard;

public class AdminDashboardRecentActivityDto
{
    public string Type { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? Status { get; set; }
    public string? AdminUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}
