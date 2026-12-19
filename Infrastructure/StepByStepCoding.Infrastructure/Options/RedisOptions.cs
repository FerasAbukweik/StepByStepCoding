using StepByStepCoding.Application.Options;

namespace StepByStepCoding.Infrastructure.Options;

public sealed class RedisOptions : IOption
{
    public static string SectionName => "Redis";

    public TimeSpan DefaultAbsoluteExpiration { get; set; } = TimeSpan.FromHours(12);

    public TimeSpan DefaultSlidingExpiration { get; set; } = TimeSpan.FromHours(2);

    public string KeyPrefix { get; set; } = "StepByStepCoding:";
}
