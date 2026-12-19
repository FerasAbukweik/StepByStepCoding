using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Sections.Commands.DeleteSection;

public sealed class DeleteSectionCommandHandler(ISectionRepository repository)
    : IHandler<DeleteSectionCommand>
{
    public async Task Handle(DeleteSectionCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Section was not found.");

        CommandChecks.Version(entity, request.Version);

        repository.Remove(entity);
    }
}
