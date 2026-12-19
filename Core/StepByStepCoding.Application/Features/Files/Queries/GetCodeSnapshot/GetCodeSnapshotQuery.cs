using StepByStepCoding.Application.Features.Files.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Files.Queries.GetCodeSnapshot;

public sealed class GetCodeSnapshotQuery : IRequest<FileDetailDTO>
{
    public required Guid LectureId { get; set; }
}
