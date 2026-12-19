using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;
using StepByStepCoding.Application.Features.Enrollments.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Enrollments.Queries.GetEnrollmentDetail;

public sealed class GetEnrollmentDetailQueryHandler(
    IAcademicAccess access,
    IUserDirectory users,
    IEnrollmentRepository enrollmentRepository)
    : IHandler<GetEnrollmentDetailQuery, EnrollmentDTO>
{
    public async Task<EnrollmentDTO> Handle(GetEnrollmentDetailQuery request, CancellationToken cancellationToken)
    {
        var entity = await enrollmentRepository.GetVisibleAsync(request.Id, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Enrollment was not found.");

        var names = await users.GetNames([entity.StudentId], cancellationToken);

        return entity.ToDTO(names.GetValueOrDefault(entity.StudentId, "Student"));
    }
}
