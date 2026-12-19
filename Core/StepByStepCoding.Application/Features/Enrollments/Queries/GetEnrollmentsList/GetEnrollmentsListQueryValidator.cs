using FluentValidation;
using StepByStepCoding.Application.DTOs;

namespace StepByStepCoding.Application.Features.Enrollments.Queries.GetEnrollmentsList;

public sealed class GetEnrollmentsListQueryValidator : AbstractValidator<GetEnrollmentsListQuery>
{
    public GetEnrollmentsListQueryValidator()
    {
        Include(new PageRequestValidator());
        RuleFor(request => request.SectionId).Must(id => !id.HasValue || id.Value != Guid.Empty);
    }
}
