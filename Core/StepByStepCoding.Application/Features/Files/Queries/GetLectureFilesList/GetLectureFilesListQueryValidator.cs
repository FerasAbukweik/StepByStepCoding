using FluentValidation;
using StepByStepCoding.Application.DTOs;

namespace StepByStepCoding.Application.Features.Files.Queries.GetLectureFilesList;

public sealed class GetLectureFilesListQueryValidator : AbstractValidator<GetLectureFilesListQuery>
{
    public GetLectureFilesListQueryValidator()
    {
        Include(new PageRequestValidator());
        RuleFor(request => request.LectureId).Must(id => !id.HasValue || id.Value != Guid.Empty);
    }
}
