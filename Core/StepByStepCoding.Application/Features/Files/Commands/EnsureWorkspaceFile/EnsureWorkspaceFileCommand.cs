using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Files.Commands.EnsureWorkspaceFile;

public sealed class EnsureWorkspaceFileCommand : IRequest<Guid>
{
    public required Guid UserId { get; init; }
}
