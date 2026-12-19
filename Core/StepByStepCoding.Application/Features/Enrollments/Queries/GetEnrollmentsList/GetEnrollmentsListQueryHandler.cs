using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;
using StepByStepCoding.Application.Features.Enrollments.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Enrollments.Queries.GetEnrollmentsList;

public sealed class GetEnrollmentsListQueryHandler(
    IEnrollmentRepository repository,
    IAcademicAccess access,
    IUserDirectory users)
    : IHandler<GetEnrollmentsListQuery, Pagination<EnrollmentDTO>>
{
    public async Task<Pagination<EnrollmentDTO>> Handle(GetEnrollmentsListQuery request, CancellationToken cancellationToken)
    {
        var scope = access.CurrentScope();

        var result = await repository.GetPage(scope, request.SectionId, request, cancellationToken);

        var names = await users.GetNames(result.Items.Select(entity => entity.StudentId), cancellationToken);

        return new Pagination<EnrollmentDTO>
        {
            Items = result.Items.Select(entity => entity.ToDTO(names.GetValueOrDefault(entity.StudentId, "Student"))).ToArray(),
            AllItemsCount = result.AllItemsCount
        };
    }
}
