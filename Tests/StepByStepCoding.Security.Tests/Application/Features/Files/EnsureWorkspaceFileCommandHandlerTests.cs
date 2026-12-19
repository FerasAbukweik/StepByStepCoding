using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.UnitOfWorks;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Files.Commands.EnsureWorkspaceFile;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Security.Tests.Application.Features.Files;

public sealed class EnsureWorkspaceFileCommandHandlerTests : TestBase
{
    public EnsureWorkspaceFileCommandHandlerTests(ITestOutputHelper output) : base(output) { }

    #region Existing and new files

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Handle_CreatesOnlyWhenNoWorkspaceExists(bool exists)
    {
        // Arrange
        var userId = Fixture.Create<Guid>();
        var existing = new WorkspaceFile(userId);
        var request = new EnsureWorkspaceFileCommand { UserId = userId };
        var repository = new Mock<ILectureFileRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        repository.Setup(service => service.GetWorkspaceFileIdAsync(userId, CancellationToken.None)).ReturnsAsync(exists ? existing.Id : (Guid?)null);
        WorkspaceFile? added = null;
        repository.Setup(service => service.AddWorkspaceFile(It.IsAny<WorkspaceFile>()))
            .Callback<WorkspaceFile>(file => added = file);
        var handler = new EnsureWorkspaceFileCommandHandler(repository.Object, unitOfWork.Object);

        WriteOutput("Arranged input", (nameof(userId), userId), (nameof(exists), exists));

        // Act
        var result = await handler.Handle(request, CancellationToken.None);

        WriteOutput("Act result", (nameof(result), result), (nameof(added), added));

        // Assert
        result.Should().Be(exists ? existing.Id : added!.Id);
        if (!exists)
            added!.UserId.Should().Be(userId);

        repository.Verify(service => service.AddWorkspaceFile(It.IsAny<WorkspaceFile>()), exists ? Times.Never() : Times.Once());
        unitOfWork.Verify(service => service.CommitAsync(CancellationToken.None), exists ? Times.Never() : Times.Once());
    }

    #endregion

    #region Persistence failures

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Handle_WhenConcurrentCreationConflicts_UsesWinnerOrPreservesConflict(bool winnerExists)
    {
        // Arrange
        var userId = Fixture.Create<Guid>();
        var winner = new WorkspaceFile(userId);
        var request = new EnsureWorkspaceFileCommand { UserId = userId };
        var repository = new Mock<ILectureFileRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        repository.SetupSequence(service => service.GetWorkspaceFileIdAsync(userId, CancellationToken.None))
            .ReturnsAsync((Guid?)null).ReturnsAsync(winnerExists ? winner.Id : (Guid?)null);
        var failure = new ConflictException(Fixture.Create<string>());
        unitOfWork.Setup(service => service.CommitAsync(CancellationToken.None)).ThrowsAsync(failure);
        var handler = new EnsureWorkspaceFileCommandHandler(repository.Object, unitOfWork.Object);
        Guid? result = null;

        WriteOutput("Arranged input", (nameof(userId), userId), (nameof(winnerExists), winnerExists));

        // Act
        var exception = await Record.ExceptionAsync(async () => result = await handler.Handle(request, CancellationToken.None));

        WriteOutput("Act result", (nameof(result), result), (nameof(exception), exception));

        // Assert
        if (winnerExists)
        {
            exception.Should().BeNull();
            result.Should().Be(winner.Id);
        }
        else
            exception.Should().BeSameAs(failure);

        unitOfWork.Verify(service => service.RollbackAsync(CancellationToken.None), Times.Once);
        repository.Verify(service => service.GetWorkspaceFileIdAsync(userId, CancellationToken.None), Times.Exactly(2));
    }

    [Fact]
    public async Task Handle_WhenWriteFails_RollsBackAndRethrows()
    {
        // Arrange
        var userId = Fixture.Create<Guid>();
        var repository = new Mock<ILectureFileRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var failure = new InvalidOperationException(Fixture.Create<string>());
        repository.Setup(service => service.AddWorkspaceFile(It.IsAny<WorkspaceFile>())).Throws(failure);
        var request = new EnsureWorkspaceFileCommand { UserId = userId };
        var handler = new EnsureWorkspaceFileCommandHandler(repository.Object, unitOfWork.Object);

        WriteOutput("Arranged input", (nameof(request), request));

        // Act
        var result = await Record.ExceptionAsync(() => handler.Handle(request, CancellationToken.None));

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().BeSameAs(failure);
        unitOfWork.Verify(service => service.RollbackAsync(CancellationToken.None), Times.Once);
        unitOfWork.Verify(service => service.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion
}
