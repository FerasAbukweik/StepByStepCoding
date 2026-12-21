using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Features.Courses.Commands.UpdateCourse;
using StepByStepCoding.Application.Features.Sections.Commands.UpdateSection;
using StepByStepCoding.Application.Features.ExamQuestions.Commands.UpdateExamQuestion;
using StepByStepCoding.Application.Features.Exams.Queries.GetExamsList;
using StepByStepCoding.Application.Features.Files.Commands.CreateLectureFile;
using StepByStepCoding.Application.Features.Files.Commands.DeleteLectureFile;
using StepByStepCoding.Application.Features.Files.Commands.SaveChanges;
using StepByStepCoding.Application.Features.Lectures.Commands.CreateLecture;
using StepByStepCoding.Application.Features.Lectures.Commands.EndLecture;
using StepByStepCoding.Application.Features.Lectures.Commands.StartLecture;
using StepByStepCoding.Application.Features.Lectures.Commands.UpdateLecture;
using StepByStepCoding.Application.Features.Files.Commands.UpdateLectureFile;
using StepByStepCoding.Application.Features.Files.Queries.GetFileDetail;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Security.Tests.Application.Utilities;

public sealed class CacheKeyTests(ITestOutputHelper output) : TestBase(output)
{
    #region Academic queries

    [Fact]
    public void ExamPages_SeparateSectionsPageNumbersAndPageSizes()
    {
        // Arrange
        var section = Fixture.Create<Guid>();
        ICacheable[] requests =
        [
            new GetExamsListQuery { SectionId = section, Page = 1, PageSize = 20 },
            new GetExamsListQuery { SectionId = section, Page = 2, PageSize = 20 },
            new GetExamsListQuery { SectionId = section, Page = 1, PageSize = 10 },
            new GetExamsListQuery { SectionId = Fixture.Create<Guid>(), Page = 1, PageSize = 20 }
        ];

        WriteOutput("Arranged input", (nameof(section), section));

        // Act
        var keys = requests.Select(request => request.FullKey).ToArray();

        WriteOutput("Act result", (nameof(keys), keys));

        // Assert
        keys.Should().OnlyHaveUniqueItems();
        keys.Should().OnlyContain(key => key.StartsWith(CacheGroups.Exam.List + ":"));
    }

    [Fact]
    public void RelatedChanges_InvalidateParentVersionsAndProjectedNames()
    {
        // Arrange
        var question = Fixture.Create<UpdateExamQuestionCommand>();
        var course = Fixture.Create<UpdateCourseCommand>();

        WriteOutput("Arranged input", (nameof(question), question), (nameof(course), course));

        // Act
        var examGroups = question.Groups.ToArray();
        var courseGroups = course.Groups.ToArray();

        WriteOutput("Act result", (nameof(examGroups), examGroups), (nameof(courseGroups), courseGroups));

        // Assert
        examGroups.Should().BeEquivalentTo(CacheGroups.Exam.ItemAndLists(question.ExamId));
        courseGroups.Should().Contain(CacheGroups.Section.All);
        courseGroups.Should().Contain(CacheGroups.Lecture.All);
        courseGroups.Should().Contain(CacheGroups.Exam.All);
        courseGroups.Should().Contain(CacheGroups.Course.ItemAndLists(course.Id));
    }

    [Fact]
    public void SectionChanges_InvalidateOnlyAffectedProjectedGroups()
    {
        // Arrange
        var id = Fixture.Create<Guid>();
        var version = Fixture.Create<Guid>();
        var rename = new UpdateSectionCommand { Id = id, Version = version, Name = "Section B" };
        var reassign = new UpdateSectionCommand { Id = id, Version = version, InstructorId = Fixture.Create<Guid>() };
        var reschedule = new UpdateSectionCommand { Id = id, Version = version, StartTime = new TimeOnly(9, 0) };

        WriteOutput("Arranged input", (nameof(id), id));

        // Act
        var renameGroups = rename.Groups.ToArray();
        var reassignGroups = reassign.Groups.ToArray();
        var rescheduleGroups = reschedule.Groups.ToArray();

        WriteOutput("Act result", (nameof(renameGroups), renameGroups), (nameof(reassignGroups), reassignGroups), (nameof(rescheduleGroups), rescheduleGroups));

        // Assert
        renameGroups.Should().BeEquivalentTo([.. CacheGroups.Section.ItemAndLists(id), CacheGroups.Exam.All]);
        reassignGroups.Should().BeEquivalentTo([.. CacheGroups.Section.ItemAndLists(id), CacheGroups.Lecture.All, CacheGroups.Exam.All]);
        rescheduleGroups.Should().BeEquivalentTo(CacheGroups.Section.ItemAndLists(id));
    }

