using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Exams.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Exams.Queries.GetExamDetail;

public sealed class GetExamDetailQueryHandler(IAcademicAccess access, IExamRepository examRepository)
    : IHandler<GetExamDetailQuery, ExamDTO>
{
    public async Task<ExamDTO> Handle(GetExamDetailQuery request, CancellationToken cancellationToken)
    {
        return await examRepository.GetDetailAsync(request.Id, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Exam was not found.");
    }
}
