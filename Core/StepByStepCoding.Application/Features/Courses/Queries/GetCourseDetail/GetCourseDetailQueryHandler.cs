using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;
using StepByStepCoding.Application.Features.Courses.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Courses.Queries.GetCourseDetail;

public sealed class GetCourseDetailQueryHandler(ICourseRepository repository, IAcademicAccess access)
    : IHandler<GetCourseDetailQuery, CourseDTO>
{
    public async Task<CourseDTO> Handle(GetCourseDetailQuery request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetVisibleAsync(request.Id, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Course was not found.");

        return entity.ToDTO();
    }
}
