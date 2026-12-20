using FluentValidation;
using Microsoft.AspNetCore.Identity;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Security.Contracts.Repositories;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Account;
using StepByStepCoding.Security.DTOs.Users;
using StepByStepCoding.Security.Entities;
using StepByStepCoding.Security.ExtensionMethods;

namespace StepByStepCoding.Security.Services;

public sealed class AccountService(
    UserManager<ApplicationUser> users,
    IUsersRepository repository) : IAccountService
{
    public async Task<UserDTO> Create(
        CreateAccountOptions newAccount,
        UserRole role,
        CancellationToken cancellationToken = default)
    {
        var email = newAccount.Email.Trim();
        var studentId = newAccount.StudentId.Trim();

        await ThrowIfUsed(
            new CheckUsedOptions(
            users.NormalizeEmail(email) ?? email,
            users.NormalizeName(studentId) ?? studentId),
            cancellationToken);

        var newUser = new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            FullName = newAccount.FullName.Trim(),
            Email = email,
            UserName = studentId
        };

        var createAccountResult = await users.CreateAsync(newUser, newAccount.Password);
        if (!createAccountResult.Succeeded)
            throw new ValidationException(createAccountResult.ErrorsMessage());

        var roleName = role.ToString();
        var addToRoleResult = await users.AddToRoleAsync(newUser, roleName);
        if (!addToRoleResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Could not assign a role to the new account.",
                new Exception(addToRoleResult.ErrorsMessage()));
        }

        return new UserDTO
        {
            Id = newUser.Id,
            FullName = newUser.FullName,
            Email = email,
            StudentId = studentId,
            Role = roleName
        };
    }

    public async Task ChangePassword(Guid userId, ChangePasswordDTO request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await users.FindByIdAsync(userId.ToString())
                   ?? throw new UnauthenticatedException("This account is no longer available.");

        var result = await users.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

        if (!result.Succeeded)
            throw new ValidationException(result.ErrorsMessage());
    }

    private async Task ThrowIfUsed(CheckUsedOptions options, CancellationToken cancellationToken)
    {
        var errorMessage = await GenerateUsedError(options, cancellationToken);

        if (!string.IsNullOrWhiteSpace(errorMessage))
            throw new ConflictException(errorMessage);
    }

    private async Task<string> GenerateUsedError(CheckUsedOptions options, CancellationToken cancellationToken)
    {
        var used = await repository.GetUsedFieldsAsync(options, cancellationToken);
        var errors = new List<string>();

        if (used.EmailUsed) errors.Add("Email");
        if (used.StudentIdUsed) errors.Add("Student ID");

        return errors.Count switch
        {
            0 => "",
            1 => $"{errors[0]} is used",
            _ => $"{string.Join(", ", errors)} are used"
        };
    }
}
