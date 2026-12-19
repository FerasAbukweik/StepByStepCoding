using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Contracts;
using StepByStepCoding.ExtensionMethods;
using StepByStepCoding.Filters;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Account;

namespace StepByStepCoding.Controllers;

[ApiController]
[Authorize]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AccountController(
    IAccountService account,
    ICookieService cookies,
    CommitActions actions) : ControllerBase
{
    [HttpGet("me")]
    public ActionResult<UserDTO> Me() => Ok(User.ToUserDTO());

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        cookies.RemoveTokens();

        return NoContent();
    }

    [SecurityTransactional]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO request, CancellationToken cancellationToken)
    {
        var userId = User.GetRequiredId();
        await account.ChangePassword(userId, request, cancellationToken);
        actions.Enqueue(cookies.RemoveTokens);

        return NoContent();
    }
}
