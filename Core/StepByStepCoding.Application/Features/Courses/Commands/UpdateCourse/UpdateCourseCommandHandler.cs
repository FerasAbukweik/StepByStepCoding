using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Courses.Commands.UpdateCourse;

public sealed class UpdateCourseCommandHandler(ICourseRepository repository)
    : IHandler<UpdateCourseCommand>
{
    public async Task Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetTracking(request.Id, cancellationToken)
            ?? throw new NotFoundException("Course was not found.");

        CommandChecks.Version(entity, request.Version);

        if (request.Name is not null)
            entity.Update(request.Name);
    }
}
