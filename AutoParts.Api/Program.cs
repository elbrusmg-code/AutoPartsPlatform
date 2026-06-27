using AutoParts.Api.Common.Extensions;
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

app.UseApiFoundation();

app.MapControllers();

app.Run();
