using StepByStepCoding.Application.Contracts.Services.Infrastructure;
using StepByStepCoding.Application.DTOs.Execution;
using StepByStepCoding.Application.Features.Files.Commands.RunFile;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Security.Tests.Application.Features.Files;

public sealed class RunFileCommandHandlerTests(ITestOutputHelper output) : TestBase(output)
{
    #region Draft execution

    [Theory]
    [InlineData(ProgrammingLanguage.Cpp, "example.cpp")]
    [InlineData(ProgrammingLanguage.Java, "Main.java")]
    [InlineData(ProgrammingLanguage.Python, "main.py")]
    public async Task Handle_RunsTheSubmittedDraft(ProgrammingLanguage language, string fileName)
    {
        // Arrange
        var request = Fixture.Build<RunFileCommand>()
            .With(item => item.Language, language)
            .With(item => item.FileName, fileName)
            .Create();
        var expected = Fixture.Create<CodeExecutionResultDTO>();
        var execution = new Mock<ICodeExecutionService>();
        execution.Setup(service => service.Execute(language, fileName, request.Code, request.Stdin, CancellationToken.None))
            .ReturnsAsync(expected);
        var handler = new RunFileCommandHandler(execution.Object);
        WriteOutput("Arranged input", (nameof(request), request));

        // Act
        var result = await handler.Handle(request, CancellationToken.None);
        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().BeSameAs(expected);
        execution.Verify(service => service.Execute(language, fileName, request.Code, request.Stdin, CancellationToken.None), Times.Once);
        execution.VerifyNoOtherCalls();
    }

    #endregion

    #region Validation

    [Theory]
    [InlineData("main.cpp", true)]
    [InlineData("Main.java", true)]
    [InlineData("my script.py", true)]
    [InlineData("../main.cpp", false)]
    [InlineData(@"folder\main.cpp", false)]
    [InlineData("", false)]
    public void Validate_RequiresAFileNameWithoutAPath(string fileName, bool valid)
    {
        // Arrange
        var request = Fixture.Build<RunFileCommand>().With(item => item.FileName, fileName).Create();
        WriteOutput("Arranged input", (nameof(request), request));

        // Act
        var result = new RunFileCommandValidator().Validate(request);
        WriteOutput("Act result", (nameof(result), result.Errors));

        // Assert
        result.IsValid.Should().Be(valid);
    }

    #endregion
}
