namespace AutoParts.Business.Features.Admin.Dtos.Dashboard;

public class AdminDashboardRecentActivityDto
{
    public string Type { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? Actor { get; set; }
    public DateTime CreatedAt { get; set; }
}
