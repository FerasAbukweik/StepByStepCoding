using StepByStepCoding.Application.Features.Submissions.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Submissions.Queries.GetSubmissionDetail;

public sealed class GetSubmissionDetailQuery : IRequest<SubmissionDetailDTO>
{
    public required Guid Id { get; set; }
}
