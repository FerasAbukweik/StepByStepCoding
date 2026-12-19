using StepByStepCoding.Application.Features.Files.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Files.Queries.GetLectureFileByLecture;

public sealed class GetLectureFileByLectureQuery : IRequest<FileDetailDTO>
{
    public required Guid LectureId { get; set; }
}
