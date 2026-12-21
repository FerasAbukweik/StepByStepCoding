using FluentValidation;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Security.Contracts.Repositories;
using StepByStepCoding.Security.DTOs.Users;
using StepByStepCoding.Security.Services;

namespace StepByStepCoding.Security.Tests.Security;

public sealed class UsersServiceTests : TestBase
{
    public UsersServiceTests(ITestOutputHelper output) : base(output) { }

    #region Staff lookup permissions

    [Theory]
    [InlineData("Admin", UserRole.Student, true)]
    [InlineData("Admin", UserRole.Instructor, true)]
    [InlineData("Instructor", UserRole.Student, true)]
    [InlineData("Instructor", UserRole.Instructor, false)]
    [InlineData("Student", UserRole.Student, false)]
    public async Task Search_QueriesOnlyWhenActorCanSelectRequestedRole(string actorRole, UserRole role, bool permitted)
    {
        // Arrange
        var search = Fixture.Create<string>();
        var page = new PageRequestDTO { Page = 2, PageSize = 20 };
        var expected = new Pagination<UserLookupDTO>
        {
            Items = Fixture.CreateMany<UserLookupDTO>(2).ToArray(),
            AllItemsCount = 22
        };
        var repository = new Mock<IUsersRepository>();
        var actor = new Mock<IUserService>();
        actor.Setup(user => user.IsInRole(It.IsAny<UserRole>())).Returns((UserRole requested) => requested.ToString() == actorRole);
        repository.Setup(service => service.Search(role, search, page, CancellationToken.None)).ReturnsAsync(expected);
        var service = new UsersService(repository.Object, actor.Object, Mock.Of<IUserDirectory>());
        Pagination<UserLookupDTO>? result = null;

        WriteOutput("Arranged input", (nameof(actorRole), actorRole), (nameof(role), role), (nameof(search), search), (nameof(page), page));

        // Act
        var exception = await Record.ExceptionAsync(async () => result = await service.Search(role, $" {search} ", page));

        WriteOutput("Act result", (nameof(result), result), (nameof(exception), exception));

        // Assert
        if (permitted)
        {
            exception.Should().BeNull();
            result.Should().BeSameAs(expected);
        }
        else
            exception.Should().BeOfType<ForbiddenException>();

        repository.Verify(service => service.Search(role, search, page, CancellationToken.None),
            permitted ? Times.Once() : Times.Never());
    }

    [Fact]
    public async Task Search_WithUnsupportedRole_DoesNotQueryRepository()
    {
        // Arrange
        var actor = new Mock<IUserService>();
        actor.Setup(user => user.IsInRole(UserRole.Admin)).Returns(true);
        var repository = new Mock<IUsersRepository>();
        var service = new UsersService(repository.Object, actor.Object, Mock.Of<IUserDirectory>());
        var search = Fixture.Create<string>();

        WriteOutput("Arranged input", (nameof(search), search), ("Role", UserRole.Admin));

        // Act
        var result = await Record.ExceptionAsync(() => service.Search(UserRole.Admin, search, new PageRequestDTO()));

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().BeOfType<ValidationException>();
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Search_WithInvalidRoleAndLongTerm_ReportsBothErrors()
    {
        // Arrange
        var actor = new Mock<IUserService>();
        actor.Setup(user => user.IsInRole(UserRole.Admin)).Returns(true);
        var repository = new Mock<IUsersRepository>();
        var service = new UsersService(repository.Object, actor.Object, Mock.Of<IUserDirectory>());
        var term = new string('x', 251);

        WriteOutput("Arranged input", ("role", UserRole.Admin), ("length", term.Length));

        // Act
        var error = await Record.ExceptionAsync(() => service.Search(UserRole.Admin, term, new PageRequestDTO()));

        WriteOutput("Act result", (nameof(error), error));

        // Assert
        error.Should().BeOfType<ValidationException>().Which.Message.Should()
            .ContainAll("Choose Instructor or Student.", "Search must not exceed 250 characters.");
        repository.VerifyNoOtherCalls();
    }

    #endregion
}
