namespace AutoParts.Api.Services.Bootstrap;

public interface IQaSellerSeedService
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}
