using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;
using StepByStepCoding.Application.Features.ExamAttempts.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamAttempts.Queries.GetExamAttemptDetail;

public sealed class GetExamAttemptDetailQueryHandler(
    IAcademicAccess access,
    IUserDirectory users,
    IExamAttemptRepository examAttemptRepository)
    : IHandler<GetExamAttemptDetailQuery, ExamAttemptDTO>
{
    public async Task<ExamAttemptDTO> Handle(GetExamAttemptDetailQuery request, CancellationToken cancellationToken)
    {
        var entity = await examAttemptRepository.GetVisibleAsync(request.Id, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Attempt was not found.");

        var names = await users.GetNames([entity.StudentId], cancellationToken);

        return entity.ToDTO(names.GetValueOrDefault(entity.StudentId, "Student"));
    }
}
