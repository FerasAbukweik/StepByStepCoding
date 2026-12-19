using FluentValidation;

namespace StepByStepCoding.Application.Features.Lectures.Commands.UpdateLecture;

public sealed class UpdateLectureCommandValidator : AbstractValidator<UpdateLectureCommand>
{
    public UpdateLectureCommandValidator()
    {
        RuleFor(request => request.FileName).NotEmpty().MaximumLength(250).When(request => request.FileName is not null);
        RuleFor(request => request.Language).IsInEnum();
        RuleFor(request => request.InitialCode).MaximumLength(100000);

        RuleFor(request => request.Id).NotEmpty();
        RuleFor(request => request.Version).NotEmpty();
        RuleFor(request => request.Title).NotEmpty().MaximumLength(250)
            .When(request => request.Title is not null);
        RuleFor(request => request.ScheduledStart).NotEqual(default(DateTimeOffset));
    }
}
