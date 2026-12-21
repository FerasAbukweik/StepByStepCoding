using StepByStepCoding.Application.Features.Submissions.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Submissions.Queries.GetSubmissionByAttemptAndQuestion;

public sealed class GetSubmissionByAttemptAndQuestionQuery : IRequest<SubmissionDetailDTO>
{
    public required Guid AttemptId { get; set; }

    public required Guid QuestionId { get; set; }
}
