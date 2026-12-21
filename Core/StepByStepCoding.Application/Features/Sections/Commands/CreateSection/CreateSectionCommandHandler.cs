using FluentValidation;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Features.Sections.Commands.CreateSection;

public sealed class CreateSectionCommandHandler(
    ISectionRepository repository,
    ICourseRepository courses,
    IUserDirectory users)
    : IHandler<CreateSectionCommand, Guid>
{
    public async Task<Guid> Handle(CreateSectionCommand request, CancellationToken cancellationToken)
    {
        var courseId = request.CourseId;

        var courseExists = await courses.AnyAsync(course => course.Id == courseId, cancellationToken);
        var errors = new List<string>();

        if (!courseExists)
            errors.Add("Course was not found.");

        if (!await users.IsInRole(request.InstructorId, UserRole.Instructor, cancellationToken))
            errors.Add("The assigned user must be an instructor.");

        if (!courseExists)
            throw new NotFoundException(string.Join(" ", errors));

        if (errors.Count > 0)
            throw new ValidationException(string.Join(" ", errors));

        var entity = new Section(request.CourseId, request.InstructorId, request.Name, request.StartTime, request.Days);

        repository.Add(entity);

        return entity.Id;
    }
}
