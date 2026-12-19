using FluentValidation;
using StepByStepCoding.Application.DTOs;

namespace StepByStepCoding.Application.Features.Exams.Queries.GetExamsList;

public sealed class GetExamsListQueryValidator : AbstractValidator<GetExamsListQuery>
{
    public GetExamsListQueryValidator()
    {
        Include(new PageRequestValidator());
        RuleFor(request => request.SectionId).Must(id => !id.HasValue || id.Value != Guid.Empty);
    }
}
