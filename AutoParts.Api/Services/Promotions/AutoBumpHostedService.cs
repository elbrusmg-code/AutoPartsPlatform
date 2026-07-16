using AutoParts.Business.Features.Monetization.Interfaces;

namespace AutoParts.Api.Services.Promotions;

public sealed class AutoBumpHostedService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(10);
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AutoBumpHostedService> _logger;
    public AutoBumpHostedService(IServiceScopeFactory scopeFactory, ILogger<AutoBumpHostedService> logger) { _scopeFactory=scopeFactory; _logger=logger; }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RunAsync(stoppingToken);
        using var timer = new PeriodicTimer(Interval);
        while (await timer.WaitForNextTickAsync(stoppingToken)) await RunAsync(stoppingToken);
    }
    private async Task RunAsync(CancellationToken ct)
    {
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var result = await scope.ServiceProvider.GetRequiredService<IAutoBumpService>().RunDueAsync(ct);
            _logger.LogInformation("Auto bump run {WorkerRunId}: claimed {Claimed}, succeeded {Succeeded}, skipped {Skipped}, failed {Failed}", result.WorkerRunId, result.ClaimedCount, result.SucceededCount, result.SkippedCount, result.FailedCount);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        catch (Exception ex) { _logger.LogError(ex, "Auto bump worker run failed."); }
    }
}
