using System.Security.Cryptography;
using AutoParts.Api.Common.Options;
using AutoParts.Business.Features.Identity.Dtos;
using Microsoft.Extensions.Options;

namespace AutoParts.Api.Common.Auth;

public class AuthCookieService
{
    private readonly AuthCookieOptions _options;

    public AuthCookieService(IOptions<AuthCookieOptions> options)
    {
        _options = options.Value;
    }

    public string AccessTokenCookieName => _options.AccessTokenCookieName;
    public string RefreshTokenCookieName => _options.RefreshTokenCookieName;
    public string XsrfCookieName => _options.XsrfCookieName;
    public string XsrfHeaderName => _options.XsrfHeaderName;

    public void SetAuthCookies(HttpResponse response, AuthTokenDto tokens)
    {
        SetAccessTokenCookie(response, tokens.AccessToken, tokens.AccessTokenExpiresAt);
        SetRefreshTokenCookie(response, tokens.RefreshToken, tokens.RefreshTokenExpiresAt);
        SetXsrfCookie(response, GenerateXsrfToken());
    }

    public void SetAccessTokenCookie(HttpResponse response, string token, DateTime expiresAtUtc)
    {
        if (string.IsNullOrWhiteSpace(token))
            return;

        response.Cookies.Append(
            _options.AccessTokenCookieName,
            token,
            CreateCookieOptions(expiresAtUtc, httpOnly: _options.HttpOnly));
    }

    public void SetRefreshTokenCookie(HttpResponse response, string refreshToken, DateTime expiresAtUtc)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return;

        response.Cookies.Append(
            _options.RefreshTokenCookieName,
            refreshToken,
            CreateCookieOptions(expiresAtUtc, httpOnly: _options.HttpOnly));
    }

    public void ClearAuthCookies(HttpResponse response)
    {
        var expired = CreateCookieOptions(DateTimeOffset.UnixEpoch.UtcDateTime, httpOnly: true);
        response.Cookies.Delete(_options.AccessTokenCookieName, expired);
        response.Cookies.Delete(_options.RefreshTokenCookieName, expired);

        var expiredXsrf = CreateCookieOptions(DateTimeOffset.UnixEpoch.UtcDateTime, httpOnly: false);
        response.Cookies.Delete(_options.XsrfCookieName, expiredXsrf);
    }

    public void SetXsrfCookie(HttpResponse response, string xsrfToken)
    {
        response.Cookies.Append(
            _options.XsrfCookieName,
            xsrfToken,
            CreateCookieOptions(DateTime.UtcNow.AddDays(_options.RefreshTokenDays), httpOnly: false));
    }

    public void RefreshXsrfCookie(HttpResponse response)
    {
        SetXsrfCookie(response, GenerateXsrfToken());
    }

    private CookieOptions CreateCookieOptions(DateTime expiresAtUtc, bool httpOnly)
    {
        return new CookieOptions
        {
            HttpOnly = httpOnly,
            Secure = _options.Secure,
            SameSite = _options.SameSiteMode,
            Path = "/",
            Expires = DateTime.SpecifyKind(expiresAtUtc, DateTimeKind.Utc)
        };
    }

    private static string GenerateXsrfToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }
}
