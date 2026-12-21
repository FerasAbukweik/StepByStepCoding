using StepByStepCoding.Security.DTOs.Tokens;

namespace StepByStepCoding.Security.Contracts.Services;

public interface ICookieService
{
    void RegisterTokens(TokensDTO tokens);

    string? GetAccessToken();

    string? GetRefreshToken();

    void RemoveTokens();
}
