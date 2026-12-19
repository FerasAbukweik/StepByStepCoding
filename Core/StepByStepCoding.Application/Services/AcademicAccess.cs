using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Models;

namespace StepByStepCoding.Application.Services;

public sealed class AcademicAccess(IUserService user) : IAcademicAccess
{
    private AcademicReadScope? scope;

    public AcademicReadScope CurrentScope()
    {
        if (scope is not null)
            return scope;

        if (user.GetUserId() is not Guid id || id == Guid.Empty)
            throw new UnauthenticatedException("Authentication is required.");

        var role = user.GetRole() ?? throw new UnauthenticatedException("A valid account role is required.");

        if (user.GetWorkspaceFileId() is not Guid workspaceFileId || workspaceFileId == Guid.Empty)
            throw new UnauthenticatedException("A valid workspace file ID is required.");

        scope = new AcademicReadScope(id, role, workspaceFileId);
        return scope;
    }

    public void RequireCurrentStudent(Guid studentId)
    {
        var current = CurrentScope();

        if (current.Role != UserRole.Student || current.UserId != studentId)
            throw new ForbiddenException("Only the student who owns the attempt can perform this action.");
    }
}
