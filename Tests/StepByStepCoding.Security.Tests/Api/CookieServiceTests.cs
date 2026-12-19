using Microsoft.AspNetCore.Http;
using StepByStepCoding.Options;
using StepByStepCoding.Security.DTOs.Tokens;
using StepByStepCoding.Services;

namespace StepByStepCoding.Security.Tests.Api;

public sealed class CookieServiceTests : TestBase
{
    public CookieServiceTests(ITestOutputHelper output) : base(output) { }

    #region Token cookies

    [Theory]
    [InlineData("", "/api/auth/refresh-token")]
    [InlineData("/codeclass", "/custom/refresh")]
    public void TokenCookies_UseConfiguredRefreshPathForCreationAndDeletion(string pathBase, string refreshPath)
    {
        // Arrange
        var tokens = Fixture.Create<TokensDTO>();
        var responseCookies = new Mock<IResponseCookies>();
        var accessor = new Mock<IHttpContextAccessor> { DefaultValue = DefaultValue.Mock };
        accessor.SetupGet(service => service.HttpContext!.Request.PathBase).Returns(new PathString(pathBase));
        accessor.SetupGet(service => service.HttpContext!.Response.Cookies).Returns(responseCookies.Object);
        var captured = new Dictionary<string, CookieOptions>();
        responseCookies.Setup(cookies => cookies.Append(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CookieOptions>()))
            .Callback<string, string, CookieOptions>((name, _, options) => captured[name] = options);
        var keys = new CookieKeys { RefreshTokenPath = refreshPath };
        var service = new CookieService(accessor.Object, Microsoft.Extensions.Options.Options.Create(keys));

        WriteOutput("Arranged input", (nameof(pathBase), pathBase), (nameof(refreshPath), refreshPath));

        // Act
        service.RegisterTokens(tokens);
        service.RemoveTokens();

        WriteOutput("Act result", (nameof(captured), captured));

        // Assert
        captured.Should().HaveCount(2);
        captured.Values.Should().OnlyContain(options => options.HttpOnly && options.Secure && options.SameSite == SameSiteMode.Strict);
        captured["access_token"].Path.Should().Be("/");
        captured["refresh_token"].Path.Should().Be(pathBase + refreshPath);
        responseCookies.Verify(cookies => cookies.Delete(keys.RefreshToken,
            It.Is<CookieOptions>(options => options.Path == pathBase + refreshPath)), Times.Once);
        captured["access_token"].Expires.Should().Be(tokens.AccessToken.ExpiresAt);
        captured["refresh_token"].Expires.Should().Be(tokens.RefreshToken.ExpiresAt);
        responseCookies.Verify(cookies => cookies.Append("access_token", tokens.AccessToken.Value, It.IsAny<CookieOptions>()), Times.Once);
        responseCookies.Verify(cookies => cookies.Append("refresh_token", tokens.RefreshToken.Value, It.IsAny<CookieOptions>()), Times.Once);
    }

    #endregion
}
