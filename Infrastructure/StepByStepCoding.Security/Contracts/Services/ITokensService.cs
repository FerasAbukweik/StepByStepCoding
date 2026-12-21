using StepByStepCoding.Security.DTOs.Tokens;

namespace StepByStepCoding.Security.Contracts.Services;

public interface ITokensService
{
    Task<TokensDTO> GenerateAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<TokensDTO> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default);

    Task RevokeAsync(string refreshToken, CancellationToken cancellationToken = default);
}
