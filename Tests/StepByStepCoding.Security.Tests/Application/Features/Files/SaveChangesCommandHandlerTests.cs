using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.DTOs.Realtime;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Files.Commands.SaveChanges;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Security.Tests.Application.Features.Files;

public sealed class SaveChangesCommandHandlerTests : TestBase
{
    public SaveChangesCommandHandlerTests(ITestOutputHelper output) : base(output) { }

    #region Save and validation

    [Fact]
    public void Validate_ReportsInvalidChangesAcrossSetsAndBatchSize()
    {
        // Arrange
        var command = new SaveChangesCommand
        {
            FileId = Fixture.Create<Guid>(),
            BatchId = Fixture.Create<Guid>(),
            BaseRevision = 0,
            ChangeSets =
            [
                new() { Changes = [] },
                new() { Changes = [new() { RangeOffset = -1, RangeLength = 0, Text = new string('x', 100001) }] }
            ]
        };

        WriteOutput("Arranged input", ("sets", command.ChangeSets.Count), ("offset", -1), ("characters", 100001));

        // Act
        var result = new SaveChangesCommandValidator().Validate(command);

        WriteOutput("Act result", (nameof(result), result.Errors));

        // Assert
        result.Errors.Select(error => error.PropertyName).Should()
            .Contain(["ChangeSets[0]", "ChangeSets[1].Changes[0]", "ChangeSets"]);
    }

    [Theory]
    [InlineData("success")]
    [InlineData("missing")]
    [InlineData("forbidden")]
    [InlineData("stale")]
    public async Task Handle_ValidatesAccessAndRevisionBeforeSaving(string scenario)
    {
        // Arrange
        var file = new WorkspaceFile(Fixture.Create<Guid>());
        var scope = new AcademicReadScope(file.UserId, UserRole.Student, file.Id);
        var text = Fixture.Create<string>();
        var request = new SaveChangesCommand
        {
            FileId = file.Id,
            BatchId = Fixture.Create<Guid>(),
            BaseRevision = scenario == "stale" ? 1 : 0,
            ChangeSets = [new CodeChangeSet { Changes = [new CodeEdit { RangeOffset = 0, RangeLength = 0, Text = text }] }]
        };
        var access = new Mock<IAcademicAccess>();
        var repository = new Mock<ILectureFileRepository>();
        access.Setup(service => service.CurrentScope()).Returns(scope);
        repository.Setup(service => service.GetWorkspaceFileAsync(file.Id, scope, true, CancellationToken.None))
            .ReturnsAsync(scenario is "missing" or "forbidden" ? null : file);

        var handler = new SaveChangesCommandHandler(access.Object, repository.Object);
        CodeChangesDTO? result = null;

        WriteOutput("Arranged input", (nameof(request), request), (nameof(scenario), scenario));

        // Act
        var exception = await Record.ExceptionAsync(async () => result = await handler.Handle(request, CancellationToken.None));

        WriteOutput("Act result", (nameof(result), result), (nameof(exception), exception));

        // Assert
        switch (scenario)
        {
            case "success":
                exception.Should().BeNull();
                file.SavedContent.Should().Be(text);
                file.SavedRevision.Should().Be(1);
                result.Should().BeEquivalentTo(new
                {
                    request.FileId, request.BatchId, request.BaseRevision, Revision = 1L, request.ChangeSets
                });
                break;
            case "missing": exception.Should().BeOfType<NotFoundException>(); break;
            case "forbidden": exception.Should().BeOfType<NotFoundException>(); break;
            case "stale": exception.Should().BeOfType<ConflictException>(); break;
        }

        if (scenario != "success")
            file.SavedRevision.Should().Be(0);
    }

    [Theory]
    [InlineData(UserRole.Instructor)]
    [InlineData(UserRole.Admin)]
    public async Task Handle_LiveLecture_LoadsLectureAndSavesChanges(UserRole role)
    {
        // Arrange
        var scope = new AcademicReadScope(Fixture.Create<Guid>(), role, Fixture.Create<Guid>());
        var now = DateTimeOffset.UtcNow;
        var lecture = new Lecture(Fixture.Create<Guid>(), "Lecture", now);
        lecture.Start(now);

        var file = new LectureFile(lecture.Id, "main.cpp", ProgrammingLanguage.Cpp);
        typeof(LectureFile).GetProperty(nameof(LectureFile.Lecture))!.SetValue(file, lecture);

        var request = new SaveChangesCommand
        {
            FileId = file.Id,
            BatchId = Fixture.Create<Guid>(),
            BaseRevision = 0,
            ChangeSets = [new() { Changes = [new() { RangeOffset = 0, RangeLength = 0, Text = "x" }] }]
        };

        var repository = new Mock<ILectureFileRepository>();
        repository.Setup(service => service.GetAccessibleAsync(file.Id, scope, true, CancellationToken.None))
            .ReturnsAsync(file);

        var access = Mock.Of<IAcademicAccess>(a => a.CurrentScope() == scope);
        var handler = new SaveChangesCommandHandler(access, repository.Object);

        WriteOutput("Arranged input", (nameof(scope), scope), (nameof(request), request));

        // Act
        var result = await handler.Handle(request, CancellationToken.None);
        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.LectureId.Should().Be(lecture.Id);
        file.SavedContent.Should().Be("x");
        repository.Verify(service => service.GetAccessibleAsync(file.Id, scope, true, CancellationToken.None), Times.Once);
    }

    #endregion
}
