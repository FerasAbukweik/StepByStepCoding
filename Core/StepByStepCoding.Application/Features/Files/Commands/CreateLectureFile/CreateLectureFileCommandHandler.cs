using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Features.Files.Commands.CreateLectureFile;

public sealed class CreateLectureFileCommandHandler(
    ILectureFileRepository repository,
    IAcademicAccess access,
    ILectureRepository lectures)
    : IHandler<CreateLectureFileCommand, Guid>
{
    public async Task<Guid> Handle(CreateLectureFileCommand request, CancellationToken cancellationToken)
    {
        var lecture = await lectures.GetForManagementAsync(
            request.LectureId, access.CurrentScope(), tracking: true, ct: cancellationToken)
            ?? throw new NotFoundException("Lecture was not found.");

        lecture.RegisterFileChange();

        var entity = new LectureFile(request.LectureId, request.FileName, request.Language);

        repository.Add(entity);

        return entity.Id;
    }
}
