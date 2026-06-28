using System.Globalization;
using System.Text;
using System.Threading.RateLimiting;
using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Models;
using AutoParts.Api.Common.Options;
using AutoParts.Api.Common.Services;
using AutoParts.Api.Common.Storage;
using AutoParts.Api.Services.Bootstrap;
using AutoParts.Api.Services.Realtime;
using AutoParts.Api.Services.Storage;
using AutoParts.Business.Common.Interfaces;
using AutoParts.Business.Common.Storage;
using AutoParts.Business.Features.Identity.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AutoParts.Api.Common.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiFoundation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(item => item.Value?.Errors.Count > 0)
                        .ToDictionary(
                            item => item.Key,
                            item => item.Value!.Errors
                                .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                                    ? "The input was not valid."
                                    : error.ErrorMessage)
                                .ToArray());

                    var response = new ApiValidationErrorResponse
                    {
                        TraceId = context.HttpContext.TraceIdentifier,
                        CorrelationId = context.HttpContext.Items["CorrelationId"]?.ToString(),
                        Errors = errors
                    };

                    return new BadRequestObjectResult(response);
                };
            });

        services.Configure<CorsOptions>(configuration.GetSection("Cors"));
        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        services.Configure<FileStorageOptions>(configuration.GetSection("FileStorage"));
        services.Configure<AdminBootstrapOptions>(configuration.GetSection("AdminBootstrap"));
        services.Configure<DemoSeedOptions>(configuration.GetSection("DemoSeed"));

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IImageOptimizationService, ImageOptimizationService>();
        services.AddScoped<IAdminBootstrapService, AdminBootstrapService>();
        services.AddScoped<IDemoSeedService, DemoSeedService>();
        services.AddScoped<IRealtimeMessagingNotifier, SignalRRealtimeMessagingNotifier>();
        services.AddScoped<IRealtimeNotificationNotifier, SignalRRealtimeNotificationNotifier>();

        var storageProvider = configuration["FileStorage:Provider"];
        if (string.Equals(storageProvider, "S3", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(storageProvider, "R2", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IFileStorageService, S3FileStorageService>();
        }
        else
        {
            services.AddScoped<IFileStorageService, LocalFileStorageService>();
        }

        AddJwtAuthentication(services, configuration);

        services.AddCors(options =>
        {
            options.AddPolicy(ApiConstants.DefaultCorsPolicy, policy =>
            {
                var corsOptions = configuration.GetSection("Cors").Get<CorsOptions>() ?? new CorsOptions();
                var allowedOrigins = corsOptions.AllowedOrigins
                    .Where(origin => !string.IsNullOrWhiteSpace(origin))
                    .Select(origin => origin.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray();

                if (allowedOrigins.Length == 0 && IsDevelopmentEnvironment())
                {
                    allowedOrigins =
                    [
                        "http://localhost:3000",
                        "http://localhost:5173",
                        "http://localhost:5174"
                    ];
                }

                if (allowedOrigins.Length > 0)
                    policy.WithOrigins(allowedOrigins);

                policy.AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        services.AddOpenApi();
        services.AddSignalR();

        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
        });

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                var partitionKey = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey,
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 100,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                    });
            });
        });

        services.AddHealthChecks();

        services.Configure<RequestLocalizationOptions>(options =>
        {
            var supportedCultures = new[]
            {
                new CultureInfo("az"),
                new CultureInfo("az-AZ"),
                new CultureInfo("en"),
                new CultureInfo("en-US"),
                new CultureInfo("ru"),
                new CultureInfo("ru-RU")
            };

            options.DefaultRequestCulture = new RequestCulture("az-AZ");
            options.SupportedCultures = supportedCultures;
            options.SupportedUICultures = supportedCultures;
            options.RequestCultureProviders =
            [
                new QueryStringRequestCultureProvider(),
                new CookieRequestCultureProvider(),
                new AcceptLanguageHeaderRequestCultureProvider()
            ];
        });

        return services;
    }

    private static void AddJwtAuthentication(IServiceCollection services, IConfiguration configuration)
    {
        var jwtOptions = configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey ?? string.Empty));

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = signingKey,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) &&
                            path.StartsWithSegments("/hubs/messaging"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthorizationPolicies.AdminOnly, policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.RequireRole("Admin", "SuperAdmin");
            });
        });
    }

    private static bool IsDevelopmentEnvironment()
    {
        return string.Equals(
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
            Environments.Development,
            StringComparison.OrdinalIgnoreCase);
    }
}
