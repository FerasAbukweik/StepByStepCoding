using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Persistence.ExtensionMethods;

namespace StepByStepCoding.Security.Tests.Infrastructure;

public sealed class AcademicQueryTests(ITestOutputHelper output) : TestBase(output)
{
    #region Section access

    [Theory]
    [InlineData(UserRole.Admin, false, false, true, true)]
    [InlineData(UserRole.Instructor, true, false, true, true)]
    [InlineData(UserRole.Instructor, false, true, false, false)]
    [InlineData(UserRole.Student, false, true, true, false)]
    [InlineData(UserRole.Student, false, false, false, false)]
    public void Section_SeparatesReadAndManagement(UserRole role, bool assigned, bool active, bool canRead, bool canManage)
    {
        // Arrange
        var scope = new AcademicReadScope(Fixture.Create<Guid>(), role, Fixture.Create<Guid>());
        var section = new Section(Fixture.Create<Guid>(), assigned ? scope.UserId : Fixture.Create<Guid>(), "A", new TimeOnly(10, 0), [DaysEnum.Sunday]);
        var enrollment = new Enrollment(section.Id, scope.UserId);
        enrollment.Update(active);
        section.Enrollments.Add(enrollment);
        section.Enrollments.Add(new Enrollment(section.Id, Fixture.Create<Guid>()));
        var sections = new[] { section }.AsQueryable();

        WriteOutput("Arranged input", (nameof(scope), scope), (nameof(assigned), assigned), (nameof(active), active));

        // Act
        var read = sections.VisibleTo(scope).Any();
        var manage = sections.VisibleTo(scope, forManagement: true).Any();

        WriteOutput("Act result", (nameof(read), read), (nameof(manage), manage));

        // Assert
        read.Should().Be(canRead);
        manage.Should().Be(canManage);
    }

    #endregion

    #region Exams and attempts

    [Theory]
    [InlineData(false, true, true, false)]
    [InlineData(true, false, true, false)]
    [InlineData(true, true, false, false)]
    [InlineData(true, true, true, true)]
    public void Questions_RequirePublishedExamActiveEnrollmentAndStartTime(
        bool published, bool active, bool started, bool allowed)
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var scope = new AcademicReadScope(Fixture.Create<Guid>(), UserRole.Student, Fixture.Create<Guid>());
        var section = new Section(Fixture.Create<Guid>(), Fixture.Create<Guid>(), "A", new TimeOnly(10, 0), [DaysEnum.Sunday]);
        var enrollment = new Enrollment(section.Id, scope.UserId);
        enrollment.Update(active);
        section.Enrollments.Add(enrollment);

        var exam = new Exam(section.Id, "Exam", null, started ? now.AddMinutes(-5) : now.AddMinutes(5), now.AddHours(1), 30);
        if (published)
            exam.Publish(1, now);

        var question = new ExamQuestion(exam.Id, "Title", "Code", null, 10, 1);
        typeof(Exam).GetProperty(nameof(Exam.Section))!.SetValue(exam, section);
        typeof(ExamQuestion).GetProperty(nameof(ExamQuestion.Exam))!.SetValue(question, exam);

        WriteOutput("Arranged input", (nameof(published), published), (nameof(active), active), (nameof(started), started));

        // Act
        var visible = new[] { question }.AsQueryable().VisibleTo(scope).Any();

        WriteOutput("Act result", (nameof(visible), visible));

        // Assert
        visible.Should().Be(allowed);
    }

    [Theory]
    [InlineData(UserRole.Student, true, true)]
    [InlineData(UserRole.Student, false, false)]
    [InlineData(UserRole.Admin, true, false)]
    [InlineData(UserRole.Instructor, true, false)]
    public void Attempt_OnlyOwnerCanSubmitOrFinish(UserRole role, bool owner, bool allowed)
    {
        // Arrange
        var scope = new AcademicReadScope(Fixture.Create<Guid>(), role, Fixture.Create<Guid>());
        var studentId = owner ? scope.UserId : Fixture.Create<Guid>();
        var now = DateTimeOffset.UtcNow;
        var attempt = new ExamAttempt(Fixture.Create<Guid>(), studentId, now, now.AddHours(1));

        WriteOutput("Arranged input", (nameof(scope), scope), (nameof(studentId), studentId));

        // Act
        var result = new[] { attempt }.AsQueryable().OwnedByStudent(scope).Any();

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().Be(allowed);
    }

    #endregion

    #region File access

    [Theory]
    [InlineData(UserRole.Admin, false, false, LectureStatus.Scheduled, true)]
    [InlineData(UserRole.Instructor, true, false, LectureStatus.Scheduled, true)]
    [InlineData(UserRole.Instructor, false, true, LectureStatus.Live, false)]
    [InlineData(UserRole.Student, false, true, LectureStatus.Scheduled, false)]
    [InlineData(UserRole.Student, false, true, LectureStatus.Live, true)]
    [InlineData(UserRole.Student, false, true, LectureStatus.Ended, true)]
    [InlineData(UserRole.Student, false, false, LectureStatus.Live, false)]
    public void LectureFile_ChecksAssignmentEnrollmentAndStatus(UserRole role, bool assigned, bool enrolled,
        LectureStatus status, bool allowed)
    {
        // Arrange
        var scope = new AcademicReadScope(Fixture.Create<Guid>(), role, Fixture.Create<Guid>());
        var section = new Section(Fixture.Create<Guid>(), assigned ? scope.UserId : Fixture.Create<Guid>(), "A", new TimeOnly(10, 0), [DaysEnum.Sunday]);
        if (enrolled)
            section.Enrollments.Add(new Enrollment(section.Id, scope.UserId));

        var now = DateTimeOffset.UtcNow;
        var lecture = new Lecture(section.Id, "Lecture");
        if (status != LectureStatus.Scheduled)
            lecture.Start(now);
        if (status == LectureStatus.Ended)
            lecture.End(now);

        var file = new LectureFile(lecture.Id, "a.cpp", ProgrammingLanguage.Cpp);
        typeof(Lecture).GetProperty(nameof(Lecture.Section))!.SetValue(lecture, section);
        typeof(LectureFile).GetProperty(nameof(LectureFile.Lecture))!.SetValue(file, lecture);
        var files = new[] { file }.AsQueryable();

        WriteOutput("Arranged input", (nameof(role), role), (nameof(status), status), (nameof(enrolled), enrolled));

        // Act
        var read = files.VisibleTo(scope).Any();
        var manage = files.VisibleTo(scope, forManagement: true).Any();

        WriteOutput("Act result", (nameof(read), read), (nameof(manage), manage));

        // Assert
        read.Should().Be(allowed);
        manage.Should().Be(allowed && role != UserRole.Student);
    }

    [Theory]
    [InlineData(UserRole.Student)]
    [InlineData(UserRole.Instructor)]
    [InlineData(UserRole.Admin)]
    public void Workspace_OnlyOwnerCanReadOrEdit(UserRole role)
    {
        // Arrange
        var scope = new AcademicReadScope(Fixture.Create<Guid>(), role, Fixture.Create<Guid>());
        var own = new WorkspaceFile(scope.UserId);
        var files = new[] { own, new WorkspaceFile(Fixture.Create<Guid>()) }.AsQueryable();

        WriteOutput("Arranged input", (nameof(scope), scope), ("fileId", own.Id));

        // Act
        var visibleIds = files.VisibleTo(scope).Select(file => file.Id).ToArray();

        WriteOutput("Act result", (nameof(visibleIds), visibleIds));

        // Assert
        visibleIds.Should().Equal(own.Id);
    }

    #endregion
}
