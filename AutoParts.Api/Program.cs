using AutoParts.Api.Common.Extensions;
using AutoParts.Api.Hubs;
using AutoParts.Api.Services.Bootstrap;
using AutoParts.Business.DependencyInjection;
using AutoParts.Business.Features.PlatformSettings.Interfaces;
using AutoParts.Data.Extensions;
using AutoParts.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDataServices(builder.Configuration);
builder.Services.AddBusinessServices();
builder.Services.AddApiFoundation(builder.Configuration);

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var platformSettings = scope.ServiceProvider.GetRequiredService<IPlatformSettingsService>();
    await platformSettings.EnsureDefaultsAsync();
}

// Master/catalog seed: idempotent foundation data only (languages, currencies,
// cities, vehicle catalog, part catalog, lookup types). It never creates
// users, sellers, listings, or other marketplace data, so it is safe to run in
// any environment when explicitly enabled via SeedDataOnStartup=true.
// Demo marketplace data is separate (DemoSeedService) and stays
// Development-only + opt-in via SeedOptions:EnableDemoSeed.
if (app.Configuration.GetValue<bool>("SeedDataOnStartup"))
{
    using var scope = app.Services.CreateScope();

    var seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();

    await seeder.SeedAsync();
}

await using (var scope = app.Services.CreateAsyncScope())
{
    var adminBootstrap = scope.ServiceProvider.GetRequiredService<IAdminBootstrapService>();
    await adminBootstrap.BootstrapAsync();
}

await using (var scope = app.Services.CreateAsyncScope())
{
    var developmentDataReset = scope.ServiceProvider.GetRequiredService<IDevelopmentDataResetService>();
    await developmentDataReset.ResetUserGeneratedDataAsync();
}

await using (var scope = app.Services.CreateAsyncScope())
{
    var demoSeed = scope.ServiceProvider.GetRequiredService<IDemoSeedService>();
    await demoSeed.SeedAsync();
}

await using (var scope = app.Services.CreateAsyncScope())
{
    var qaSellerSeed = scope.ServiceProvider.GetRequiredService<IQaSellerSeedService>();
    await qaSellerSeed.SeedAsync();
}

app.UseApiFoundation();

app.MapHub<MessagingHub>("/hubs/messaging");
app.MapControllers();

app.Run();
