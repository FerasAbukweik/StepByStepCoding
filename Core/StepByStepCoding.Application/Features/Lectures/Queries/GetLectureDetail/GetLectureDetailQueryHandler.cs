using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Lectures.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Lectures.Queries.GetLectureDetail;

public sealed class GetLectureDetailQueryHandler(
    IAcademicAccess access,
    ILectureRepository lectureRepository)
    : IHandler<GetLectureDetailQuery, LectureDTO>
{
    public async Task<LectureDTO> Handle(GetLectureDetailQuery request, CancellationToken cancellationToken)
    {
        return await lectureRepository.GetVisibleAsync(request.Id, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Lecture was not found.");
    }
}
