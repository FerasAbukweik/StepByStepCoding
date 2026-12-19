using System.Security.Claims;
using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Security.DTOs.Account;

namespace StepByStepCoding.ExtensionMethods;

public static class ClaimsPrincipalExtensionMethods
{
    public static Guid GetRequiredId(this ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated == true
            && Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            && id != Guid.Empty)
        {
            return id;
        }

        throw new UnauthenticatedException("Authentication is required.");
    }

    public static UserDTO ToUserDTO(this ClaimsPrincipal principal)
    {
        var fullName = principal.FindFirstValue(AccountClaimTypes.FullName);
        var email = principal.FindFirstValue(ClaimTypes.Email);
        var role = principal.FindFirstValue(ClaimTypes.Role);

        if (principal.Identity?.IsAuthenticated != true
            || !Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            || id == Guid.Empty
            || !Guid.TryParse(principal.FindFirstValue(AccountClaimTypes.WorkspaceFileId), out var fileId)
            || fileId == Guid.Empty
            || fullName is null
            || email is null
            || string.IsNullOrWhiteSpace(role))
        {
            throw new UnauthenticatedException("The access token is missing account information.");
        }

        return new UserDTO
        {
            Id = id,
            FileId = fileId,
            FullName = fullName,
            Email = email,
            StudentId = principal.FindFirstValue(ClaimTypes.Name) ?? email,
            Role = role
        };
    }
}
