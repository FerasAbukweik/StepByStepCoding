using FluentValidation;

namespace StepByStepCoding.Application.Features.Files.Commands.CreateLectureFile;

public sealed class CreateLectureFileCommandValidator : AbstractValidator<CreateLectureFileCommand>
{
    public CreateLectureFileCommandValidator()
    {
        RuleFor(request => request.LectureId).NotEmpty();
        RuleFor(request => request.FileName).NotEmpty().MaximumLength(250);
        RuleFor(request => request.Language).IsInEnum();
    }
}
