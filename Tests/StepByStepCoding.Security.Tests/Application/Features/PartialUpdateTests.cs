using System.Text.Json;
using System.Linq.Expressions;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Enrollments.Commands.UpdateEnrollment;
using StepByStepCoding.Application.Features.ExamQuestions.Commands.UpdateExamQuestion;
using StepByStepCoding.Application.Features.Exams.Commands.UpdateExam;
using StepByStepCoding.Application.Features.Files.Commands.UpdateLectureFile;
using StepByStepCoding.Application.Features.Lectures.Commands.UpdateLecture;
using StepByStepCoding.Application.Features.Sections.Commands.UpdateSection;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Domain.Exceptions;
using StepByStepCoding.DTOs.ExamQuestions;
using StepByStepCoding.DTOs.Exams;

namespace StepByStepCoding.Security.Tests.Application.Features;

public sealed class PartialUpdateTests(ITestOutputHelper output) : TestBase(output)
{
    #region Validation

    [Fact]
    public void Validate_OnlyChecksProvidedFields()
    {
        // Arrange
        var id = Fixture.Create<Guid>();
        var version = Fixture.Create<Guid>();
        WriteOutput("Arranged input", (nameof(id), id), (nameof(version), version));

        // Act
        var results = new[]
        {
            new UpdateSectionCommandValidator().Validate(new UpdateSectionCommand { Id = id, Version = version, Name = "A" }),
            new UpdateLectureCommandValidator().Validate(new UpdateLectureCommand { Id = id, Version = version, Title = "Title" }),
            new UpdateLectureFileCommandValidator().Validate(new UpdateLectureFileCommand { Id = id, Version = version, SavedContent = "" }),
            new UpdateExamCommandValidator().Validate(new UpdateExamCommand { Id = id, Version = version, DurationMinutes = 30 }),
            new UpdateExamQuestionCommandValidator().Validate(new UpdateExamQuestionCommand
            {
                Id = id, ExamId = Fixture.Create<Guid>(), Version = version, DisplayOrder = 0
            })
        };
        WriteOutput("Act result", ("Errors", results.SelectMany(result => result.Errors)));

        // Assert
        results.Should().OnlyContain(result => result.IsValid);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Deserialize_DistinguishesOmittedTextFromExplicitClear(bool clear)
    {
        // Arrange
        var version = Fixture.Create<Guid>();
        var examId = Fixture.Create<Guid>();
        var json = clear
            ? JsonSerializer.Serialize(new { version, examId, instructions = (string?)null, imagePath = (string?)null })
            : JsonSerializer.Serialize(new { version, examId });
        WriteOutput("Arranged input", (nameof(json), json));

        // Act
        var exam = JsonSerializer.Deserialize<UpdateExamDTO>(json, JsonSerializerOptions.Web)!;
        var question = JsonSerializer.Deserialize<UpdateExamQuestionDTO>(json, JsonSerializerOptions.Web)!;
        WriteOutput("Act result", (nameof(exam), exam), (nameof(question), question));

        // Assert
        exam.Instructions.Should().Be(clear ? "" : null);
        question.ImagePath.Should().Be(clear ? "" : null);
    }

    #endregion

    #region Handlers

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UpdateExam_MergesDeadlineWithStoredStart(bool valid)
    {
        // Arrange
        var scope = Fixture.Create<AcademicReadScope>();
        var start = Fixture.Create<DateTimeOffset>();
        var exam = new Exam(Fixture.Create<Guid>(), "Title", "Notes", start, start.AddHours(1), 30);
        var request = new UpdateExamCommand
        {
            Id = exam.Id, Version = exam.Version, Deadline = start.AddHours(valid ? 2 : -1)
        };
        var repository = new Mock<IExamRepository>();
        repository.Setup(r => r.GetForManagementAsync(exam.Id, scope, true, CancellationToken.None)).ReturnsAsync(exam);
        var handler = new UpdateExamCommandHandler(repository.Object, Mock.Of<IAcademicAccess>(a => a.CurrentScope() == scope));
        WriteOutput("Arranged input", (nameof(request), request), (nameof(exam), exam));

        // Act
        var error = await Record.ExceptionAsync(() => handler.Handle(request, CancellationToken.None));
        WriteOutput("Act result", (nameof(error), error), (nameof(exam), exam));

        // Assert
        if (valid)
            error.Should().BeNull();
        else
            error.Should().BeOfType<BusinessRuleException>();

        exam.Deadline.Should().Be(start.AddHours(valid ? 2 : 1));
        exam.Instructions.Should().Be("Notes");
        exam.Title.Should().Be("Title");
        exam.DurationMinutes.Should().Be(30);
        exam.StartsAt.Should().Be(start);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(false)]
    public async Task UpdateEnrollment_DistinguishesOmittedStatusFromFalse(bool? active)
    {
        // Arrange
        var scope = Fixture.Create<AcademicReadScope>();
        var enrollment = new Enrollment(Fixture.Create<Guid>(), Fixture.Create<Guid>());
        var request = new UpdateEnrollmentCommand { Id = enrollment.Id, Version = enrollment.Version, Active = active };
        var repository = new Mock<IEnrollmentRepository>();
        repository.Setup(r => r.GetForManagementAsync(enrollment.Id, scope, true, CancellationToken.None)).ReturnsAsync(enrollment);
        var handler = new UpdateEnrollmentCommandHandler(repository.Object, Mock.Of<IAcademicAccess>(a => a.CurrentScope() == scope));
        WriteOutput("Arranged input", (nameof(request), request));

        // Act
        await handler.Handle(request, CancellationToken.None);
        WriteOutput("Act result", (nameof(enrollment), enrollment));

        // Assert
        enrollment.Status.Should().Be(active is false ? EnrollmentStatus.Inactive : EnrollmentStatus.Active);
        (enrollment.Version == request.Version).Should().Be(active is null);
    }

    [Fact]
    public async Task UpdateQuestion_RejectsDifferentExam()
    {
        // Arrange
        var scope = Fixture.Create<AcademicReadScope>();
        var question = new ExamQuestion(Fixture.Create<Guid>(), "Title", "Description", null, 5, 1);
        var request = new UpdateExamQuestionCommand
        {
            Id = question.Id, ExamId = Fixture.Create<Guid>(), Version = question.Version, MaxScore = 10
        };
        var repository = new Mock<IExamQuestionRepository>();
        repository.Setup(r => r.GetForManagementAsync(question.Id, scope, true,
            It.IsAny<Expression<Func<ExamQuestion, object?>>?[]?>(), CancellationToken.None)).ReturnsAsync(question);
        var handler = new UpdateExamQuestionCommandHandler(repository.Object, Mock.Of<IAcademicAccess>(a => a.CurrentScope() == scope));
        WriteOutput("Arranged input", (nameof(request), request));

        // Act
        var error = await Record.ExceptionAsync(() => handler.Handle(request, CancellationToken.None));
        WriteOutput("Act result", (nameof(error), error));

        // Assert
        error.Should().BeOfType<NotFoundException>();
        question.MaxScore.Should().Be(5);
    }

    #endregion
}
