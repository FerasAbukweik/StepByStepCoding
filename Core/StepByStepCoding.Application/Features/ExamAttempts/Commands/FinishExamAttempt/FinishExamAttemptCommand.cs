using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamAttempts.Commands.FinishExamAttempt;

public sealed class FinishExamAttemptCommand : IRequest
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }
}
