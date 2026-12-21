using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Controllers;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Auth;
using StepByStepCoding.Security.DTOs.Tokens;

namespace StepByStepCoding.Security.Tests.Api;

public sealed class AuthControllerTests : TestBase
{
    public AuthControllerTests(ITestOutputHelper output) : base(output) { }

    #region Login cookies

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Login_RegistersCookiesOnlyAfterSuccessfulAuthentication(bool success)
    {
        // Arrange
        var request = Fixture.Create<LoginDTO>();
        var tokens = Fixture.Create<TokensDTO>();
        var auth = new Mock<IAuthService>();
        var cookies = new Mock<ICookieService>();
        if (success)
            auth.Setup(service => service.LoginAsync(request, CancellationToken.None)).ReturnsAsync(tokens);
        else
            auth.Setup(service => service.LoginAsync(request, CancellationToken.None)).ThrowsAsync(new UnauthenticatedException("Invalid credentials."));
        var actions = new CommitActions();
        var controller = new AuthController(auth.Object, cookies.Object, actions);

        WriteOutput("Arranged input", (nameof(success), success));

        // Act
        var result = await Record.ExceptionAsync(() => controller.Login(request, CancellationToken.None));

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        if (success)
            result.Should().BeNull();
        else
            result.Should().BeOfType<UnauthenticatedException>();

        if (success)
            cookies.Verify(service => service.RegisterTokens(tokens), Times.Once());

        cookies.VerifyNoOtherCalls();
    }

    #endregion

    #region Missing refresh cookie

    [Fact]
    public async Task RefreshToken_WithMissingCookie_ReturnsUnauthorizedWithoutCallingAuth()
    {
        // Arrange
        var auth = new Mock<IAuthService>();
        var cookies = new Mock<ICookieService>();
        cookies.Setup(service => service.GetRefreshToken()).Returns((string?)null);
        var controller = new AuthController(auth.Object, cookies.Object, new CommitActions())
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        WriteOutput("Arranged input", ("RefreshToken", (string?)null));

        // Act
        var result = await Record.ExceptionAsync(() => controller.RefreshToken(CancellationToken.None));

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().BeOfType<UnauthenticatedException>();
        auth.VerifyNoOtherCalls();
        cookies.Verify(service => service.RegisterTokens(It.IsAny<TokensDTO>()), Times.Never);
    }

    #endregion

    #region Logout

    [Fact]
    public async Task Logout_DelegatesToAuthServiceAndReturnsNoContent()
    {
        // Arrange
        var auth = new Mock<IAuthService>();
        var cookies = new Mock<ICookieService>();
        var controller = new AuthController(auth.Object, cookies.Object, new CommitActions());

        // Act
        var result = await controller.Logout(CancellationToken.None);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        auth.Verify(service => service.LogoutAsync(CancellationToken.None), Times.Once());
        cookies.VerifyNoOtherCalls();
    }

    #endregion
}
