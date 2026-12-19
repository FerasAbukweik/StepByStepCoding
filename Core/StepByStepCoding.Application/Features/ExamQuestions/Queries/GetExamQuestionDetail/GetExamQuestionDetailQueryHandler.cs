using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.ExamQuestions.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamQuestions.Queries.GetExamQuestionDetail;

public sealed class GetExamQuestionDetailQueryHandler(
    IAcademicAccess access,
    IExamQuestionRepository examQuestionRepository)
    : IHandler<GetExamQuestionDetailQuery, ExamQuestionDTO>
{
    public async Task<ExamQuestionDTO> Handle(GetExamQuestionDetailQuery request, CancellationToken cancellationToken)
    {
        return await examQuestionRepository.GetVisibleAsync(request.Id, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Question was not found.");
    }
}
