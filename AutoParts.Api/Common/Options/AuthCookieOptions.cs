using Microsoft.AspNetCore.Http;

namespace AutoParts.Api.Common.Options;

public class AuthCookieOptions
{
    public string AccessTokenCookieName { get; set; } = "autoparts_access_token";
    public string RefreshTokenCookieName { get; set; } = "autoparts_refresh_token";
    public string XsrfCookieName { get; set; } = "XSRF-TOKEN";
    public string XsrfHeaderName { get; set; } = "X-XSRF-TOKEN";
    public int AccessTokenMinutes { get; set; } = 30;
    public int RefreshTokenDays { get; set; } = 7;
    public string SameSite { get; set; } = "Lax";
    public bool Secure { get; set; }
    public bool HttpOnly { get; set; } = true;

    public SameSiteMode SameSiteMode => SameSite.Trim().ToLowerInvariant() switch
    {
        "strict" => SameSiteMode.Strict,
        "none" => SameSiteMode.None,
        _ => SameSiteMode.Lax
    };
}
