namespace AutoParts.Business.Features.Admin.Dtos.Users;

public class AdminUserActivityLogDto
{
    public int Id { get; set; }
    public string? Action { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime CreatedAt { get; set; }
}
