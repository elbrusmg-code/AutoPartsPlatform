using AutoParts.Api.Common.Extensions;
using AutoParts.Api.Hubs;
using AutoParts.Api.Services.Bootstrap;
using AutoParts.Business.DependencyInjection;
using AutoParts.Data.Extensions;
using AutoParts.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDataServices(builder.Configuration);
builder.Services.AddBusinessServices();
builder.Services.AddApiFoundation(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment() &&
    app.Configuration.GetValue<bool>("SeedDataOnStartup"))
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
    var demoSeed = scope.ServiceProvider.GetRequiredService<IDemoSeedService>();
    await demoSeed.SeedAsync();
}

app.UseApiFoundation();

app.MapHub<MessagingHub>("/hubs/messaging");
app.MapControllers();

app.Run();
