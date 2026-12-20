using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Infrastructure.ExtensionMethods;
using StepByStepCoding.Infrastructure.Repositories;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Security.Contracts.Repositories;
using StepByStepCoding.Security.DTOs.Users;
using StepByStepCoding.Security.Entities;

namespace StepByStepCoding.Security.Repositories;

public sealed class UsersRepository(ApplicationSecurityDbContext context)
    : Repository<ApplicationUser>(context), IUsersRepository, IUserDirectory
{
    public async Task<ExistingUserResult> GetUsedFieldsAsync(CheckUsedOptions options, CancellationToken cancellationToken)
    {
        return await context.Users
            .Where(options.GetPredicate())
            .GroupBy(_ => 1)
            .Select(group => new ExistingUserResult
            {
                EmailUsed = options.NormalizedEmail != null && group.Any(user => user.NormalizedEmail == options.NormalizedEmail),
                StudentIdUsed = options.NormalizedStudentId != null && group.Any(user => user.NormalizedUserName == options.NormalizedStudentId)
            })
            .SingleOrDefaultAsync(cancellationToken) ?? new ExistingUserResult();
    }

    public Task<Pagination<UserLookupDTO>> Search(UserRole role, string? search, PageRequestDTO page, CancellationToken cancellationToken)
        => Search(role.ToString(), search, page, cancellationToken);

    public Task<Pagination<UserLookupDTO>> Search(string role, string? search, PageRequestDTO page, CancellationToken cancellationToken)
    {
        var query = context.Users.AsNoTracking()
            .Where(user =>
                context.UserRoles.Any(membership =>
                    membership.UserId == user.Id &&
                    context.Roles.Any(item =>
                        item.Id == membership.RoleId &&
                        item.Name == role
                    )
                )
            );

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(user => user.FullName.Contains(search) || user.Email!.Contains(search));

        return query
            .Select(user => new UserLookupDTO
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email!
            })
            .OrderBy(user => user.FullName)
            .ThenBy(user => user.Id)
            .ToPaginationAsync(page, cancellationToken);
    }

    public async Task<IReadOnlyDictionary<Guid, string>> GetNames(IEnumerable<Guid> userIds, CancellationToken cancellationToken = default)
    {
        var ids = userIds.Distinct().ToArray();

        if (ids.Length == 0)
            return new Dictionary<Guid, string>();

        return await context.Users
            .Where(user => ids.Contains(user.Id))
            .Select(user => new { user.Id, user.FullName })
            .ToDictionaryAsync(user => user.Id, user => user.FullName, cancellationToken);
    }

    public Task<bool> IsInRole(Guid userId, UserRole role, CancellationToken cancellationToken = default)
        => IsInRole(userId, role.ToString(), cancellationToken);

    public Task<bool> IsInRole(Guid userId, string role, CancellationToken cancellationToken = default)
    {
        var normalized = role.ToUpperInvariant();

        return context.UserRoles.AnyAsync(
            membership =>
                membership.UserId == userId &&
                context.Roles.Any(item =>
                    item.Id == membership.RoleId &&
                    item.NormalizedName == normalized
                ),
            cancellationToken
        );
    }
}
