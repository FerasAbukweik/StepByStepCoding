using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;
using StepByStepCoding.Application.Features.Courses.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Courses.Queries.GetCoursesList;

public sealed class GetCoursesListQueryHandler(ICourseRepository repository, IAcademicAccess access)
    : IHandler<GetCoursesListQuery, Pagination<CourseDTO>>
{
    public async Task<Pagination<CourseDTO>> Handle(GetCoursesListQuery request, CancellationToken cancellationToken)
    {
        var result = await repository.GetPage(access.CurrentScope(), request, cancellationToken);

        return new Pagination<CourseDTO>
        {
            Items = result.Items.Select(entity => entity.ToDTO()).ToArray(),
            AllItemsCount = result.AllItemsCount
        };
    }
}
