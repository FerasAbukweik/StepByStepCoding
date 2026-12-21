using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Files.Commands.EnsureWorkspaceFile;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.ExtensionMethods;
using StepByStepCoding.Security.Contracts.Repositories;
using StepByStepCoding.Security.DTOs.Tokens;
using StepByStepCoding.Security.Entities;
using StepByStepCoding.Security.Options;
using StepByStepCoding.Security.Services;

namespace StepByStepCoding.Security.Tests.Security;

public sealed class TokensServiceTests : TestBase
{
    private readonly Mock<IRefreshTokenRepository> refreshTokens = new();
    private readonly Mock<UserManager<ApplicationUser>> users;
    private readonly Mock<IMediator> mediator = new();
    private readonly TokensService service;

    public TokensServiceTests(ITestOutputHelper output) : base(output)
    {
        users = new Mock<UserManager<ApplicationUser>>(
            new Mock<IUserStore<ApplicationUser>>().Object,
            Microsoft.Extensions.Options.Options.Create(new IdentityOptions()), new Mock<IPasswordHasher<ApplicationUser>>().Object,
            Array.Empty<IUserValidator<ApplicationUser>>(), Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new Mock<ILookupNormalizer>().Object, new IdentityErrorDescriber(),
            new Mock<IServiceProvider>().Object, new Mock<ILogger<UserManager<ApplicationUser>>>().Object);
        service = new TokensService(users.Object, refreshTokens.Object,
            Microsoft.Extensions.Options.Options.Create(new JwtOptions
            {
                Issuer = "Tests",
                Audience = "Tests",
                Key = new string('k', 32),
                AccessTokenLifeTime = 15,
                RefreshTokenLifeTime = 60
            }), mediator.Object);
    }

    #region Issuance

    [Fact]
    public async Task Generate_IssuesJwtAndStoresRefreshToken()
    {
        // Arrange
        var userId = Fixture.Create<Guid>();
        var fileId = Fixture.Create<Guid>();
        var user = new ApplicationUser { Id = userId, FullName = "Example User", Email = "user@example.org", UserName = "00012345" };
        mediator.Setup(dispatcher => dispatcher.Send(
            It.Is<EnsureWorkspaceFileCommand>(command => command.UserId == userId), CancellationToken.None))
            .ReturnsAsync(fileId);
        users.Setup(manager => manager.FindByIdAsync(userId.ToString())).ReturnsAsync(user);
        users.Setup(manager => manager.GetRolesAsync(user)).ReturnsAsync(["Student"]);

        RefreshToken? saved = null;
        refreshTokens.Setup(repository => repository.Add(It.IsAny<RefreshToken>()))
            .Callback<RefreshToken>(token => saved = token);

        WriteOutput("Arranged input", (nameof(userId), userId));

        // Act
        var result = await service.GenerateAsync(userId);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(result.AccessToken.Value);

        WriteOutput("Act result", (nameof(jwt.Subject), jwt.Subject));

        // Assert
        jwt.Subject.Should().Be(userId.ToString());
        jwt.Claims.Should().Contain(claim => claim.Type == AccountClaimTypes.FullName && claim.Value == user.FullName);
        jwt.Claims.Should().Contain(claim => claim.Type == AccountClaimTypes.WorkspaceFileId && claim.Value == fileId.ToString());
        var principal = new ClaimsPrincipal(new ClaimsIdentity(jwt.Claims, "Bearer"));
        var account = principal.ToUserDTO();
        account.Id.Should().Be(userId);
        account.FullName.Should().Be(user.FullName);
        account.Email.Should().Be(user.Email);
        account.StudentId.Should().Be(user.UserName);
        account.FileId.Should().Be(fileId);
        account.Role.Should().Be("Student");
        saved.Should().NotBeNull();
        saved!.UserId.Should().Be(userId);
        saved.Token.Should().Be(result.RefreshToken.Value);
        saved.ExpiresAt.Should().Be(saved.CreatedAt.AddMinutes(60));
        result.RefreshToken.ExpiresAt.Should().Be(saved.ExpiresAt);
    }

    #endregion

    #region Rotation

