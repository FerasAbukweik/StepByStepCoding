using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Features.Files.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Files.Queries.GetFileDetail;

public sealed class GetFileDetailQuery : IRequest<FileDetailDTO>, ICacheable
{
    public required Guid Id { get; set; }

    public string GroupName => CacheGroups.File.Item(Id);

    public string Key() => "content";

    public bool AdminOnly => false;
}
