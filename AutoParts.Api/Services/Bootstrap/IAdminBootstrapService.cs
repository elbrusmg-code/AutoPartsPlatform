namespace AutoParts.Api.Services.Bootstrap;

public interface IAdminBootstrapService
{
    Task BootstrapAsync(CancellationToken cancellationToken = default);
}
