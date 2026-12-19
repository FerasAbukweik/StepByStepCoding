using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StepByStepCoding.Security.Contracts.Repositories;
using StepByStepCoding.Security.Options;

namespace StepByStepCoding.Security.BackgroundServices;

public sealed class ExpiredRefreshTokensCleanupService(
    IServiceScopeFactory scopeFactory,
    IOptions<RefreshTokenCleanupOptions> options,
    ILogger<ExpiredRefreshTokensCleanupService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await RemoveExpiredTokens(stoppingToken);
                await Task.Delay(options.Value.Interval, stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal host shutdown.
        }
    }

    private async Task RemoveExpiredTokens(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var repository = scope.ServiceProvider.GetRequiredService<IRefreshTokenRepository>();
            var deleted = await repository.DeleteExpired(cancellationToken);

            logger.LogInformation("Removed {Count} expired refresh tokens.", deleted);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(exception, "Expired refresh-token cleanup failed. It will retry on the next run.");
        }
    }
}
