using StepByStepCoding.Application.Enums;
using StepByStepCoding.Security.DTOs.Account;

namespace StepByStepCoding.Security.Contracts.Services;

public interface IAccountService
{
    Task<UserDTO> Create(
        CreateAccountOptions newAccount,
        UserRole role,
        CancellationToken cancellationToken = default);

    Task ChangePassword(Guid userId, ChangePasswordDTO request, CancellationToken cancellationToken = default);
}