    [Theory]
    [InlineData("consumed")]
    [InlineData("missing-user")]
    [InlineData("locked")]
    [InlineData("success")]
    public async Task Refresh_RotatesOnlyForValidUnlockedUser(string scenario)
    {
        // Arrange
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var userId = Fixture.Create<Guid>();
        var user = Fixture.Build<ApplicationUser>().OmitAutoProperties().With(entity => entity.Id, userId).Create();
        var now = DateTimeOffset.UtcNow;
        var consumed = new RefreshToken(userId, token, now, now.AddHours(1));
        using var cancellation = new CancellationTokenSource();
        refreshTokens.Setup(repository => repository.GetSingleAsync(
            It.IsAny<Expression<Func<RefreshToken, bool>>>(), cancellation.Token))
            .ReturnsAsync(scenario == "consumed" ? null : consumed);
        users.Setup(manager => manager.FindByIdAsync(userId.ToString())).ReturnsAsync(scenario == "missing-user" ? null : user);
        users.Setup(manager => manager.IsLockedOutAsync(user)).ReturnsAsync(scenario == "locked");
        users.Setup(manager => manager.GetRolesAsync(user)).ReturnsAsync(["Student"]);
        TokensDTO? result = null;

        WriteOutput("Arranged input", (nameof(token), token), (nameof(scenario), scenario));

        // Act
        var error = await Record.ExceptionAsync(async () => result = await service.RefreshAsync(token, cancellation.Token));

        WriteOutput("Act result", ("Issued", result is not null), (nameof(error), error));

        // Assert
        if (scenario == "success")
        {
            error.Should().BeNull();
            result!.AccessToken.Value.Should().NotBeNullOrEmpty();
            result.RefreshToken.Value.Should().NotBe(token);
        }
        else
            error.Should().BeOfType<UnauthenticatedException>();

        refreshTokens.Verify(repository => repository.Add(It.IsAny<RefreshToken>()),
            scenario == "success" ? Times.Once() : Times.Never());
        refreshTokens.Verify(repository => repository.GetSingleAsync(
            It.IsAny<Expression<Func<RefreshToken, bool>>>(), cancellation.Token), Times.Once);
        refreshTokens.Verify(repository => repository.Remove(consumed),
            scenario == "success" ? Times.Once() : Times.Never());
        users.Verify(manager => manager.FindByIdAsync(userId.ToString()), scenario == "consumed" ? Times.Never() : Times.Once());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task Refresh_WithMissingToken_DoesNotCallRepository(string? token)
    {
        // Arrange
        WriteOutput("Arranged input", (nameof(token), token));

        // Act
        var error = await Record.ExceptionAsync(() => service.RefreshAsync(token!));

        WriteOutput("Act result", (nameof(error), error));

        // Assert
        error.Should().BeOfType<UnauthenticatedException>();
        refreshTokens.VerifyNoOtherCalls();
    }

    #endregion

    #region Revocation

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Revoke_RemovesStoredRefreshTokenOnlyWhenFound(bool exists)
    {
        // Arrange
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var now = DateTimeOffset.UtcNow;
        var stored = new RefreshToken(Fixture.Create<Guid>(), token, now, now.AddHours(1));
        using var cancellation = new CancellationTokenSource();
        refreshTokens.Setup(repository => repository.GetSingleAsync(
            It.IsAny<Expression<Func<RefreshToken, bool>>>(), cancellation.Token))
            .ReturnsAsync(exists ? stored : null);

        WriteOutput("Arranged input", (nameof(token), token), (nameof(exists), exists));

        // Act
        await service.RevokeAsync(token, cancellation.Token);

        // Assert
        refreshTokens.Verify(repository => repository.GetSingleAsync(
            It.IsAny<Expression<Func<RefreshToken, bool>>>(), cancellation.Token), Times.Once);
        refreshTokens.Verify(repository => repository.Remove(stored), exists ? Times.Once() : Times.Never());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task Revoke_WithMissingToken_DoesNotCallRepository(string? token)
    {
        // Arrange
        WriteOutput("Arranged input", (nameof(token), token));

        // Act
        await service.RevokeAsync(token!);

        // Assert
        refreshTokens.VerifyNoOtherCalls();
    }

    #endregion
}
