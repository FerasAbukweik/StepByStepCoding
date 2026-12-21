using StepByStepCoding.Security.DTOs.Auth;
using StepByStepCoding.Security.DTOs.Tokens;

namespace StepByStepCoding.Security.Contracts.Services;

public interface IAuthService
{
    Task SignupAsync(SignupDTO request, CancellationToken cancellationToken = default);

    Task<TokensDTO> LoginAsync(LoginDTO request, CancellationToken cancellationToken = default);

    Task<TokensDTO> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);

    Task LogoutAsync(CancellationToken cancellationToken = default);
}
