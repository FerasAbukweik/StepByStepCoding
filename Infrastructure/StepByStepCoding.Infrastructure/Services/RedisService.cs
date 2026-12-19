using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using StepByStepCoding.Application.Contracts.Services.Infrastructure;
using StepByStepCoding.Infrastructure.Options;

namespace StepByStepCoding.Infrastructure.Services;

public sealed class RedisService(
    IDistributedCache cache,
    IConnectionMultiplexer connection,
    IOptions<RedisOptions> settings,
    ILogger<RedisService> logger) : IRedisService
{
    private readonly RedisOptions options = settings.Value;

    public async Task Set<T>(
        string key,
        T value,
        TimeSpan? absoluteExpiration = null,
        TimeSpan? slidingExpiration = null,
        CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();
        var absolute = absoluteExpiration ?? options.DefaultAbsoluteExpiration;
        var sliding = slidingExpiration ?? options.DefaultSlidingExpiration;

        if (string.IsNullOrWhiteSpace(key))
            errors.Add("A cache key is required.");

        if (absolute <= TimeSpan.Zero)
            errors.Add("Absolute expiration must be positive.");

        if (sliding <= TimeSpan.Zero)
            errors.Add("Sliding expiration must be positive.");

        if (errors.Count > 0)
            throw new ArgumentException(string.Join(" ", errors));

        try
        {
            await cache.SetAsync(key, JsonSerializer.SerializeToUtf8Bytes(value), new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = absolute,
                SlidingExpiration = sliding
            }, cancellationToken);
        }
        catch (Exception error) when (IsRedisFailure(error))
        {
            LogFailure(nameof(Set), error);
        }
    }

    public async Task<T?> Get<T>(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        try
        {
            var value = await cache.GetAsync(key, cancellationToken);

            return value is null ? default : JsonSerializer.Deserialize<T>(value);
        }
        catch (Exception error) when (error is JsonException || IsRedisFailure(error))
        {
            LogFailure(nameof(Get), error);
            return default;
        }
    }

    public async Task RemoveByPrefix(string prefix, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prefix);

        try
        {
            await DeleteMatchingKeys(prefix, cancellationToken);
        }
        catch (Exception error) when (IsRedisFailure(error))
        {
            // A Redis outage must not suppress notifications for an already committed write.
            LogFailure(nameof(RemoveByPrefix), error);
        }
    }

    // KeysAsync can wrap a failed SCAN in an AggregateException.
    private static bool IsRedisFailure(Exception error)
        => error is RedisException or RedisTimeoutException ||
           error is AggregateException { InnerExceptions.Count: > 0 } batch &&
           batch.InnerExceptions.All(IsRedisFailure);

    private void LogFailure(string method, Exception error)
    {
        logger.LogWarning("{Service}.{Method} Cache unavailable ({ExceptionType})",
            nameof(RedisService), method, error.GetType().Name);
    }

    private async Task DeleteMatchingKeys(string prefix, CancellationToken cancellationToken)
    {
        var database = connection.GetDatabase();
        var pattern = EscapePattern(options.KeyPrefix + prefix) + "*";

        foreach (var endpoint in connection.GetEndPoints())
        {
            cancellationToken.ThrowIfCancellationRequested();
            var server = connection.GetServer(endpoint);

            if (server.IsReplica)
                continue;

            // Scan primaries in pages; never load the entire keyspace into memory.
            var batch = new List<RedisKey>(256);

            await foreach (var key in server.KeysAsync(database.Database, pattern, pageSize: 256)
                .WithCancellation(cancellationToken))
            {
                batch.Add(key);

                if (batch.Count == 256)
                {
                    await DeleteBatch(database, batch, cancellationToken);
                    batch.Clear();
                }
            }

            if (batch.Count > 0)
                await DeleteBatch(database, batch, cancellationToken);
        }
    }

    private static Task DeleteBatch(IDatabase database, List<RedisKey> keys, CancellationToken cancellationToken)
    {
        // Individual deletes also work when keys belong to different Redis Cluster slots.
        cancellationToken.ThrowIfCancellationRequested();
        return Task.WhenAll(keys.Select(key => database.KeyDeleteAsync(key)));
    }

    private static string EscapePattern(string value)
    {
        return value.Replace("\\", "\\\\").Replace("*", "\\*").Replace("?", "\\?")
            .Replace("[", "\\[").Replace("]", "\\]");
    }
}
