using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Security.DTOs.Users;

namespace StepByStepCoding.Security.Contracts.Services;

public interface IUsersService
{
    Task<Pagination<UserLookupDTO>> Search(UserRole role, string? search, PageRequestDTO page, CancellationToken cancellationToken = default);
}
