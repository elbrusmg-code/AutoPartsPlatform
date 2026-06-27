namespace AutoParts.Business.Features.Identity.Dtos;

public class AuthResponseDto
{
    public UserProfileDto User { get; set; } = new();
    public AuthTokenDto Tokens { get; set; } = new();
}
