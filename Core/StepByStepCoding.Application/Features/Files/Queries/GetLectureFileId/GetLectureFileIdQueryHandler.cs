using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Files.Queries.GetLectureFileId;

public sealed class GetLectureFileIdQueryHandler(
    IAcademicAccess access,
    ILectureFileRepository files)
    : IHandler<GetLectureFileIdQuery, Guid>
{
    public async Task<Guid> Handle(GetLectureFileIdQuery request, CancellationToken cancellationToken)
    {
        return await files.GetIdByLectureAsync(request.LectureId, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Lecture file was not found.");
    }
}
