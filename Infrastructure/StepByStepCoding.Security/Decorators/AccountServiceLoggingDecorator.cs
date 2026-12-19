using Microsoft.Extensions.Logging;
using StepByStepCoding.Application.Decorators.Services;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Account;
using StepByStepCoding.Security.Services;

namespace StepByStepCoding.Security.Decorators;

public sealed class AccountServiceLoggingDecorator : LoggingDecorator, IAccountService
{
    private readonly IAccountService inner;

    public AccountServiceLoggingDecorator(IAccountService inner, ILogger<AccountServiceLoggingDecorator> logger)
        : base(logger)
    {
        this.inner = inner;
    }

    public Task<UserDTO> Create(
        CreateAccountOptions newAccount,
        UserRole role,
        CancellationToken cancellationToken = default)
        => LogOperation($"{nameof(AccountService)}.{nameof(AccountService.Create)}",
            () => inner.Create(newAccount, role, cancellationToken), cancellationToken: cancellationToken);

    public Task ChangePassword(Guid userId, ChangePasswordDTO request, CancellationToken cancellationToken = default)
        => LogOperation($"{nameof(AccountService)}.{nameof(AccountService.ChangePassword)}",
            () => inner.ChangePassword(userId, request, cancellationToken), cancellationToken);
}
