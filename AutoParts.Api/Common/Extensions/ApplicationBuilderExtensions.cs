using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Storage;
using AutoParts.Api.Middleware;
using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

namespace AutoParts.Api.Common.Extensions;

public static class ApplicationBuilderExtensions
{
    public static WebApplication UseApiFoundation(this WebApplication app)
    {
        app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseMiddleware<RequestLoggingMiddleware>();
        app.UseMiddleware<SecurityHeadersMiddleware>();

        app.UseResponseCompression();

        var localizationOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;
        app.UseRequestLocalization(localizationOptions);

        app.UseHttpsRedirection();
        app.UseLocalUploadFiles();
        app.UseRouting();
        app.UseCors(ApiConstants.DefaultCorsPolicy);
        app.UseMiddleware<CsrfProtectionMiddleware>();
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference("/scalar/v1", options =>
            {
                options.OpenApiRoutePattern = "/openapi/v1.json";
            });
        }

        app.MapHealthChecks("/health");

        return app;
    }

    private static void UseLocalUploadFiles(this WebApplication app)
    {
        var options = app.Services.GetRequiredService<IOptions<FileStorageOptions>>().Value;
        var configuredRoot = string.IsNullOrWhiteSpace(options.RootPath)
            ? "uploads"
            : options.RootPath.Trim().TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        var contentRoot = Path.GetFullPath(app.Environment.ContentRootPath);
        var uploadsPath = Path.GetFullPath(Path.Combine(contentRoot, configuredRoot));

        if (!uploadsPath.StartsWith(contentRoot, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Configured upload root path is outside the content root.");

        Directory.CreateDirectory(uploadsPath);

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(uploadsPath),
            RequestPath = string.IsNullOrWhiteSpace(options.PublicBasePath)
                ? "/uploads"
                : options.PublicBasePath.TrimEnd('/')
        });
    }
}
