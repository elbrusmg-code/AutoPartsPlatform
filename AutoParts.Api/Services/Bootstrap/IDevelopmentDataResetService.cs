namespace AutoParts.Api.Services.Bootstrap;

public interface IDevelopmentDataResetService
{
    Task ResetUserGeneratedDataAsync(CancellationToken cancellationToken = default);
}
