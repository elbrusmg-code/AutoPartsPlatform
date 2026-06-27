using AutoParts.Api.Common.Constants;

namespace AutoParts.Api.Middleware;

public class CorrelationIdMiddleware
{
    public const string HttpContextItemKey = "CorrelationId";

    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers.TryGetValue(ApiConstants.CorrelationIdHeader, out var headerValue) &&
            !string.IsNullOrWhiteSpace(headerValue)
                ? headerValue.ToString()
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
}
