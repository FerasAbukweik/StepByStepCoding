using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Files.Queries.GetLectureFileId;

public sealed class GetLectureFileIdQuery : IRequest<Guid>
{
    public required Guid LectureId { get; set; }
}
