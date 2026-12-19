using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Users;

namespace StepByStepCoding.Controllers;

[ApiController]
[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
[Route("api/users")]
public sealed class UsersController(IUsersService users) : ControllerBase
{
    [HttpGet]
    public Task<Pagination<UserLookupDTO>> Search(
        [FromQuery] UserRole role,
        [FromQuery] string? search,
        [FromQuery] PageRequestDTO pagination,
        CancellationToken cancellationToken)
        => users.Search(role, search, pagination, cancellationToken);
}
