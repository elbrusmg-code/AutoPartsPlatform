using AutoParts.Business.Features.Monetization.Interfaces;

namespace AutoParts.Api.Services.Promotions;

public sealed class PromotionExpiryHostedService : BackgroundService
{
    private static readonly TimeSpan InitialDelay = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PromotionExpiryHostedService> _logger;

    public PromotionExpiryHostedService(
        IServiceScopeFactory scopeFactory,
        ILogger<PromotionExpiryHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(InitialDelay, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        using var timer = new PeriodicTimer(Interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            await MarkExpiredPromotionsAsync(stoppingToken);

            try
            {
                await timer.WaitForNextTickAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task MarkExpiredPromotionsAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var monetizationService = scope.ServiceProvider.GetRequiredService<IMonetizationService>();
            var result = await monetizationService.MarkExpiredPromotionsAsync(cancellationToken);

            if (result.Succeeded && result.Data > 0)
                _logger.LogInformation("Marked {Count} listing promotions as expired.", result.Data);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Promotion expiry job failed.");
        }
    }
}
