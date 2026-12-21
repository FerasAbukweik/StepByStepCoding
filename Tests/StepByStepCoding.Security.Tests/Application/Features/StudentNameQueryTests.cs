using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Features.Enrollments.Queries.GetEnrollmentDetail;
using StepByStepCoding.Application.Features.ExamAttempts.Queries.GetExamAttemptDetail;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Security.Tests.Application.Features;

public sealed class StudentNameQueryTests(ITestOutputHelper output) : TestBase(output)
{
    #region Student names

    [Fact]
    public async Task EnrollmentDetail_IncludesEnrolledStudentName()
    {
        // Arrange
        var enrollment = new Enrollment(Fixture.Create<Guid>(), Fixture.Create<Guid>());
        var request = new GetEnrollmentDetailQuery { Id = enrollment.Id };
        var scope = Fixture.Create<AcademicReadScope>();
        var name = Fixture.Create<string>();
        var repository = new Mock<IEnrollmentRepository>();
        repository.Setup(r => r.GetVisibleAsync(request.Id, scope, CancellationToken.None)).ReturnsAsync(enrollment);
        var handler = new GetEnrollmentDetailQueryHandler(
            Mock.Of<IAcademicAccess>(access => access.CurrentScope() == scope),
            DirectoryWith(enrollment.StudentId, name),
            repository.Object);

        WriteOutput("Arranged input", (nameof(enrollment), enrollment), (nameof(name), name));

        // Act
        var result = await handler.Handle(request, CancellationToken.None);
        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.StudentId.Should().Be(enrollment.StudentId);
        result.StudentName.Should().Be(name);
    }

    [Fact]
    public async Task AttemptDetail_IncludesAttemptOwnerName()
    {
        // Arrange
        var start = Fixture.Create<DateTimeOffset>();
        var attempt = new ExamAttemptResult
        {
            Id = Fixture.Create<Guid>(),
            Version = Fixture.Create<Guid>(),
            ExamId = Fixture.Create<Guid>(),
            StudentId = Fixture.Create<Guid>(),
            StartedAt = start,
            ExpiresAt = start.AddHours(1),
            Status = AttemptStatus.InProgress,
            Mark = 15.5m,
            SubmissionsCount = 3,
            GradedCount = 2
        };
        var request = new GetExamAttemptDetailQuery { Id = attempt.Id };
        var scope = Fixture.Create<AcademicReadScope>();
        var name = Fixture.Create<string>();
        var repository = new Mock<IExamAttemptRepository>();
        repository.Setup(r => r.GetVisibleAsync(request.Id, scope, CancellationToken.None)).ReturnsAsync(attempt);
        var handler = new GetExamAttemptDetailQueryHandler(
            Mock.Of<IAcademicAccess>(access => access.CurrentScope() == scope),
            DirectoryWith(attempt.StudentId, name),
            repository.Object);

        WriteOutput("Arranged input", (nameof(attempt), attempt), (nameof(name), name));

        // Act
        var result = await handler.Handle(request, CancellationToken.None);
        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.StudentId.Should().Be(attempt.StudentId);
        result.StudentName.Should().Be(name);
        result.Mark.Should().Be(15.5m);
        result.SubmissionsCount.Should().Be(3);
        result.GradedCount.Should().Be(2);
    }

    #endregion

    private static IUserDirectory DirectoryWith(Guid studentId, string name)
    {
        var users = new Mock<IUserDirectory>();
        users.Setup(service => service.GetNames(
                It.Is<IEnumerable<Guid>>(ids => ids.Single() == studentId), CancellationToken.None))
            .ReturnsAsync(new Dictionary<Guid, string> { [studentId] = name });

        return users.Object;
    }
}
