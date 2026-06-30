using AutoParts.Business.Features.Identity.Dtos;

namespace AutoParts.Api.Common.Auth;

public class AuthSessionResponse
{
    public UserProfileDto User { get; set; } = new();
    public DateTime? AccessTokenExpiresAt { get; set; }
    public DateTime? RefreshTokenExpiresAt { get; set; }

    public static AuthSessionResponse From(AuthResponseDto authResponse)
    {
        return new AuthSessionResponse
        {
            User = authResponse.User,
            AccessTokenExpiresAt = authResponse.Tokens.AccessTokenExpiresAt,
            RefreshTokenExpiresAt = authResponse.Tokens.RefreshTokenExpiresAt
        };
    }
}
