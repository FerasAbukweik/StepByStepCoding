using FluentValidation;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Features.Enrollments.Commands.CreateEnrollment;

public sealed class CreateEnrollmentCommandHandler(
    IEnrollmentRepository repository,
    IAcademicAccess access,
    IUserDirectory users,
    ISectionRepository sectionRepository)
    : IHandler<CreateEnrollmentCommand, Guid>
{
    public async Task<Guid> Handle(CreateEnrollmentCommand request, CancellationToken cancellationToken)
    {
        if (!await sectionRepository.CanManageAsync(request.SectionId, access.CurrentScope(), cancellationToken))
            throw new NotFoundException("Section was not found.");

        if (!await users.IsInRole(request.StudentId, UserRole.Student, cancellationToken))
            throw new ValidationException("The enrolled user must be a student.");

        var entity = new Enrollment(request.SectionId, request.StudentId);

        repository.Add(entity);

        return entity.Id;
    }
}
