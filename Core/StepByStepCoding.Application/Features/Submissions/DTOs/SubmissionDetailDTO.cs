namespace StepByStepCoding.Application.Features.Submissions.DTOs;

public sealed class SubmissionDetailDTO : SubmissionListDTO
{
    public required string SubmittedCode { get; init; }

    public required string? Feedback { get; init; }
}
