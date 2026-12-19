using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.ExamQuestions.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamQuestions.Queries.GetExamQuestionsList;

public sealed class GetExamQuestionsListQuery : PageRequestDTO, IRequest<Pagination<ExamQuestionDTO>>
{
    public Guid? ExamId { get; set; }
}
