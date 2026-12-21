using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.UnitOfWorks;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Security.Contracts.Repositories;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Auth;
using StepByStepCoding.Security.DTOs.Tokens;
using StepByStepCoding.Security.DTOs.Users;
using StepByStepCoding.Security.Entities;
using StepByStepCoding.Security.Services;

namespace StepByStepCoding.Security.Tests.Security;

public sealed class AuthServiceTests : TestBase
{
    private readonly Mock<UserManager<ApplicationUser>> users;
    private readonly Mock<ITokensService> tokens = new();
    private readonly Mock<IUserService> currentUser = new();
    private readonly Mock<IUsersRepository> userRepository = new();
    private readonly Mock<ICookieService> cookies = new();
    private readonly Mock<IUnitOfWork<ApplicationSecurityDbContext>> unitOfWork = new();
    private readonly AuthService service;

    public AuthServiceTests(ITestOutputHelper output) : base(output)
    {
        users = new Mock<UserManager<ApplicationUser>>(
            new Mock<IUserStore<ApplicationUser>>().Object,
            Microsoft.Extensions.Options.Options.Create(new IdentityOptions()), new Mock<IPasswordHasher<ApplicationUser>>().Object,
            Array.Empty<IUserValidator<ApplicationUser>>(), Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new Mock<ILookupNormalizer>().Object, new IdentityErrorDescriber(),
            new Mock<IServiceProvider>().Object, new Mock<ILogger<UserManager<ApplicationUser>>>().Object);
        userRepository.Setup(repository => repository.GetUsedFieldsAsync(It.IsAny<CheckUsedOptions>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ExistingUserResult());
        var accounts = new AccountService(users.Object, userRepository.Object);
        service = new AuthService(users.Object, tokens.Object, currentUser.Object, accounts, cookies.Object, unitOfWork.Object);
    }

    #region Login

    [Theory]
    [InlineData("missing")]
    [InlineData("locked")]
    [InlineData("wrong-password")]
    [InlineData("commit-error")]
    [InlineData("success")]
    public async Task Login_IssuesTokensOnlyForValidUnlockedAccount(string scenario)
    {
        // Arrange
        var request = Fixture.Build<LoginDTO>().With(dto => dto.StudentId, "00012345").Create();
        var user = Fixture.Build<ApplicationUser>().OmitAutoProperties().With(entity => entity.Id, Fixture.Create<Guid>()).Create();
        var expected = Fixture.Create<TokensDTO>();
        var valid = scenario is "success" or "commit-error";
        var failure = new InvalidOperationException("Could not save the refresh token.");

        if (scenario == "commit-error")
            unitOfWork.Setup(work => work.CommitAsync(CancellationToken.None)).ThrowsAsync(failure);

        users.Setup(manager => manager.FindByNameAsync(request.StudentId)).ReturnsAsync(scenario == "missing" ? null : user);
        users.Setup(manager => manager.IsLockedOutAsync(user)).ReturnsAsync(scenario == "locked");
        users.Setup(manager => manager.CheckPasswordAsync(user, request.Password)).ReturnsAsync(valid);
        users.Setup(manager => manager.AccessFailedAsync(user)).ReturnsAsync(IdentityResult.Success);
        users.Setup(manager => manager.ResetAccessFailedCountAsync(user)).ReturnsAsync(IdentityResult.Success);
        tokens.Setup(manager => manager.GenerateAsync(user.Id, CancellationToken.None)).ReturnsAsync(expected);

        WriteOutput("Arranged input", (nameof(request), request), (nameof(scenario), scenario));

        // Act
        TokensDTO? result = null;
        var error = await Record.ExceptionAsync(async () => result = await service.LoginAsync(request));

        WriteOutput("Act result", (nameof(result), result));

        // Assert

        if (scenario == "success")
            result.Should().BeSameAs(expected);
        else if (scenario == "commit-error")
        {
            error.Should().BeSameAs(failure);
            result.Should().BeNull();
        }
        else if (scenario == "locked")
            error.Should().BeOfType<TooManyRequestsException>();
        else
            error.Should().BeOfType<UnauthenticatedException>();

        tokens.Verify(manager => manager.GenerateAsync(user.Id, CancellationToken.None),
            valid ? Times.Once() : Times.Never());
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), valid ? Times.Once() : Times.Never());
        unitOfWork.VerifyNoOtherCalls();
        users.Verify(manager => manager.AccessFailedAsync(user),
            scenario == "wrong-password" ? Times.Once() : Times.Never());
    }

    [Fact]
    public async Task Login_WithEmail_LooksUpUserByEmail()
    {
        // Arrange
        var request = Fixture.Build<LoginDTO>().With(dto => dto.StudentId, " student@example.org ").Create();
        var user = Fixture.Build<ApplicationUser>().OmitAutoProperties().With(entity => entity.Id, Fixture.Create<Guid>()).Create();
        var expected = Fixture.Create<TokensDTO>();

        users.Setup(manager => manager.FindByEmailAsync("student@example.org")).ReturnsAsync(user);
        users.Setup(manager => manager.IsLockedOutAsync(user)).ReturnsAsync(false);
        users.Setup(manager => manager.CheckPasswordAsync(user, request.Password)).ReturnsAsync(true);
        users.Setup(manager => manager.ResetAccessFailedCountAsync(user)).ReturnsAsync(IdentityResult.Success);
        tokens.Setup(manager => manager.GenerateAsync(user.Id, CancellationToken.None)).ReturnsAsync(expected);

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        result.Should().BeSameAs(expected);
        users.Verify(manager => manager.FindByEmailAsync("student@example.org"), Times.Once);
        users.Verify(manager => manager.FindByNameAsync(It.IsAny<string>()), Times.Never);
    }

    #endregion

    #region Signup permissions

    [Theory]
    [InlineData("Admin", UserRole.Instructor, true)]
    [InlineData("Admin", UserRole.Student, true)]
    [InlineData("Instructor", UserRole.Student, true)]
    [InlineData("Student", UserRole.Student, false)]
    [InlineData("Instructor", UserRole.Instructor, false)]
    [InlineData("Admin", UserRole.Admin, false)]
    public async Task Signup_AllowsOnlyPermittedRoleAssignments(string callerRole, UserRole assignedRole, bool permitted)
    {
        // Arrange
        var request = Fixture.Build<SignupDTO>().With(dto => dto.Role, assignedRole).With(dto => dto.StudentId, "00012345").Create();
        currentUser.Setup(user => user.GetUserId()).Returns(Fixture.Create<Guid>());
        currentUser.Setup(user => user.IsInRole(It.IsAny<UserRole>())).Returns((UserRole role) => role.ToString() == callerRole);
        users.Setup(manager => manager.CreateAsync(It.IsAny<ApplicationUser>(), request.Password)).ReturnsAsync(IdentityResult.Success);
        users.Setup(manager => manager.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        WriteOutput("Arranged input", (nameof(request), request), (nameof(callerRole), callerRole));

        // Act
        var exception = await Record.ExceptionAsync(() => service.SignupAsync(request));

        WriteOutput("Act result", (nameof(exception), exception));

        // Assert
        if (permitted)
        {
            exception.Should().BeNull();
        }
        else
            exception.Should().BeOfType<ForbiddenException>();

        users.Verify(manager => manager.CreateAsync(
            It.Is<ApplicationUser>(user => user.UserName == request.StudentId && user.Email == request.Email), request.Password),
            permitted ? Times.Once() : Times.Never());
        users.Verify(manager => manager.AddToRoleAsync(It.IsAny<ApplicationUser>(), assignedRole.ToString()),
            permitted ? Times.Once() : Times.Never());
    }

    [Theory]
    [InlineData(true, false, "Email is used")]
    [InlineData(false, true, "Student ID is used")]
    [InlineData(true, true, "Email, Student ID are used")]
    public async Task Signup_WhenFieldsAreAlreadyUsed_ReturnsFieldSpecificConflict(
        bool emailUsed, bool studentIdUsed, string expectedMessage)
    {
        // Arrange
        const string email = "student@example.org";
        var request = Fixture.Build<SignupDTO>()
            .With(dto => dto.Email, $" {email} ")
            .With(dto => dto.StudentId, "00012345")
            .With(dto => dto.Role, UserRole.Student)
            .Create();
        var normalizedEmail = email.ToUpperInvariant();

        currentUser.Setup(user => user.GetUserId()).Returns(Fixture.Create<Guid>());
        currentUser.Setup(user => user.IsInRole(UserRole.Admin)).Returns(true);
        users.Setup(manager => manager.NormalizeEmail(email)).Returns(normalizedEmail);
        users.Setup(manager => manager.NormalizeName(request.StudentId)).Returns(request.StudentId);
        var options = new CheckUsedOptions(normalizedEmail, request.StudentId);
        userRepository.Setup(repository => repository.GetUsedFieldsAsync(options, CancellationToken.None))
            .ReturnsAsync(new ExistingUserResult { EmailUsed = emailUsed, StudentIdUsed = studentIdUsed });

        WriteOutput("Arranged input", (nameof(email), email));

        // Act
        var error = await Record.ExceptionAsync(() => service.SignupAsync(request));

        WriteOutput("Act result", (nameof(error), error));

        // Assert
        error.Should().BeOfType<ConflictException>().Which.Message.Should().Be(expectedMessage);
        users.Verify(manager => manager.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Signup_WhenAnonymous_DoesNotCreateAccount()
    {
        // Arrange
        var request = Fixture.Create<SignupDTO>();

        WriteOutput("Arranged input", (nameof(request), request));

        // Act
        var result = await Record.ExceptionAsync(() => service.SignupAsync(request));

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().BeOfType<UnauthenticatedException>();
        users.Verify(manager => manager.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
    }

    #endregion

    #region Refresh

    [Fact]
    public async Task RefreshToken_ForwardsTokenAndCancellation()
    {
        // Arrange
        var token = Fixture.Create<string>();
        var expected = Fixture.Create<TokensDTO>();
        using var cancellation = new CancellationTokenSource();
        tokens.Setup(manager => manager.RefreshAsync(token, cancellation.Token)).ReturnsAsync(expected);

        WriteOutput("Arranged input", (nameof(token), token));

        // Act
        var result = await service.RefreshTokenAsync(token, cancellation.Token);

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().BeSameAs(expected);
        tokens.Verify(manager => manager.RefreshAsync(token, cancellation.Token), Times.Once);
    }

    #endregion

    #region Logout

    [Theory]
    [InlineData("refresh-token", true)]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    public async Task Logout_RemovesCookiesAndRevokesRefreshTokenOnlyWhenPresent(string? refreshToken, bool shouldRevoke)
    {
        // Arrange
        using var cancellation = new CancellationTokenSource();
        cookies.Setup(service => service.GetRefreshToken()).Returns(refreshToken);

        WriteOutput("Arranged input", (nameof(refreshToken), refreshToken), (nameof(shouldRevoke), shouldRevoke));

        // Act
        await service.LogoutAsync(cancellation.Token);

        // Assert
        cookies.Verify(service => service.GetRefreshToken(), Times.Once);
        cookies.Verify(service => service.RemoveTokens(), Times.Once);
        tokens.Verify(
            manager => manager.RevokeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            shouldRevoke ? Times.Once() : Times.Never());

        if (shouldRevoke)
            tokens.Verify(manager => manager.RevokeAsync(refreshToken!, cancellation.Token), Times.Once);
    }

    #endregion
}
