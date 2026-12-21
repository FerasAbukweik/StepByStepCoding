using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Security.Tests.Domain
{
    public sealed class AcademicEntityTests : TestBase
    {
        public AcademicEntityTests(ITestOutputHelper output) : base(output) { }

        #region Multiple validation errors

        [Fact]
        public void Exam_UpdateWithInvalidFields_ReportsAllErrorsWithoutChangingTheExam()
        {
            // Arrange
            var now = DateTimeOffset.UtcNow;
            var exam = new Exam(Fixture.Create<Guid>(), "Original", null, now, now.AddHours(1), 60);
            var version = exam.Version;

            WriteOutput("Arranged input", ("title", ""), ("instructionsLength", 8001), ("duration", 0), ("deadline", now));

            // Act
            var error = Record.Exception(() => exam.Update("", new string('x', 8001), now, now, 0));

            WriteOutput("Act result", (nameof(error), error));

            // Assert
            error.Should().BeOfType<BusinessRuleException>().Which.Message.Should()
                .ContainAll("deadline", "duration", "Title", "Instructions");
            exam.Title.Should().Be("Original");
            exam.Version.Should().Be(version);
        }

        [Fact]
        public void Section_InvalidUpdate_DoesNotChangeInstructor()
        {
            // Arrange
            var instructorId = Fixture.Create<Guid>();
            var start = new TimeOnly(10, 0);
            DaysEnum[] days = [DaysEnum.Sunday, DaysEnum.Tuesday];
            var section = new Section(Fixture.Create<Guid>(), instructorId, "A", start, days);

            WriteOutput("Arranged input", (nameof(instructorId), instructorId), ("name", ""));

            // Act
            var error = Record.Exception(() => section.Update(Fixture.Create<Guid>(), "", start, days));

            WriteOutput("Act result", (nameof(error), error));

            // Assert
            error.Should().BeOfType<BusinessRuleException>();
            section.InstructorId.Should().Be(instructorId);
        }

        #endregion

        #region Courses

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void Course_WithMissingName_Throws(string? name)
        {
            // Arrange
            WriteOutput("Arranged input", (nameof(name), name));

            // Act
            var result = Record.Exception(() => new Course(name!));

            WriteOutput("Act result", (nameof(result), result));

            // Assert
            result.Should().BeOfType<BusinessRuleException>();
        }

        [Fact]
        public void Course_Update_TrimsNameAndChangesVersion()
        {
            // Arrange
            var course = new Course(Fixture.Create<string>());
            var version = course.Version;
            var name = Fixture.Create<string>();

            WriteOutput("Arranged input", (nameof(name), name), (nameof(version), version));

            // Act
            course.Update($" {name} ");

            WriteOutput("Act result", (nameof(course), course));

            // Assert
            course.Name.Should().Be(name);
            course.Version.Should().NotBe(version);
            course.Id.Version.Should().Be(7);
        }

        #endregion

        #region Lectures

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Lecture_Delete_RequiresScheduledStatus(bool started)
        {
            // Arrange
            var now = DateTimeOffset.UtcNow;
            var lecture = new Lecture(Fixture.Create<Guid>(), Fixture.Create<string>());
            if (started)
                lecture.Start(now);

            WriteOutput("Arranged input", ("Status", lecture.Status));

            // Act
            var error = Record.Exception(lecture.EnsureCanDelete);

            WriteOutput("Act result", (nameof(error), error));

            // Assert
            if (started)
                error.Should().BeOfType<BusinessRuleException>();
            else
                error.Should().BeNull();
        }

        [Fact]
        public void Lecture_StartAndEnd_ChangesStatusAndStoresUtcDates()
        {
            // Arrange
            var now = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(3));
            var lecture = new Lecture(Fixture.Create<Guid>(), Fixture.Create<string>());

            WriteOutput("Arranged input", (nameof(now), now), (nameof(lecture), lecture));

            // Act
            lecture.Start(now);
            lecture.End(now.AddHours(1));

            WriteOutput("Act result", (nameof(lecture), lecture));

            // Assert
            lecture.Status.Should().Be(LectureStatus.Ended);
            lecture.StartedAt.Should().Be(now);
            lecture.EndedAt.Should().Be(now.AddHours(1));
            lecture.StartedAt!.Value.Offset.Should().Be(TimeSpan.Zero);
        }

        [Fact]
        public void Lecture_EndBeforeStart_Throws()
        {
            // Arrange
            var lecture = new Lecture(Fixture.Create<Guid>(), Fixture.Create<string>());
            var now = DateTimeOffset.UtcNow;

            WriteOutput("Arranged input", (nameof(lecture), lecture), (nameof(now), now));

            // Act
            var result = Record.Exception(() => lecture.End(now));

            WriteOutput("Act result", (nameof(result), result));

            // Assert
            result.Should().BeOfType<BusinessRuleException>();
            lecture.Status.Should().Be(LectureStatus.Scheduled);
        }

        #endregion

        #region Exams and attempts

        [Theory]
        [InlineData(-1, false)]
        [InlineData(0, true)]
        [InlineData(30, false)]
        public void Exam_StartAttempt_RespectsExamWindowAndDeadline(int offsetMinutes, bool allowed)
        {
            // Arrange
            var start = DateTimeOffset.UtcNow;
            var exam = new Exam(Fixture.Create<Guid>(), Fixture.Create<string>(), null, start, start.AddMinutes(30), 60);
            exam.Publish(1, start);
            var studentId = Fixture.Create<Guid>();
            var now = start.AddMinutes(offsetMinutes);

            WriteOutput("Arranged input", (nameof(studentId), studentId), (nameof(now), now), ("Deadline", exam.Deadline));

            // Act
            ExamAttempt? attempt = null;
            var error = Record.Exception(() => attempt = exam.StartAttempt(studentId, now));

            WriteOutput("Act result", (nameof(attempt), attempt), (nameof(error), error));

            // Assert
            if (allowed)
            {
                error.Should().BeNull();
                attempt!.ExpiresAt.Should().Be(exam.Deadline);
                attempt.StudentId.Should().Be(studentId);
            }
            else
                error.Should().BeOfType<BusinessRuleException>();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(1441)]
        public void Exam_WithInvalidDuration_Throws(int duration)
        {
            // Arrange
            var id = Fixture.Create<Guid>();
            var title = Fixture.Create<string>();
            var now = DateTimeOffset.UtcNow;

            WriteOutput("Arranged input", (nameof(id), id), (nameof(title), title), (nameof(duration), duration));

            // Act
            var result = Record.Exception(() => new Exam(id, title, null, now, now.AddHours(2), duration));

            WriteOutput("Act result", (nameof(result), result));

            // Assert
            result.Should().BeOfType<BusinessRuleException>();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void Exam_Publish_RequiresQuestions(int questionCount)
        {
            // Arrange
            var now = DateTimeOffset.UtcNow;
            var exam = new Exam(Fixture.Create<Guid>(), Fixture.Create<string>(), null, now, now.AddHours(2), 60);

            WriteOutput("Arranged input", (nameof(questionCount), questionCount), (nameof(exam), exam));

            // Act
            var result = Record.Exception(() => exam.Publish(questionCount, now));

            WriteOutput("Act result", (nameof(result), result), (nameof(exam), exam));

            // Assert
            if (questionCount == 0)
                result.Should().BeOfType<BusinessRuleException>();
            else
                result.Should().BeNull();

            exam.Status.Should().Be(questionCount == 0 ? ExamStatus.Draft : ExamStatus.Published);
        }

        [Theory]
        [InlineData(30, AttemptStatus.Submitted)]
        [InlineData(60, AttemptStatus.Expired)]
        public void Attempt_Finish_UsesItsExpiration(int minutes, AttemptStatus expected)
        {
            // Arrange
            var now = DateTimeOffset.UtcNow;
            var attempt = new ExamAttempt(Fixture.Create<Guid>(), Fixture.Create<Guid>(), now, now.AddMinutes(60));

            WriteOutput("Arranged input", (nameof(attempt), attempt), (nameof(minutes), minutes));

            // Act
            attempt.Finish(now.AddMinutes(minutes));

            WriteOutput("Act result", (nameof(attempt), attempt));

            // Assert
            attempt.Status.Should().Be(expected);
        }

        #endregion

        #region Submissions and files

        [Theory]
        [InlineData(-1)]
        [InlineData(11)]
        public void Submission_Grade_RejectsMarksOutsideQuestionRange(int score)
        {
            // Arrange
            var now = DateTimeOffset.UtcNow;
            var reviewer = Fixture.Create<Guid>();
            var submission = new Submission(Fixture.Create<Guid>(), Fixture.Create<Guid>(), Fixture.Create<string>(), ProgrammingLanguage.Python, now);

            WriteOutput("Arranged input", (nameof(score), score), (nameof(submission), submission));

            // Act
            var result = Record.Exception(() => submission.Grade(score, 10, null, reviewer, now));

            WriteOutput("Act result", (nameof(result), result));

            // Assert
            result.Should().BeOfType<BusinessRuleException>();
            submission.Score.Should().BeNull();
        }

        [Fact]
        public void Submission_Grade_StoresMarkFeedbackAndReviewer()
        {
            // Arrange
            var now = DateTimeOffset.UtcNow;
            var reviewer = Fixture.Create<Guid>();
            var feedback = Fixture.Create<string>();
            var submission = new Submission(Fixture.Create<Guid>(), Fixture.Create<Guid>(), Fixture.Create<string>(), ProgrammingLanguage.Python, now);

            WriteOutput("Arranged input", (nameof(reviewer), reviewer), (nameof(feedback), feedback));

            // Act
            submission.Grade(9.5m, 10, feedback, reviewer, now.AddMinutes(1));

            WriteOutput("Act result", (nameof(submission), submission));

            // Assert
            submission.Score.Should().Be(9.5m);
            submission.Feedback.Should().Be(feedback);
            submission.ReviewedBy.Should().Be(reviewer);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void File_Update_OnlySuccessfulChangesAdvanceRevision(bool workspace)
        {
            // Arrange
            CodeFile file = workspace
                ? new WorkspaceFile(Fixture.Create<Guid>())
                : new LectureFile(Fixture.Create<Guid>(), "main.cpp", ProgrammingLanguage.Cpp);
            var content = Fixture.Create<string>();

            WriteOutput("Arranged input", (nameof(file), file), (nameof(content), content));

            // Act
            file.Update(file.FileName, file.Language, content);
            file.Update("updated.cpp", file.Language, content);
            var version = file.Version;
            var error = Record.Exception(() => file.Update("", file.Language, ""));

            WriteOutput("Act result", (nameof(file), file), (nameof(error), error));

            // Assert
            error.Should().BeOfType<BusinessRuleException>();
            file.SavedRevision.Should().Be(2);
            file.Version.Should().Be(version);
            file.SavedContent.Should().Be(content);
        }

        #endregion
    }
}
