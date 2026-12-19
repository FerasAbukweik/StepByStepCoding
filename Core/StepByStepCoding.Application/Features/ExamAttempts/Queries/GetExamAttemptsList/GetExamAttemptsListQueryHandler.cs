using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;
using StepByStepCoding.Application.Features.ExamAttempts.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamAttempts.Queries.GetExamAttemptsList;

public sealed class GetExamAttemptsListQueryHandler(
    IExamAttemptRepository repository,
    IAcademicAccess access,
    IUserDirectory users)
    : IHandler<GetExamAttemptsListQuery, Pagination<ExamAttemptDTO>>
{
    public async Task<Pagination<ExamAttemptDTO>> Handle(GetExamAttemptsListQuery request, CancellationToken cancellationToken)
    {
        var scope = access.CurrentScope();

        var result = await repository.GetPage(scope, request.ExamId, request, cancellationToken);

        var names = await users.GetNames(result.Items.Select(entity => entity.StudentId), cancellationToken);

        return new Pagination<ExamAttemptDTO>
        {
            Items = result.Items.Select(entity => entity.ToDTO(names.GetValueOrDefault(entity.StudentId, "Student"))).ToArray(),
            AllItemsCount = result.AllItemsCount
        };
    }
}
