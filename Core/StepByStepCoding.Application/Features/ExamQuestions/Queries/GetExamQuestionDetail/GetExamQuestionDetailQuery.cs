using StepByStepCoding.Application.Features.ExamQuestions.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamQuestions.Queries.GetExamQuestionDetail;

public sealed class GetExamQuestionDetailQuery : IRequest<ExamQuestionDTO>
{
    public required Guid Id { get; set; }
}
