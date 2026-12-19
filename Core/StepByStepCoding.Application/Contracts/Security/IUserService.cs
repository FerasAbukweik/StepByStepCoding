using StepByStepCoding.Application.Enums;

namespace StepByStepCoding.Application.Contracts.Security;

public interface IUserService
{
    Guid? GetUserId();

    Guid? GetWorkspaceFileId();

    UserRole? GetRole();

    bool IsInRole(string role);

    bool IsInRole(UserRole role);
}
