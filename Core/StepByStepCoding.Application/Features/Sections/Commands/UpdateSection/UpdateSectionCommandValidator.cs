using FluentValidation;

namespace StepByStepCoding.Application.Features.Sections.Commands.UpdateSection;

public sealed class UpdateSectionCommandValidator : AbstractValidator<UpdateSectionCommand>
{
    public UpdateSectionCommandValidator()
    {
        RuleFor(request => request.Id).NotEmpty();
        RuleFor(request => request.Version).NotEmpty();
        RuleFor(request => request.InstructorId).NotEqual(default(Guid));
        RuleFor(request => request.Name).NotEmpty().MaximumLength(150)
            .When(request => request.Name is not null);
        RuleFor(request => request.Days).NotEmpty()
            .When(request => request.Days is not null);
        RuleForEach(request => request.Days).IsInEnum()
            .When(request => request.Days is not null);
    }
}
