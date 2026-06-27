using AutoParts.Business.Common.Interfaces;
using AutoParts.Business.Common.Models;
using Microsoft.Extensions.DependencyInjection;

namespace AutoParts.Business.DependencyInjection;

public static class BusinessServiceRegistration
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddSingleton<IDateTimeService, DateTimeService>();

        return services;
    }
}
