namespace StepByStepCoding.Security.DTOs.Tokens;

public sealed class TokenDTO
{
    public required string Value { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
}
