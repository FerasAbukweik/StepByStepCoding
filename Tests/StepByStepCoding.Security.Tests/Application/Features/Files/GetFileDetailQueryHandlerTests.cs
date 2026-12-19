using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Files.DTOs;
using StepByStepCoding.Application.Features.Files.Queries.GetFileDetail;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Security.Tests.Application.Features.Files;

public sealed class GetFileDetailQueryHandlerTests : TestBase
{
    public GetFileDetailQueryHandlerTests(ITestOutputHelper output) : base(output)
    {
    }

    #region Successful reads

    [Fact]
    public async Task Handle_WithAccessibleFile_ReturnsSavedCodeAndChecksAccess()
    {
        // Arrange
        var userId = Fixture.Create<Guid>();
        var file = new WorkspaceFile(userId);
        var request = Fixture.Build<GetFileDetailQuery>().With(query => query.Id, file.Id).Create();
        using var cancellation = new CancellationTokenSource();
        var access = new Mock<IAcademicAccess>(MockBehavior.Strict);
        var repository = new Mock<ILectureFileRepository>(MockBehavior.Strict);
        var scope = new AcademicReadScope(userId, UserRole.Student, file.Id);
        access.Setup(service => service.CurrentScope()).Returns(scope);
        repository.Setup(service => service.GetWorkspaceFileAsync(file.Id, scope, false, cancellation.Token)).ReturnsAsync(file);
        var handler = new GetFileDetailQueryHandler(access.Object, repository.Object);

        WriteOutput("Arranged input", (nameof(request), request), (nameof(file), file), (nameof(userId), userId));

        // Act
        var result = await handler.Handle(request, cancellation.Token);

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().BeEquivalentTo(new { file.Id, file.Version, file.UserId, file.FileName, file.Language, file.SavedContent, file.SavedRevision });
        result.LectureId.Should().BeNull();
        repository.Verify(service => service.GetWorkspaceFileAsync(file.Id, scope, false, cancellation.Token), Times.Once);
        repository.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public async Task CanUseAsync_ChecksOnlyTheRelevantFileVersion(bool workspace, bool current)
    {
        // Arrange
        var request = Fixture.Create<GetFileDetailQuery>();
        var cached = Fixture.Build<FileDetailDTO>().With(file => file.Id, request.Id).Create();
        var version = current ? cached.Version : Fixture.Create<Guid>();
        var scope = new AcademicReadScope(Fixture.Create<Guid>(), UserRole.Instructor,
            workspace ? request.Id : Fixture.Create<Guid>());

        var access = Mock.Of<IAcademicAccess>(service => service.CurrentScope() == scope);
        var files = new Mock<ILectureFileRepository>(MockBehavior.Strict);
        files.Setup(repo => repo.GetVisibleVersionAsync(request.Id, scope, CancellationToken.None)).ReturnsAsync(version);

        var handler = new GetFileDetailQueryHandler(access, files.Object);
        WriteOutput("Arranged input", (nameof(workspace), workspace), (nameof(version), version), ("cached", cached.Version));

        // Act
        var result = await handler.CanUseAsync(request, cached, CancellationToken.None);
        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().Be(current);
        files.Verify(repo => repo.GetVisibleVersionAsync(request.Id, scope, CancellationToken.None), Times.Once);
    }

    #endregion

    #region Missing or inaccessible files

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Read_WithNoVisibleFile_ReturnsNotFoundEvenOnCacheHit(bool cached)
    {
        // Arrange
        var scope = Fixture.Create<AcademicReadScope>();
        var request = Fixture.Create<GetFileDetailQuery>();
        var access = new Mock<IAcademicAccess>();
        access.Setup(service => service.CurrentScope()).Returns(scope);
        var repository = new Mock<ILectureFileRepository>();
        var handler = new GetFileDetailQueryHandler(access.Object, repository.Object);

        WriteOutput("Arranged input", (nameof(request), request), (nameof(cached), cached));

        // Act
        var error = await Record.ExceptionAsync(async () =>
        {
            if (cached)
                await handler.CanUseAsync(request, Fixture.Create<FileDetailDTO>(), CancellationToken.None);
            else
                await handler.Handle(request, CancellationToken.None);
        });

        WriteOutput("Act result", (nameof(error), error));

        // Assert
        error.Should().BeOfType<NotFoundException>();
        repository.Verify(service => service.GetVisibleVersionAsync(request.Id, scope, CancellationToken.None),
            cached ? Times.Once() : Times.Never());
        repository.Verify(service => service.GetAccessibleAsync(request.Id, scope, false, CancellationToken.None),
            cached ? Times.Never() : Times.Once());
    }

    #endregion
}
