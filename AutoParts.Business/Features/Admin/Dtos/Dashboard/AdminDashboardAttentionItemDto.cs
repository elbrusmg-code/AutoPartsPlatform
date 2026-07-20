namespace AutoParts.Business.Features.Admin.Dtos.Dashboard;

public class AdminDashboardAttentionItemDto
{
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Count { get; set; }
    public string AdminUrl { get; set; } = string.Empty;
    public string Severity { get; set; } = "low";
}
