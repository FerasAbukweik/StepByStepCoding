using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Security.Tests.Application.Features;

public sealed class LectureFileCreationTests(ITestOutputHelper output) : TestBase(output)
{
    [Fact]
    public void NewLectureFile_StartsEmptyAtRevisionZero()
    {
        // Arrange
        var lectureId = Fixture.Create<Guid>();
        var fileName = Fixture.Create<string>();
        var language = Fixture.Create<ProgrammingLanguage>();
        WriteOutput("Arranged input", (nameof(lectureId), lectureId), (nameof(fileName), fileName), (nameof(language), language));

        // Act
        var file = new LectureFile(lectureId, fileName, language);
        WriteOutput("Act result", (nameof(file), file));

        // Assert
        file.SavedContent.Should().BeEmpty();
        file.SavedRevision.Should().Be(0);
    }
}
