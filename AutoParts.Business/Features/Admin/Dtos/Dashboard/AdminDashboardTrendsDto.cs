namespace AutoParts.Business.Features.Admin.Dtos.Dashboard;

public class AdminDashboardTrendsDto
{
    public int NewListingsLast7Days { get; set; }
    public int NewUsersLast7Days { get; set; }
    public int NewReportsLast7Days { get; set; }
    public int NewPartRequestsLast7Days { get; set; }
}
