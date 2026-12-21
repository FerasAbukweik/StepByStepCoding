using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;
using StepByStepCoding.Application.Features.Submissions.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Submissions.Queries.GetSubmissionByAttemptAndQuestion;

public sealed class GetSubmissionByAttemptAndQuestionQueryHandler(
    IAcademicAccess access,
    ISubmissionRepository submissionRepository)
    : IHandler<GetSubmissionByAttemptAndQuestionQuery, SubmissionDetailDTO>
{
    public async Task<SubmissionDetailDTO> Handle(GetSubmissionByAttemptAndQuestionQuery request, CancellationToken cancellationToken)
    {
        var entity = await submissionRepository.GetByAttemptAndQuestionAsync(
            request.AttemptId, request.QuestionId, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Submission was not found.");

        return entity.ToDTO();
    }
}
