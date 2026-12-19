using FluentValidation;

namespace StepByStepCoding.Application.Features.ExamQuestions.Commands.CreateExamQuestions;

public sealed class CreateExamQuestionsCommandValidator : AbstractValidator<CreateExamQuestionsCommand>
{
    public CreateExamQuestionsCommandValidator()
    {
        RuleFor(request => request.ExamId).NotEmpty();
        RuleFor(request => request.Questions).NotEmpty();

        RuleFor(request => request.Questions)
            .Must(questions => questions.Where(question => question is not null)
                .GroupBy(question => question.DisplayOrder).All(group => group.Count() == 1))
            .WithMessage("Each question must have a different display order.")
            .When(request => request.Questions is not null);

        RuleForEach(request => request.Questions).NotNull().ChildRules(question =>
        {
            question.RuleFor(item => item.Title).NotEmpty().MaximumLength(250);
            question.RuleFor(item => item.Description).NotEmpty().MaximumLength(20000);
            question.RuleFor(item => item.ImagePath).MaximumLength(1024);
            question.RuleFor(item => item.MaxScore)
                .GreaterThan(0m).LessThanOrEqualTo(10000m)
                .Must(value => decimal.Round(value, 2) == value);
            question.RuleFor(item => item.DisplayOrder).InclusiveBetween(0, 1000);
        });
    }
}
