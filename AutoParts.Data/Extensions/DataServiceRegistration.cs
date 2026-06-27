using AutoParts.Data.Common.Interfaces;
using AutoParts.Data.Common.Services;
using AutoParts.Data.Context;
using AutoParts.Data.Repositories.Implementations;
using AutoParts.Data.Repositories.Interfaces;
using AutoParts.Data.Seed;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UnitOfWorkImplementation = AutoParts.Data.UnitOfWork.Implementations.UnitOfWork;

namespace AutoParts.Data.Extensions;

public static class DataServiceRegistration
{
    public static IServiceCollection AddDataServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAuditUserProvider, SystemAuditUserProvider>();

        services.AddDbContext<AutoPartsDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWorkImplementation>();
        services.AddScoped<ICatalogRepository, CatalogRepository>();
        services.AddScoped<IListingRepository, ListingRepository>();
        services.AddScoped<ISellerRepository, SellerRepository>();
        services.AddScoped<IPartRequestRepository, PartRequestRepository>();
        services.AddScoped<IMessagingRepository, MessagingRepository>();
        services.AddScoped<IPromotionRepository, PromotionRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IIdentityRepository, IdentityRepository>();
        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddScoped<ILocalizationRepository, LocalizationRepository>();
        services.AddScoped<IDataSeeder, DataSeeder>();

        return services;
    }
}
