using FluentValidation;

namespace StepByStepCoding.Application.Features.Submissions.Queries.GetSubmissionByAttemptAndQuestion;

public sealed class GetSubmissionByAttemptAndQuestionQueryValidator : AbstractValidator<GetSubmissionByAttemptAndQuestionQuery>
{
    public GetSubmissionByAttemptAndQuestionQueryValidator()
    {
        RuleFor(request => request.AttemptId).NotEmpty();
        RuleFor(request => request.QuestionId).NotEmpty();
    }
}
