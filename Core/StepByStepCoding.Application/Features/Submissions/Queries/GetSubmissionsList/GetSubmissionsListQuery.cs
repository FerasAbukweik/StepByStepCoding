using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Submissions.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Submissions.Queries.GetSubmissionsList;

public sealed class GetSubmissionsListQuery : PageRequestDTO, IRequest<Pagination<SubmissionListDTO>>
{
    public Guid? QuestionId { get; set; }

    public Guid? AttemptId { get; set; }
}
