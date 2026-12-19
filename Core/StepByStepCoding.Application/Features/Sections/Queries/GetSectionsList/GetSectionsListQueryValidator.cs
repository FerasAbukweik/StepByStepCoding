using FluentValidation;
using StepByStepCoding.Application.DTOs;

namespace StepByStepCoding.Application.Features.Sections.Queries.GetSectionsList;

public sealed class GetSectionsListQueryValidator : AbstractValidator<GetSectionsListQuery>
{
    public GetSectionsListQueryValidator()
    {
        Include(new PageRequestValidator());
        RuleFor(request => request.CourseId).Must(id => !id.HasValue || id.Value != Guid.Empty);
    }
}
