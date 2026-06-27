namespace AutoParts.Business.Features.Identity.Dtos;

public class LogoutRequest
{
    public int UserId { get; set; }
    public string RefreshToken { get; set; } = string.Empty;
}
