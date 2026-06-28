using AutoParts.Api.Common.Constants;

namespace AutoParts.Api.Middleware;

public class CorrelationIdMiddleware
{
    public const string HttpContextItemKey = "CorrelationId";
    private const int MaxCorrelationIdLength = 128;

    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = TryGetSafeIncomingCorrelationId(context, out var incomingCorrelationId)
            ? incomingCorrelationId
            : Guid.NewGuid().ToString("N");

        context.Items[HttpContextItemKey] = correlationId;

        context.Response.OnStarting(() =>
        {
            if (!context.Response.Headers.ContainsKey(ApiConstants.CorrelationIdHeader))
                context.Response.Headers[ApiConstants.CorrelationIdHeader] = correlationId;

            return Task.CompletedTask;
        });

        await _next(context);
    }

    private static bool TryGetSafeIncomingCorrelationId(
        HttpContext context,
        out string correlationId)
    {
        correlationId = string.Empty;

        if (!context.Request.Headers.TryGetValue(ApiConstants.CorrelationIdHeader, out var headerValue))
            return false;

        var candidate = headerValue.ToString().Trim();
        if (string.IsNullOrWhiteSpace(candidate) ||
            candidate.Length > MaxCorrelationIdLength ||
            candidate.Any(char.IsControl))
        {
            return false;
        }

        correlationId = candidate;
        return true;
    }
}
