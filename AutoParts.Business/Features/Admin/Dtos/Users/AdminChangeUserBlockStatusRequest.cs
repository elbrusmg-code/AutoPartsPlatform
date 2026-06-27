namespace AutoParts.Business.Features.Admin.Dtos.Users;

public class AdminChangeUserBlockStatusRequest
{
    public int AdminUserId { get; set; }
    public bool IsBlocked { get; set; }
    public string? Reason { get; set; }
}
