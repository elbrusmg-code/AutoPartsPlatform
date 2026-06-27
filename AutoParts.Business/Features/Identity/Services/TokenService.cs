using System.Security.Cryptography;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoParts.Business.Features.Identity.Interfaces;
using AutoParts.Business.Features.Identity.Options;
using AutoParts.Core.Entities.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AutoParts.Business.Features.Identity.Services;

public class TokenService : ITokenService
{
    private const int MinimumSecretKeyLength = 32;

    private readonly JwtOptions _options;

    public TokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public string GenerateAccessToken(AppUser user)
    {
        var now = DateTime.UtcNow;
        var expires = GetAccessTokenExpirationUtc();
        var credentials = new SigningCredentials(
            CreateSigningKey(),
            SecurityAlgorithms.HmacSha256);

        var claims = CreateClaims(user);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        return GenerateToken();
    }

    public DateTime GetAccessTokenExpirationUtc()
    {
        return DateTime.UtcNow.AddMinutes(_options.AccessTokenMinutes);
    }

    public DateTime GetRefreshTokenExpirationUtc()
    {
        return DateTime.UtcNow.AddDays(_options.RefreshTokenDays);
    }

    private static string GenerateToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }

    private SymmetricSecurityKey CreateSigningKey()
    {
        if (string.IsNullOrWhiteSpace(_options.Issuer))
            throw new InvalidOperationException("JWT issuer is not configured.");

        if (string.IsNullOrWhiteSpace(_options.Audience))
            throw new InvalidOperationException("JWT audience is not configured.");

        if (string.IsNullOrWhiteSpace(_options.SecretKey) ||
            _options.SecretKey.Length < MinimumSecretKeyLength)
        {
            throw new InvalidOperationException(
                $"JWT secret key must be at least {MinimumSecretKeyLength} characters.");
        }

        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));
    }

    private static List<Claim> CreateClaims(AppUser user)
    {
        var userId = user.Id.ToString();
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        if (!string.IsNullOrWhiteSpace(user.Email))
            claims.Add(new Claim(ClaimTypes.Email, user.Email));

        if (!string.IsNullOrWhiteSpace(user.PhoneNumber))
            claims.Add(new Claim(ClaimTypes.MobilePhone, user.PhoneNumber));

        if (!string.IsNullOrWhiteSpace(user.FullName))
            claims.Add(new Claim(ClaimTypes.Name, user.FullName));

        return claims;
    }
}
