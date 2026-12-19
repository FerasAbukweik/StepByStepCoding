using FluentValidation;
using StepByStepCoding.Application.DTOs;

namespace StepByStepCoding.Application.Features.ExamAttempts.Queries.GetExamAttemptsList;

public sealed class GetExamAttemptsListQueryValidator : AbstractValidator<GetExamAttemptsListQuery>
{
    public GetExamAttemptsListQueryValidator()
    {
        Include(new PageRequestValidator());
        RuleFor(request => request.ExamId).Must(id => !id.HasValue || id.Value != Guid.Empty);
    }
}
