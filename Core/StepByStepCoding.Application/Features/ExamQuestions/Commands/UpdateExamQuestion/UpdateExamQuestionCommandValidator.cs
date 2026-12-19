using FluentValidation;

namespace StepByStepCoding.Application.Features.ExamQuestions.Commands.UpdateExamQuestion;

public sealed class UpdateExamQuestionCommandValidator : AbstractValidator<UpdateExamQuestionCommand>
{
    public UpdateExamQuestionCommandValidator()
    {
        RuleFor(request => request.Id).NotEmpty();
        RuleFor(request => request.ExamId).NotEmpty();
        RuleFor(request => request.Version).NotEmpty();
        RuleFor(request => request.Title).NotEmpty().MaximumLength(250)
            .When(request => request.Title is not null);
        RuleFor(request => request.Description).NotEmpty().MaximumLength(20000)
            .When(request => request.Description is not null);
        RuleFor(request => request.ImagePath).MaximumLength(1024);
        RuleFor(request => request.MaxScore)
            .GreaterThan(0m).LessThanOrEqualTo(10000m)
            .Must(value => !value.HasValue || decimal.Round(value.Value, 2) == value.Value);
        RuleFor(request => request.DisplayOrder).InclusiveBetween(0, 1000);
    }
}
