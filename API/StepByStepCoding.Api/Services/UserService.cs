using System.Security.Claims;
using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Enums;

namespace StepByStepCoding.Services;

public sealed class UserService(IHttpContextAccessor accessor) : IUserService
{
    public Guid? GetUserId() => Guid.TryParse(accessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier),
        out var id) ? id : null;

    public Guid? GetWorkspaceFileId() =>
        Guid.TryParse(accessor.HttpContext?.User?.FindFirstValue(AccountClaimTypes.WorkspaceFileId), out var id) ? id : null;

    public UserRole? GetRole()
    {
        var value = accessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Role);

        return Enum.TryParse<UserRole>(value, out var role) && Enum.GetName(role) == value ? role : null;
    }

    public bool IsInRole(UserRole role) => IsInRole(role.ToString());

    public bool IsInRole(string role) => accessor.HttpContext?.User?.IsInRole(role) ?? false;
}
