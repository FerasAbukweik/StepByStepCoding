using FluentValidation;

namespace StepByStepCoding.Application.DTOs;

internal sealed class PageRequestValidator : AbstractValidator<PageRequestDTO>
{
    public PageRequestValidator()
    {
        RuleFor(request => request.Page).GreaterThan(0);
        RuleFor(request => request.PageSize).InclusiveBetween(1, 100);
    }
}
