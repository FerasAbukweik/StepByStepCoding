using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Courses.Commands.DeleteCourse;

public sealed class DeleteCourseCommandHandler(ICourseRepository repository)
    : IHandler<DeleteCourseCommand>
{
    public async Task Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Course was not found.");

        CommandChecks.Version(entity, request.Version);

        repository.Remove(entity);
    }
}
