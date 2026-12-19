using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.UnitOfWorks;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Features.Files.Commands.EnsureWorkspaceFile;

public sealed class EnsureWorkspaceFileCommandHandler(
    ILectureFileRepository repository,
    IUnitOfWork unitOfWork)
    : IHandler<EnsureWorkspaceFileCommand, Guid>
{
    public async Task<Guid> Handle(EnsureWorkspaceFileCommand request, CancellationToken cancellationToken)
    {
        var userId = request.UserId;
        var existing = await repository.GetWorkspaceFileIdAsync(userId, cancellationToken);

        if (existing is not null)
            return existing.Value;

        var file = new WorkspaceFile(userId);

        try
        {
            repository.AddWorkspaceFile(file);
            await unitOfWork.CommitAsync(cancellationToken);
        }
        catch (ConflictException)
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            // Concurrent token requests can create the same user's file; the unique index decides the winner.
            existing = await repository.GetWorkspaceFileIdAsync(userId, cancellationToken);

            if (existing is not null)
                return existing.Value;

            throw;
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }

        return file.Id;
    }
}
