using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.Submissions.Commands.SubmitCode;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Security.Tests.Application.Features.Submissions;

public sealed class SubmitCodeCommandHandlerTests(ITestOutputHelper output) : TestBase(output)
{
    #region Question membership

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Handle_OnlyAcceptsQuestionsFromTheAttemptExam(bool belongsToExam)
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var scope = new AcademicReadScope(Fixture.Create<Guid>(), UserRole.Student, Fixture.Create<Guid>());
        var exam = new Exam(Fixture.Create<Guid>(), "Exam", null, now.AddMinutes(-5), now.AddHours(1), 60);
        exam.Publish(1, now);

        var attempt = new ExamAttempt(exam.Id, scope.UserId, now, now.AddMinutes(30));
        typeof(ExamAttempt).GetProperty(nameof(ExamAttempt.Exam))!.SetValue(attempt, exam);

        var request = Fixture.Build<SubmitCodeCommand>()
            .With(command => command.AttemptId, attempt.Id)
            .With(command => command.Language, ProgrammingLanguage.Python)
            .Create();

        var submissions = new Mock<ISubmissionRepository>();
        var attempts = new Mock<IExamAttemptRepository>(MockBehavior.Strict);
        attempts.Setup(repo => repo.GetForSubmissionAsync(attempt.Id, request.QuestionId, scope, CancellationToken.None))
            .ReturnsAsync((attempt, belongsToExam));

        var access = Mock.Of<IAcademicAccess>(service => service.CurrentScope() == scope);
        var clock = Mock.Of<TimeProvider>(provider => provider.GetUtcNow() == now);
        var handler = new SubmitCodeCommandHandler(submissions.Object, attempts.Object, access, clock);

        WriteOutput("Arranged input", (nameof(request), request), (nameof(belongsToExam), belongsToExam));

        // Act
        var error = await Record.ExceptionAsync(() => handler.Handle(request, CancellationToken.None));

        WriteOutput("Act result", (nameof(error), error));

        // Assert
        if (belongsToExam)
            error.Should().BeNull();
        else
            error.Should().BeOfType<BusinessRuleException>();

        attempts.Verify(repo => repo.GetForSubmissionAsync(attempt.Id, request.QuestionId, scope, CancellationToken.None), Times.Once);
        submissions.Verify(repo => repo.Add(It.IsAny<Submission>()), belongsToExam ? Times.Once() : Times.Never());
    }

    #endregion
}
