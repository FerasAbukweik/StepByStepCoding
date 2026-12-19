using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace StepByStepCoding.Application.Decorators.Services;

public abstract class LoggingDecorator
{
    private readonly ILogger logger;

    protected LoggingDecorator(ILogger logger)
    {
        this.logger = logger;
    }

    protected Task LogOperation(string operation, Func<Task> execute, CancellationToken cancellationToken)
        => LogOperation(operation, async () =>
        {
            await execute();
            return true;
        }, cancellationToken: cancellationToken);

    protected async Task<T> LogOperation<T>(
        string operation,
        Func<Task<T>> execute,
        CancellationToken cancellationToken = default)
    {
        var started = Stopwatch.GetTimestamp();
        logger.LogDebug("{Operation} started.", operation);

        try
        {
            var result = await execute();

            // Log metadata only: request DTOs and results can contain passwords or tokens.
            logger.LogInformation("{Operation} completed in {ElapsedMilliseconds} ms.",
                operation, Stopwatch.GetElapsedTime(started).TotalMilliseconds);

            return result;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            logger.LogDebug("{Operation} cancelled after {ElapsedMilliseconds} ms.",
                operation, Stopwatch.GetElapsedTime(started).TotalMilliseconds);

            throw;
        }
        catch (Exception exception)
        {
            logger.LogError("{Operation} failed with {ExceptionType} after {ElapsedMilliseconds} ms.",
                operation, exception.GetType().Name, Stopwatch.GetElapsedTime(started).TotalMilliseconds);

            throw;
        }
    }
}
