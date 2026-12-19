using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;
using StepByStepCoding.Application.Features.Submissions.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Submissions.Queries.GetSubmissionDetail;

public sealed class GetSubmissionDetailQueryHandler(
    IAcademicAccess access,
    ISubmissionRepository submissionRepository)
    : IHandler<GetSubmissionDetailQuery, SubmissionDetailDTO>
{
    public async Task<SubmissionDetailDTO> Handle(GetSubmissionDetailQuery request, CancellationToken cancellationToken)
    {
        var entity = await submissionRepository.GetVisibleAsync(request.Id, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Submission was not found.");

        return entity.ToDTO();
    }
}
