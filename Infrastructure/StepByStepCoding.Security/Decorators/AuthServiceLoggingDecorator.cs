using Microsoft.Extensions.Logging;
using StepByStepCoding.Application.Decorators.Services;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Auth;
using StepByStepCoding.Security.DTOs.Tokens;
using StepByStepCoding.Security.Services;

namespace StepByStepCoding.Security.Decorators;

public sealed class AuthServiceLoggingDecorator : LoggingDecorator, IAuthService
{
    private readonly IAuthService inner;

    public AuthServiceLoggingDecorator(
        IAuthService inner,
        ILogger<AuthServiceLoggingDecorator> logger) : base(logger)
    {
        this.inner = inner;
    }

    public Task SignupAsync(SignupDTO request, CancellationToken cancellationToken = default)
    {
        return LogOperation(
            $"{nameof(AuthService)}.{nameof(AuthService.SignupAsync)}",
            () => inner.SignupAsync(request, cancellationToken),
            cancellationToken: cancellationToken);
    }

    public Task<TokensDTO> LoginAsync(LoginDTO request, CancellationToken cancellationToken = default)
    {
        return LogOperation(
            $"{nameof(AuthService)}.{nameof(AuthService.LoginAsync)}",
            () => inner.LoginAsync(request, cancellationToken),
            cancellationToken: cancellationToken);
    }

    public Task<TokensDTO> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        return LogOperation(
            $"{nameof(AuthService)}.{nameof(AuthService.RefreshTokenAsync)}",
            () => inner.RefreshTokenAsync(refreshToken, cancellationToken),
            cancellationToken: cancellationToken);
    }

    public Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        return LogOperation(
            $"{nameof(AuthService)}.{nameof(AuthService.LogoutAsync)}",
            () => inner.LogoutAsync(cancellationToken),
            cancellationToken: cancellationToken);
    }
}
