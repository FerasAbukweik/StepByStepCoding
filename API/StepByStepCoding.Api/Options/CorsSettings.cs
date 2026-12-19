using StepByStepCoding.Application.Options;

namespace StepByStepCoding.Options;

public sealed class CorsSettings : IOption
{
    public static string SectionName => "Cors";

    public string[] AllowedOrigins { get; set; } = [];
}
