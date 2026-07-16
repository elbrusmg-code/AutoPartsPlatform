using System.Globalization;
using System.Text;
using System.Threading.RateLimiting;
using AutoParts.Api.Common.Auth;
using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Health;
using AutoParts.Api.Common.Models;
using AutoParts.Api.Common.Options;
using AutoParts.Api.Common.Services;
using AutoParts.Api.Common.Storage;
using AutoParts.Api.Services.Bootstrap;
using AutoParts.Api.Services.Promotions;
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
        services.Configure<AuthCookieOptions>(configuration.GetSection("AuthCookies"));
        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        services.Configure<FileStorageOptions>(configuration.GetSection("FileStorage"));
        services.Configure<AdminBootstrapOptions>(configuration.GetSection("AdminBootstrap"));
        services.Configure<DemoSeedOptions>(configuration.GetSection("DemoSeed"));
        services.Configure<QaSellerSeedOptions>(configuration.GetSection("QaSellerSeed"));
        services.Configure<SeedOptions>(configuration.GetSection("SeedOptions"));

        services.AddHttpContextAccessor();
        services.AddScoped<AuthCookieService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IImageOptimizationService, ImageOptimizationService>();
        services.AddScoped<IAdminBootstrapService, AdminBootstrapService>();
        services.AddScoped<IDemoSeedService, DemoSeedService>();
        services.AddScoped<IQaSellerSeedService, QaSellerSeedService>();
        services.AddScoped<IDevelopmentDataResetService, DevelopmentDataResetService>();
        services.AddScoped<IRealtimeMessagingNotifier, SignalRRealtimeMessagingNotifier>();
        services.AddScoped<IRealtimeNotificationNotifier, SignalRRealtimeNotificationNotifier>();
        services.AddHostedService<PromotionExpiryHostedService>();
        services.AddHostedService<AutoBumpHostedService>();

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

                if (allowedOrigins.Any(origin => origin == "*"))
                    throw new InvalidOperationException("Wildcard CORS origins cannot be used with credentials.");

                if (allowedOrigins.Length > 0)
                    policy.WithOrigins(allowedOrigins);

                policy
                    .WithHeaders(
                        "Accept",
                        "Accept-Language",
                        "Content-Type",
                        "Authorization",
                        "X-Language",
                        "X-XSRF-TOKEN",
                        "Idempotency-Key",
                        "X-Correlation-ID",
                        "X-Requested-With",
                        "X-SignalR-User-Agent")
                    .AllowAnyMethod()
                    .AllowCredentials();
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
            options.OnRejected = async (context, cancellationToken) =>
            {
                var httpContext = context.HttpContext;
                var correlationId = httpContext.Items["CorrelationId"]?.ToString();

                httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await httpContext.Response.WriteAsJsonAsync(
                    new ApiErrorResponse
                    {
                        Message = "Too many requests. Please try again later.",
                        ErrorCode = "rate_limit_exceeded",
                        TraceId = httpContext.TraceIdentifier,
                        CorrelationId = correlationId
                    },
                    cancellationToken);
            };

            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                var category = GetRateLimitCategory(context.Request);
                var partitionKey = $"{category}:{context.Connection.RemoteIpAddress?.ToString() ?? "unknown"}";
                var limiterOptions = GetRateLimiterOptions(category);

                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey,
                    _ => limiterOptions);
            });
        });

        services.AddHealthChecks()
            .AddCheck<DatabaseHealthCheck>("database");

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
                new CustomRequestCultureProvider(context =>
                {
                    var language = context.Request.Headers["X-Language"].FirstOrDefault();
                    if (IsSupportedLanguage(language))
                        return Task.FromResult<ProviderCultureResult?>(new ProviderCultureResult(language!));

                    return Task.FromResult<ProviderCultureResult?>(null);
                }),
                new CookieRequestCultureProvider(),
                new AcceptLanguageHeaderRequestCultureProvider()
            ];
        });

        return services;
    }

    private static void AddJwtAuthentication(IServiceCollection services, IConfiguration configuration)
    {
        var jwtOptions = configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
        var authCookieOptions = configuration.GetSection("AuthCookies").Get<AuthCookieOptions>() ?? new AuthCookieOptions();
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
                        var authorizationHeader = context.Request.Headers.Authorization.ToString();
                        if (!string.IsNullOrWhiteSpace(authorizationHeader))
                            return Task.CompletedTask;

                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) &&
                            path.StartsWithSegments("/hubs/messaging"))
                        {
                            context.Token = accessToken;
                            return Task.CompletedTask;
                        }

                        if (context.Request.Cookies.TryGetValue(
                                authCookieOptions.AccessTokenCookieName,
                                out var cookieToken) &&
                            !string.IsNullOrWhiteSpace(cookieToken))
                        {
                            context.Token = cookieToken;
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

    private static bool IsSupportedLanguage(string? value)
    {
        return value is not null &&
            (string.Equals(value, "az", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(value, "az-AZ", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(value, "en", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(value, "en-US", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(value, "ru", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(value, "ru-RU", StringComparison.OrdinalIgnoreCase));
    }

    private static string GetRateLimitCategory(HttpRequest request)
    {
        var path = request.Path;
        var method = request.Method;

        if (path.StartsWithSegments("/api/auth/login") ||
            path.StartsWithSegments("/api/auth/register") ||
            path.StartsWithSegments("/api/auth/refresh"))
        {
            return "auth";
        }

        if (path.StartsWithSegments("/api/uploads") ||
            path.StartsWithSegments("/api/admin/uploads"))
        {
            return "upload";
        }

        if (path.StartsWithSegments("/hubs/messaging/negotiate") ||
            path.StartsWithSegments("/api/messaging/messages") ||
            path.StartsWithSegments("/api/messaging/conversations/listing"))
        {
            return "messaging";
        }

        if (path.StartsWithSegments("/api/admin") &&
            !HttpMethods.IsGet(method) &&
            !HttpMethods.IsHead(method) &&
            !HttpMethods.IsOptions(method))
        {
            return "admin";
        }

        if ((path.StartsWithSegments("/api/part-requests") ||
             path.StartsWithSegments("/api/seller-offers") ||
             path.StartsWithSegments("/api/payments/transactions") ||
             path.StartsWithSegments("/api/monetization")) &&
            !HttpMethods.IsGet(method) &&
            !HttpMethods.IsHead(method) &&
            !HttpMethods.IsOptions(method))
        {
            return "write";
        }

        return "default";
    }

    private static FixedWindowRateLimiterOptions GetRateLimiterOptions(string category)
    {
        var permitLimit = category switch
        {
            "auth" => 10,
            "upload" => 20,
            "messaging" => 60,
            "admin" => 60,
            "write" => 80,
            _ => 300
        };

        return new FixedWindowRateLimiterOptions
        {
            PermitLimit = permitLimit,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst
        };
    }
}
