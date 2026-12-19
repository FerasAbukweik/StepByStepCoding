using FluentValidation;
using StepByStepCoding.Application.DTOs;

namespace StepByStepCoding.Application.Features.Lectures.Queries.GetLecturesList;

public sealed class GetLecturesListQueryValidator : AbstractValidator<GetLecturesListQuery>
{
    public GetLecturesListQueryValidator()
    {
        Include(new PageRequestValidator());
        RuleFor(request => request.SectionId).Must(id => !id.HasValue || id.Value != Guid.Empty);
    }
}
