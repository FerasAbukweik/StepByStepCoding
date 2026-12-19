using StepByStepCoding.Application.Options;

namespace StepByStepCoding.Security.Options;

public sealed class RefreshTokenCleanupOptions : IOption
{
    public static string SectionName => "RefreshTokenCleanup";

    public TimeSpan Interval { get; set; } = TimeSpan.FromHours(1);
}
