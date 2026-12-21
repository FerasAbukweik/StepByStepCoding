using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Filters;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Auth;

namespace StepByStepCoding.Controllers;

[ApiController]
[Authorize]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuthController(IAuthService auth, ICookieService cookies, CommitActions actions) : ControllerBase
{
    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [SecurityTransactional]
    [HttpPost("signup")]
    public async Task<IActionResult> Signup([FromBody] SignupDTO request, CancellationToken ct)
    {
        await auth.SignupAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO request, CancellationToken ct)
    {
        var tokens = await auth.LoginAsync(request, ct);
        cookies.RegisterTokens(tokens);

        return Ok();
    }

    [AllowAnonymous]
    [SecurityTransactional]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(CancellationToken ct)
    {
        var refreshToken = cookies.GetRefreshToken();

        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new UnauthenticatedException("The refresh token cookie is missing or expired.");

        var tokens = await auth.RefreshTokenAsync(refreshToken, ct);
        actions.Enqueue(() => cookies.RegisterTokens(tokens));
        return Ok();
    }

    [AllowAnonymous]
    [SecurityTransactional]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        await auth.LogoutAsync(ct);
        return NoContent();
    }
}
