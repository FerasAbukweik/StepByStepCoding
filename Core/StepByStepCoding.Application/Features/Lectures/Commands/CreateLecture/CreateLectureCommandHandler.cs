using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Features.Lectures.Commands.CreateLecture;

public sealed class CreateLectureCommandHandler(
    ILectureRepository repository,
    IAcademicAccess access,
    ISectionRepository sectionRepository,
    ILectureFileRepository files)
    : IHandler<CreateLectureCommand, Guid>
{
    public async Task<Guid> Handle(CreateLectureCommand request, CancellationToken cancellationToken)
    {
        if (!await sectionRepository.CanManageAsync(request.SectionId, access.CurrentScope(), cancellationToken))
            throw new NotFoundException("Section was not found.");

        var entity = new Lecture(request.SectionId, request.Title, request.ScheduledStart);

        repository.Add(entity);

        // One save keeps creation atomic when the UI supplies the lecture file.
        if (request.FileName is not null)
            files.Add(new LectureFile(entity.Id, request.FileName, request.Language));

        return entity.Id;
    }
}
