using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;
using StepByStepCoding.Application.Features.Files.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Files.Queries.GetLectureFileByLecture;

public sealed class GetLectureFileByLectureQueryHandler(
    IAcademicAccess access,
    ILectureFileRepository files)
    : IHandler<GetLectureFileByLectureQuery, FileDetailDTO>
{
    public async Task<FileDetailDTO> Handle(GetLectureFileByLectureQuery request, CancellationToken cancellationToken)
    {
        var file = await files.GetByLectureAsync(request.LectureId, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Lecture file was not found.");

        return file.ToDTO();
    }
}
