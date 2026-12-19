using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Features.Files.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Files.Queries.GetLectureFilesList;

public sealed class GetLectureFilesListQueryHandler(ILectureFileRepository repository, IAcademicAccess access)
    : IHandler<GetLectureFilesListQuery, Pagination<LectureFileListDTO>>
{
    public Task<Pagination<LectureFileListDTO>> Handle(GetLectureFilesListQuery request, CancellationToken cancellationToken)
    {
        return repository.GetPage(access.CurrentScope(), request.LectureId, request, cancellationToken);
    }
}
