using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Features.ExamQuestions.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamQuestions.Queries.GetExamQuestionsList;

public sealed class GetExamQuestionsListQueryHandler(IExamQuestionRepository repository, IAcademicAccess access)
    : IHandler<GetExamQuestionsListQuery, Pagination<ExamQuestionDTO>>
{
    public Task<Pagination<ExamQuestionDTO>> Handle(GetExamQuestionsListQuery request, CancellationToken cancellationToken)
    {
        return repository.GetPage(access.CurrentScope(), request.ExamId, request, cancellationToken);
    }
}
