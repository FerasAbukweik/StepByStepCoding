using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;
using StepByStepCoding.Application.Features.Sections.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Sections.Queries.GetSectionDetail;

public sealed class GetSectionDetailQueryHandler(
    IAcademicAccess access,
    ISectionRepository sectionRepository,
    IUserDirectory users)
    : IHandler<GetSectionDetailQuery, SectionDTO>, ICacheValidator<GetSectionDetailQuery, SectionDTO>
{
    public async Task<SectionDTO> Handle(GetSectionDetailQuery request, CancellationToken cancellationToken)
    {
        var entity = await sectionRepository.GetVisibleAsync(request.Id, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Section was not found.");

        var names = await users.GetNames([entity.InstructorId], cancellationToken);

        return entity.ToDTO(names.GetValueOrDefault(entity.InstructorId, "Instructor"));
    }

    public Task<bool> CanUseAsync(GetSectionDetailQuery request, SectionDTO cached, CancellationToken ct)
    {
        var scope = access.CurrentScope();

        return scope.Role == UserRole.Admin
            ? Task.FromResult(true)
            : sectionRepository.CanReadAsync(request.Id, scope, ct);
    }
}
