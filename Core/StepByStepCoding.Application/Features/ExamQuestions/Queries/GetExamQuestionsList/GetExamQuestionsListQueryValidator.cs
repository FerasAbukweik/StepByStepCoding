using FluentValidation;
using StepByStepCoding.Application.DTOs;

namespace StepByStepCoding.Application.Features.ExamQuestions.Queries.GetExamQuestionsList;

public sealed class GetExamQuestionsListQueryValidator : AbstractValidator<GetExamQuestionsListQuery>
{
    public GetExamQuestionsListQueryValidator()
    {
        Include(new PageRequestValidator());
        RuleFor(request => request.ExamId).Must(id => !id.HasValue || id.Value != Guid.Empty);
    }
}
