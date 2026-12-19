using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Contracts;
using StepByStepCoding.Controllers;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Account;

namespace StepByStepCoding.Security.Tests.Api;

public sealed class AccountControllerTests(ITestOutputHelper output) : TestBase(output)
{
    #region Change password

    [Fact]
    public async Task ChangePassword_PassesAuthenticatedUserIdToAccountService()
    {
        // Arrange
        var userId = Fixture.Create<Guid>();
        var request = Fixture.Create<ChangePasswordDTO>();
        using var cancellation = new CancellationTokenSource();
        var account = new Mock<IAccountService>();
        var controller = new AccountController(account.Object, Mock.Of<ICookieService>(), new CommitActions())
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        [new Claim(ClaimTypes.NameIdentifier, userId.ToString())], "Bearer"))
                }
            }
        };

        WriteOutput("Arranged input", (nameof(userId), userId));

        // Act
        var result = await controller.ChangePassword(request, cancellation.Token);

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().BeOfType<NoContentResult>();
        account.Verify(service => service.ChangePassword(userId, request, cancellation.Token), Times.Once);
    }

    #endregion
}
