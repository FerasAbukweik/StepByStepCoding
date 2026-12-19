using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Features.Submissions.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Submissions.Queries.GetSubmissionsList;

public sealed class GetSubmissionsListQueryHandler(ISubmissionRepository repository, IAcademicAccess access)
    : IHandler<GetSubmissionsListQuery, Pagination<SubmissionListDTO>>
{
    public Task<Pagination<SubmissionListDTO>> Handle(GetSubmissionsListQuery request, CancellationToken cancellationToken)
    {
        return repository.GetPage(access.CurrentScope(), request.AttemptId, request, request.QuestionId, cancellationToken);
    }
}
