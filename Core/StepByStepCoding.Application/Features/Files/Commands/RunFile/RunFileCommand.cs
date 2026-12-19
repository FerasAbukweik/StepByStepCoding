using StepByStepCoding.Application.DTOs.Execution;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.Files.Commands.RunFile;

// Executions neither cache their results nor invalidate persisted file data.
public sealed class RunFileCommand : IRequest<CodeExecutionResultDTO>
{
    public required ProgrammingLanguage Language { get; init; }

    public required string FileName { get; init; }

    public required string Code { get; init; }

    public string Stdin { get; init; } = "";
}
