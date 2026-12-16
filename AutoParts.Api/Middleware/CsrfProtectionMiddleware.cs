using AutoParts.Api.Common.Auth;

namespace AutoParts.Api.Middleware;

public class CsrfProtectionMiddleware
{
    private readonly RequestDelegate _next;

    public CsrfProtectionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, AuthCookieService authCookies)
    {
        if (!RequiresValidation(context, authCookies))
        {
            await _next(context);
            return;
        }

        var cookieToken = context.Request.Cookies[authCookies.XsrfCookieName];
        var headerToken = context.Request.Headers[authCookies.XsrfHeaderName].FirstOrDefault();

        if (string.IsNullOrWhiteSpace(cookieToken) ||
            string.IsNullOrWhiteSpace(headerToken) ||
            !string.Equals(cookieToken, headerToken, StringComparison.Ordinal))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new
            {
                message = "Invalid CSRF token.",
                errorCode = "csrf_token_invalid",
                traceId = context.TraceIdentifier
            });
            return;
        }

        await _next(context);
    }

    private static bool RequiresValidation(HttpContext context, AuthCookieService authCookies)
    {
        var method = context.Request.Method;
        if (HttpMethods.IsGet(method) ||
            HttpMethods.IsHead(method) ||
            HttpMethods.IsOptions(method))
        {
            return false;
        }

        var path = context.Request.Path;
        if (path.StartsWithSegments("/api/auth/login") ||
            path.StartsWithSegments("/api/auth/register") ||
            path.StartsWithSegments("/api/auth/csrf") ||
            path.StartsWithSegments("/hubs/messaging"))
        {
            return false;
        }

        return context.Request.Cookies.ContainsKey(authCookies.AccessTokenCookieName) ||
            context.Request.Cookies.ContainsKey(authCookies.RefreshTokenCookieName);
    }
}
