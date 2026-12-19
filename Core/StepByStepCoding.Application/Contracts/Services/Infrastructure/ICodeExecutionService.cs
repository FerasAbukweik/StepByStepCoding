using StepByStepCoding.Application.DTOs.Execution;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Contracts.Services.Infrastructure;

public interface ICodeExecutionService
{
    Task<CodeExecutionResultDTO> Execute(ProgrammingLanguage language, string fileName, string code,
        string stdin, CancellationToken cancellationToken = default);
}
