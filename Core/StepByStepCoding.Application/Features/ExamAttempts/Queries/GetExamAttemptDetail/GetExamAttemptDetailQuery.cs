using StepByStepCoding.Application.Features.ExamAttempts.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamAttempts.Queries.GetExamAttemptDetail;

public sealed class GetExamAttemptDetailQuery : IRequest<ExamAttemptDTO>
{
    public required Guid Id { get; set; }
}