    #endregion

    #region File groups

    [Fact]
    public void ItemAndLists_IsolatesResourcesWithTheSameId()
    {
        // Arrange
        var id = Fixture.Create<Guid>();
        var exams = new CacheGroup("exam");
        WriteOutput("Arranged input", (nameof(id), id));

        // Act
        var groups = exams.ItemAndLists(id).ToArray();
        WriteOutput("Act result", (nameof(groups), groups));

        // Assert
        groups.Should().Equal($"exam:{id}", "exam:list");
        groups.Should().NotIntersectWith(CacheGroups.File.ItemAndLists(id));
    }

    [Fact]
    public void FileChanges_TargetTheFileAndAllListPages()
    {
        // Arrange
        var id = Fixture.Create<Guid>();
        ICacheable query = new GetFileDetailQuery { Id = id };
        ICacheable other = new GetFileDetailQuery { Id = Fixture.Create<Guid>() };
        IInvalidateCache[] commands =
        [
            Fixture.Build<UpdateLectureFileCommand>().With(item => item.Id, id).Create(),
            Fixture.Build<DeleteLectureFileCommand>().With(item => item.Id, id).Create(),
            Fixture.Build<SaveChangesCommand>().With(item => item.FileId, id).Create(),
            Fixture.Build<UpdateLectureCommand>().With(item => item.FileId, id).Create()
        ];
        WriteOutput("Arranged input", (nameof(id), id));

        // Act
        var prefixes = commands.Select(command => command.Groups.Select(group => group + ":").ToArray()).ToArray();
        WriteOutput("Act result", (nameof(prefixes), prefixes));

        // Assert
        query.FullKey.Should().Be($"file:{id}:content");
        foreach (var groups in prefixes)
        {
            groups.Should().Contain([$"file:{id}:", "file:list:"]);
            groups.Should().Contain(prefix => query.FullKey.StartsWith(prefix));
            groups.Should().NotContain(prefix => other.FullKey.StartsWith(prefix));
        }
    }

    [Fact]
    public void FileCreation_InvalidatesLectureAndLists()
    {
        // Arrange
        var create = Fixture.Create<CreateLectureFileCommand>();
        var lecture = Fixture.Create<CreateLectureCommand>();
        WriteOutput("Arranged input", (nameof(create), create), (nameof(lecture), lecture));

        // Act
        var groups = create.Groups.ToArray();
        var lectureGroups = lecture.Groups.ToArray();
        WriteOutput("Act result", (nameof(groups), groups), (nameof(lectureGroups), lectureGroups));

        // Assert
        groups.Should().BeEquivalentTo(CacheGroups.File.List, CacheGroups.Lecture.Item(create.LectureId), CacheGroups.Lecture.List);
        lectureGroups.Should().BeEquivalentTo(CacheGroups.Lecture.List, CacheGroups.File.List);
    }

    [Fact]
    public void LectureStatusChanges_InvalidateSectionLiveFlag()
    {
        // Arrange
        var id = Fixture.Create<Guid>();
        var version = Fixture.Create<Guid>();
        var start = new StartLectureCommand { Id = id, Version = version };
        var end = new EndLectureCommand { Id = id, Version = version };
        string[] expected = [.. CacheGroups.Lecture.ItemAndLists(id), CacheGroups.Section.All];

        WriteOutput("Arranged input", (nameof(id), id));

        // Act
        var startGroups = start.Groups.ToArray();
        var endGroups = end.Groups.ToArray();

        WriteOutput("Act result", (nameof(startGroups), startGroups), (nameof(endGroups), endGroups));

        // Assert
        startGroups.Should().BeEquivalentTo(expected);
        endGroups.Should().BeEquivalentTo(expected);
    }

    #endregion
}
