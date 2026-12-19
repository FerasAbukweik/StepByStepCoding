using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.ExamAttempts.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamAttempts.Queries.GetExamAttemptsList;

public sealed class GetExamAttemptsListQuery : PageRequestDTO, IRequest<Pagination<ExamAttemptDTO>>
{
    public Guid? ExamId { get; set; }
}
