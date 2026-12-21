using Microsoft.AspNetCore.Identity;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.UnitOfWorks;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Account;
using StepByStepCoding.Security.DTOs.Auth;
using StepByStepCoding.Security.DTOs.Tokens;
using StepByStepCoding.Security.Entities;

namespace StepByStepCoding.Security.Services;

public sealed class AuthService(
    UserManager<ApplicationUser> users,
    ITokensService tokens,
    IUserService currentUser,
    IAccountService accounts,
    ICookieService cookies,
    IUnitOfWork<ApplicationSecurityDbContext> unitOfWork) : IAuthService
{
    private const string InvalidCredentials = "Invalid student ID or password.";

    public Task SignupAsync(SignupDTO request, CancellationToken cancellationToken = default)
    {
        if (currentUser.GetUserId() is null)
            throw new UnauthenticatedException("Authentication is required to create an account.");

        var admin = currentUser.IsInRole(UserRole.Admin);
        var instructor = currentUser.IsInRole(UserRole.Instructor);

        var canAssignRole = request.Role switch
        {
            UserRole.Instructor => admin,
            UserRole.Student => admin || instructor,
            _ => false
        };

        if (!canAssignRole)
            throw new ForbiddenException("You cannot assign the requested role.");

        var newAccount = new CreateAccountOptions(request.FullName, request.Email, request.Password, request.StudentId);

        return accounts.Create(newAccount, request.Role, cancellationToken);
    }

    public async Task<TokensDTO> LoginAsync(LoginDTO request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var identifier = request.StudentId.Trim();
        var user = (identifier.Contains('@')
            ? await users.FindByEmailAsync(identifier)
            : await users.FindByNameAsync(identifier))
            ?? throw new UnauthenticatedException(InvalidCredentials);

        if (await users.IsLockedOutAsync(user))
            throw new TooManyRequestsException("Too many login attempts. Try again later.");

        if (!await users.CheckPasswordAsync(user, request.Password))
        {
            // Failed-attempt counters must survive a rejected login.
            await users.AccessFailedAsync(user);

            throw new UnauthenticatedException(InvalidCredentials);
        }

        await users.ResetAccessFailedCountAsync(user);

        var issued = await tokens.GenerateAsync(user.Id, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return issued;
    }

    public Task<TokensDTO> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
        => tokens.RefreshAsync(refreshToken, cancellationToken);

    public Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        var refreshToken = cookies.GetRefreshToken();
        cookies.RemoveTokens();

        return string.IsNullOrWhiteSpace(refreshToken)
            ? Task.CompletedTask
            : tokens.RevokeAsync(refreshToken, cancellationToken);
    }
}
