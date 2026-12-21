using Microsoft.Extensions.Logging;
using StepByStepCoding.Application.Decorators.Services;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Tokens;
using StepByStepCoding.Security.Services;

namespace StepByStepCoding.Security.Decorators;

public sealed class TokensServiceLoggingDecorator : LoggingDecorator, ITokensService
{
    private readonly ITokensService inner;

    public TokensServiceLoggingDecorator(
        ITokensService inner,
        ILogger<TokensServiceLoggingDecorator> logger) : base(logger)
    {
        this.inner = inner;
    }

    public Task<TokensDTO> GenerateAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return LogOperation(
            $"{nameof(TokensService)}.{nameof(TokensService.GenerateAsync)}",
            () => inner.GenerateAsync(userId, cancellationToken),
            cancellationToken: cancellationToken);
    }

    public Task<TokensDTO> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        return LogOperation(
            $"{nameof(TokensService)}.{nameof(TokensService.RefreshAsync)}",
            () => inner.RefreshAsync(refreshToken, cancellationToken),
            cancellationToken: cancellationToken);
    }

    public Task RevokeAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        return LogOperation(
            $"{nameof(TokensService)}.{nameof(TokensService.RevokeAsync)}",
            () => inner.RevokeAsync(refreshToken, cancellationToken),
            cancellationToken: cancellationToken);
    }
}
