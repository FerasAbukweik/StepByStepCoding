using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Submissions.Commands.GradeSubmission;

public sealed class GradeSubmissionCommand : IRequest
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    public required decimal Score { get; set; }

    public required string? Feedback { get; set; }
}
