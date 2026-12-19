namespace StepByStepCoding.Security.DTOs.Tokens;

public sealed class TokensDTO
{
    public required TokenDTO AccessToken { get; init; }

    public required TokenDTO RefreshToken { get; init; }
}
