namespace AutoParts.Business.Features.Admin.Dtos.Users;

public class AdminUserDetailDto : AdminUserListItemDto
{
    public List<AdminUserActivityLogDto> RecentActivityLogs { get; set; } = new();
}
