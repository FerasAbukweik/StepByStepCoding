using FluentValidation;
using StepByStepCoding.Application.DTOs;

namespace StepByStepCoding.Application.Features.Courses.Queries.GetCoursesList;

public sealed class GetCoursesListQueryValidator : AbstractValidator<GetCoursesListQuery>
{
    public GetCoursesListQueryValidator()
    {
        Include(new PageRequestValidator());
    }
}
