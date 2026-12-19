using FluentValidation;
using StepByStepCoding.Application.DTOs;

namespace StepByStepCoding.Application.Features.Submissions.Queries.GetSubmissionsList;

public sealed class GetSubmissionsListQueryValidator : AbstractValidator<GetSubmissionsListQuery>
{
    public GetSubmissionsListQueryValidator()
    {
        Include(new PageRequestValidator());
        RuleFor(request => request.AttemptId).Must(id => !id.HasValue || id.Value != Guid.Empty);
    }
}
