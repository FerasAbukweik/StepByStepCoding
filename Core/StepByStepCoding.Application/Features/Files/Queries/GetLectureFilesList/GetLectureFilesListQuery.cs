using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Files.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Files.Queries.GetLectureFilesList;

public sealed class GetLectureFilesListQuery : PageRequestDTO, IRequest<Pagination<LectureFileListDTO>>
{
    public Guid? LectureId { get; set; }
}
