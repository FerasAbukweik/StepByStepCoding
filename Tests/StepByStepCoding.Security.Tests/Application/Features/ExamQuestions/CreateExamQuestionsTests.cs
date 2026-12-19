using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Features.ExamQuestions.Commands.CreateExamQuestions;
using StepByStepCoding.Application.Features.ExamQuestions.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Security.Tests.Application.Features.ExamQuestions;

public sealed class CreateExamQuestionsTests(ITestOutputHelper output) : TestBase(output)
{
    #region Validation

    [Fact]
    public void Validate_RejectsEmptyBatch()
    {
        // Arrange
        var request = new CreateExamQuestionsCommand { ExamId = Fixture.Create<Guid>(), Questions = [] };
        WriteOutput("Arranged input", (nameof(request), request));

        // Act
        var result = new CreateExamQuestionsCommandValidator().Validate(request);
        WriteOutput("Act result", (nameof(result), result.Errors));

        // Assert
        result.Errors.Should().Contain(error => error.PropertyName == "Questions");
    }

    [Fact]
    public void Validate_ReportsDuplicateOrderAndErrorsOnDifferentRows()
    {
        // Arrange
        var request = new CreateExamQuestionsCommand
        {
            ExamId = Fixture.Create<Guid>(),
            Questions = [Question(1, title: " "), Question(1, score: 0)]
        };
        WriteOutput("Arranged input", (nameof(request), request));

        // Act
        var result = new CreateExamQuestionsCommandValidator().Validate(request);
        WriteOutput("Act result", (nameof(result), result.Errors));

        // Assert
        result.Errors.Select(error => error.PropertyName).Should()
            .BeEquivalentTo("Questions", "Questions[0].Title", "Questions[1].MaxScore");
    }

    #endregion

    #region Creation

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Handle_OnlyAddsTheBatchToDraftExams(bool published)
    {
        // Arrange
        var scope = Fixture.Create<AcademicReadScope>();
        var start = Fixture.Create<DateTimeOffset>();
        var exam = new Exam(Fixture.Create<Guid>(), "Exam", null, start, start.AddHours(1), 30);
        if (published)
            exam.Publish(1, start);

        var request = new CreateExamQuestionsCommand
        {
            ExamId = exam.Id,
            Questions = [Question(0), Question(1)]
        };

        var repository = new Mock<IExamQuestionRepository>();
        var exams = new Mock<IExamRepository>();
        exams.Setup(r => r.GetForManagementAsync(exam.Id, scope, true, CancellationToken.None)).ReturnsAsync(exam);
        var access = Mock.Of<IAcademicAccess>(a => a.CurrentScope() == scope);
        var handler = new CreateExamQuestionsCommandHandler(repository.Object, access, exams.Object);
        Guid[]? ids = null;
        WriteOutput("Arranged input", (nameof(request), request), (nameof(published), published));

        // Act
        var error = await Record.ExceptionAsync(async () => ids = await handler.Handle(request, CancellationToken.None));
        WriteOutput("Act result", (nameof(ids), ids), (nameof(error), error));

        // Assert
        exams.Verify(r => r.GetForManagementAsync(exam.Id, scope, true, CancellationToken.None), Times.Once);
        if (published)
        {
            error.Should().BeOfType<BusinessRuleException>();
            repository.VerifyNoOtherCalls();
            return;
        }

        error.Should().BeNull();
        ids.Should().HaveCount(2).And.OnlyHaveUniqueItems();
        repository.Verify(r => r.AddRange(It.Is<IEnumerable<ExamQuestion>>(items =>
            items.All(item => item.ExamId == exam.Id) &&
            items.Select(item => item.Id).SequenceEqual(ids!) &&
            items.Select(item => item.Title).SequenceEqual(request.Questions.Select(q => q.Title)))), Times.Once);
        repository.VerifyNoOtherCalls();
    }

    #endregion

    private ExamQuestionInputDTO Question(int order, string? title = null, decimal score = 10) => new()
    {
        Title = title ?? Fixture.Create<string>(),
        Description = Fixture.Create<string>(),
        DisplayOrder = order,
        MaxScore = score
    };
}
