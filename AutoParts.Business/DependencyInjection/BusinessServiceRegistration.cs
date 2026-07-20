using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Interfaces;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Admin.Interfaces;
using AutoParts.Business.Features.Admin.Services;
using AutoParts.Business.Features.Reports.Interfaces;
using AutoParts.Business.Features.Reports.Services;
using AutoParts.Business.Features.Catalog.Admin.Interfaces;
using AutoParts.Business.Features.Catalog.Admin.Services;
using AutoParts.Business.Features.Catalog.Interfaces;
using AutoParts.Business.Features.Catalog.Services;
using AutoParts.Business.Features.Identity.Interfaces;
using AutoParts.Business.Features.Identity.Services;
using AutoParts.Business.Features.Localization.Interfaces;
using AutoParts.Business.Features.Localization.Services;
using AutoParts.Business.Features.Listings.Interfaces;
using AutoParts.Business.Features.Listings.Services;
using AutoParts.Business.Features.Messaging.Interfaces;
using AutoParts.Business.Features.Messaging.Services;
using AutoParts.Business.Features.Monetization.Interfaces;
using AutoParts.Business.Features.Monetization.Services;
using AutoParts.Business.Features.Notifications.Interfaces;
using AutoParts.Business.Features.Notifications.Services;
using AutoParts.Business.Features.PartRequests.Interfaces;
using AutoParts.Business.Features.PartRequests.Services;
using AutoParts.Business.Features.PartCodes;
using AutoParts.Business.Features.PlatformSettings.Interfaces;
using AutoParts.Business.Features.PlatformSettings.Services;
using AutoParts.Business.Features.Sellers.Interfaces;
using AutoParts.Business.Features.Sellers.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AutoParts.Business.DependencyInjection;

public static class BusinessServiceRegistration
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddSingleton<IDateTimeService, DateTimeService>();
        services.AddSingleton<IBusinessLocalizer, BusinessLocalizer>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IAdminCatalogService, AdminCatalogService>();
        services.AddScoped<IAdminVehicleCatalogService, AdminVehicleCatalogService>();
        services.AddScoped<ListingSlugService>();
        services.AddScoped<IListingService, ListingService>();
        services.AddScoped<SellerSlugService>();
        services.AddScoped<ISellerService, SellerService>();
        services.AddScoped<IPartRequestService, PartRequestService>();
        services.AddScoped<IPartCodeService, PartCodeService>();
        services.AddScoped<IMessagingService, MessagingService>();
        services.AddScoped<IMonetizationService, MonetizationService>();
        services.AddScoped<IAutoBumpService, AutoBumpService>();
        services.AddScoped<ISellerPackageService, SellerPackageService>();
        services.AddScoped<IPromotionShopService, PromotionShopService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<ILocalizationService, LocalizationService>();
        services.AddScoped<IPlatformSettingsService, PlatformSettingsService>();

        return services;
    }
}
