using FluentValidation;
using StepByStepCoding.Application.DTOs.Realtime;
using StepByStepCoding.Application.Services;

namespace StepByStepCoding.Security.Tests.Application.Services;

public sealed class CodeEditApplicatorTests : TestBase
{
    public CodeEditApplicatorTests(ITestOutputHelper output) : base(output) { }

    #region Valid edits

    [Fact]
    public void Apply_WithMultipleOffsets_UsesOriginalPositions()
    {
        // Arrange
        const string content = "abcdef";
        CodeChangeSet[] changes = [new() { Changes =
            [new CodeEdit { RangeOffset = 1, RangeLength = 1, Text = "X" },
             new CodeEdit { RangeOffset = 4, RangeLength = 1, Text = "Y" }] }];

        WriteOutput("Arranged input", (nameof(content), content), (nameof(changes), changes));

        // Act
        var result = CodeEditApplicator.Apply(content, changes);

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().Be("aXcdYf");
    }

    [Fact]
    public void Apply_MovingTextAtTheLimit_ChecksTheFinalLength()
    {
        // Arrange
        var content = "a" + new string('b', 99999);
        CodeChangeSet[] sets = [new() { Changes =
            [new() { RangeOffset = 0, RangeLength = 1, Text = "" },
             new() { RangeOffset = content.Length, RangeLength = 0, Text = "a" }] }];

        WriteOutput("Arranged input", ("length", content.Length), (nameof(sets), sets));

        // Act
        var result = CodeEditApplicator.Apply(content, sets);

        WriteOutput("Act result", ("length", result.Length), ("last", result[^1]));

        // Assert
        result.Should().Be(content[1..] + "a");
    }

    [Fact]
    public void Apply_WithSequentialEvents_UsesEachPreviousResult()
    {
        // Arrange
        var text = Fixture.Create<string>();
        CodeChangeSet[] changes =
        [
            new() { Changes = [new CodeEdit { RangeOffset = 0, RangeLength = 0, Text = text }] },
            new() { Changes = [new CodeEdit { RangeOffset = text.Length, RangeLength = 0, Text = "!" }] }
        ];

        WriteOutput("Arranged input", (nameof(text), text), (nameof(changes), changes));

        // Act
        var result = CodeEditApplicator.Apply("", changes);

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().Be(text + "!");
    }

    #endregion

    #region Invalid edits

    [Fact]
    public void Apply_ReportsAllInvalidOffsetsInOneEvent()
    {
        // Arrange
        CodeChangeSet[] changes = [new() { Changes =
            [new CodeEdit { RangeOffset = -1, RangeLength = 0, Text = "" },
             new CodeEdit { RangeOffset = 10, RangeLength = 0, Text = "" }] }];

        WriteOutput("Arranged input", (nameof(changes), changes));

        // Act
        var error = Record.Exception(() => CodeEditApplicator.Apply("abc", changes));

        WriteOutput("Act result", (nameof(error), error));

        // Assert
        error.Should().BeOfType<ValidationException>().Which.Message.Should().ContainAll("offset -1", "offset 10");
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    [InlineData(4, 0)]
    [InlineData(1, 3)]
    public void Apply_WithOutOfBoundsRange_Throws(int offset, int length)
    {
        // Arrange
        CodeChangeSet[] changes = [new() { Changes =
            [new CodeEdit { RangeOffset = offset, RangeLength = length, Text = Fixture.Create<string>() }] }];

        WriteOutput("Arranged input", (nameof(changes), changes));

        // Act
        var result = Record.Exception(() => CodeEditApplicator.Apply("abc", changes));

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().BeOfType<ValidationException>();
    }

    [Fact]
    public void Apply_WithSplitSurrogatePair_Throws()
    {
        // Arrange
        CodeChangeSet[] changes = [new() { Changes = [new CodeEdit { RangeOffset = 1, RangeLength = 0, Text = "x" }] }];

        WriteOutput("Arranged input", (nameof(changes), changes));

        // Act
        var result = Record.Exception(() => CodeEditApplicator.Apply("😀", changes));

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().BeOfType<ValidationException>();
    }

    #endregion
}
