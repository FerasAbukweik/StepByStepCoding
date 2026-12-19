using StepByStepCoding.Application.Contracts.Services.Infrastructure;

namespace StepByStepCoding.Application.Utilities;

public interface IInvalidateCache
{
    IEnumerable<string> Groups { get; }

    async Task InvalidateAsync(IRedisService redis)
    {
        foreach (var group in Groups)
            await redis.RemoveByPrefix($"{group}:");
    }
}
