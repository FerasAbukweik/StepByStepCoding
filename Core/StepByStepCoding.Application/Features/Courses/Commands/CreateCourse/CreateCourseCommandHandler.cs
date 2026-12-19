using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Features.Courses.Commands.CreateCourse;

public sealed class CreateCourseCommandHandler(ICourseRepository repository)
    : IHandler<CreateCourseCommand, Guid>
{
    public Task<Guid> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
    {
        var entity = new Course(request.Name);

        repository.Add(entity);

        return Task.FromResult(entity.Id);
    }
}
