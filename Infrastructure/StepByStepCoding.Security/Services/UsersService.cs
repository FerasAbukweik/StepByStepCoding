using FluentValidation;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Security.Contracts.Repositories;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Users;

namespace StepByStepCoding.Security.Services;

public sealed class UsersService(
    IUsersRepository repository,
    IUserService actor,
    IUserDirectory userDirectory) : IUsersService
{
    public Task<Pagination<UserLookupDTO>> Search(UserRole role, string? search, PageRequestDTO page, CancellationToken cancellationToken = default)
    {
        if (!actor.IsInRole(UserRole.Admin) && !actor.IsInRole(UserRole.Instructor))
            throw new ForbiddenException("You cannot search user accounts.");

        if (role == UserRole.Instructor && !actor.IsInRole(UserRole.Admin))
            throw new ForbiddenException("Only administrators can select instructors.");

        var errors = new List<string>();

        if (role is not (UserRole.Instructor or UserRole.Student))
            errors.Add("Choose Instructor or Student.");

        if (search?.Length > 250)
            errors.Add("Search must not exceed 250 characters.");

        if (errors.Count > 0)
            throw new ValidationException(string.Join(" ", errors));

        return repository.Search(role, search?.Trim(), page, cancellationToken);
    }
}
