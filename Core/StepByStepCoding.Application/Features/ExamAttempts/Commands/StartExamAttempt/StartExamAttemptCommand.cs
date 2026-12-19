using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamAttempts.Commands.StartExamAttempt;

public sealed class StartExamAttemptCommand : IRequest<Guid>
{
    public required Guid ExamId { get; set; }

    public required Guid StudentId { get; set; }
}
