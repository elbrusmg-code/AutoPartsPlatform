using AutoParts.Core.Entities.Identity;

namespace AutoParts.Business.Features.Identity.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(AppUser user);
    string GenerateRefreshToken();

    DateTime GetAccessTokenExpirationUtc();
    DateTime GetRefreshTokenExpirationUtc();
}
