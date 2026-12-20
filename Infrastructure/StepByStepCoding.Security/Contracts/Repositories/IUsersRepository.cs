using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Security.DTOs.Users;
using StepByStepCoding.Security.Entities;

namespace StepByStepCoding.Security.Contracts.Repositories;

public interface IUsersRepository : IRepository<ApplicationUser>
{
    Task<ExistingUserResult> GetUsedFieldsAsync(CheckUsedOptions options, CancellationToken cancellationToken);

    Task<Pagination<UserLookupDTO>> Search(string role, string? search, PageRequestDTO page, CancellationToken cancellationToken);

    Task<Pagination<UserLookupDTO>> Search(UserRole role, string? search, PageRequestDTO page, CancellationToken cancellationToken);
}
