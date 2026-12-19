using StepByStepCoding.Security.DTOs.Tokens;

namespace StepByStepCoding.Contracts;

public interface ICookieService
{
    void RegisterTokens(TokensDTO tokens);

    string? GetAccessToken();

    string? GetRefreshToken();

    void RemoveTokens();
}
