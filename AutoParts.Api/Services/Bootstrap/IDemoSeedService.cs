namespace AutoParts.Api.Services.Bootstrap;

public interface IDemoSeedService
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}
