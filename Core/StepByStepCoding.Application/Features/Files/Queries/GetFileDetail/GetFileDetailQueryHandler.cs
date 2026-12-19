using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;
using StepByStepCoding.Application.Features.Files.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Files.Queries.GetFileDetail;

public sealed class GetFileDetailQueryHandler(
    IAcademicAccess access,
    ILectureFileRepository files)
    : IHandler<GetFileDetailQuery, FileDetailDTO>, ICacheValidator<GetFileDetailQuery, FileDetailDTO>
{
    public async Task<bool> CanUseAsync(GetFileDetailQuery request, FileDetailDTO cached, CancellationToken ct)
    {
        // Recheck current membership and version without downloading the source code again.
        var version = await files.GetVisibleVersionAsync(request.Id, access.CurrentScope(), ct)
            ?? throw new NotFoundException("File was not found.");

        return cached.Id == request.Id && version == cached.Version;
    }

    public async Task<FileDetailDTO> Handle(GetFileDetailQuery request, CancellationToken cancellationToken)
    {
        var entity = await files.GetRequiredFileAsync(request.Id, access.CurrentScope(), forEdit: false, ct: cancellationToken);

        return entity.ToDTO();
    }
}
