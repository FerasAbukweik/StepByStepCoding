using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Features.Exams.Commands.CreateExam;

public sealed class CreateExamCommandHandler(
    IExamRepository repository,
    IAcademicAccess access,
    ISectionRepository sectionRepository)
    : IHandler<CreateExamCommand, Guid>
{
    public async Task<Guid> Handle(CreateExamCommand request, CancellationToken cancellationToken)
    {
        if (!await sectionRepository.CanManageAsync(request.SectionId, access.CurrentScope(), cancellationToken))
            throw new NotFoundException("Section was not found.");

        var entity = new Exam(request.SectionId, request.Title, request.Instructions, request.StartsAt, request.Deadline, request.DurationMinutes);

        repository.Add(entity);

        return entity.Id;
    }
}
