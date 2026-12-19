using StepByStepCoding.Application.Contracts.Services.Infrastructure;
using StepByStepCoding.Application.DTOs.Execution;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Files.Commands.RunFile;

public sealed class RunFileCommandHandler(ICodeExecutionService execution)
    : IHandler<RunFileCommand, CodeExecutionResultDTO>
{
    public Task<CodeExecutionResultDTO> Handle(RunFileCommand request, CancellationToken cancellationToken)
        => execution.Execute(request.Language, request.FileName, request.Code, request.Stdin, cancellationToken);
}
