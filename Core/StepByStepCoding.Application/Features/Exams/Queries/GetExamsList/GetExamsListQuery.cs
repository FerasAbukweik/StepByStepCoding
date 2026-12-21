using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Exams.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Exams.Queries.GetExamsList;

public sealed class GetExamsListQuery : PageRequestDTO, IRequest<ExamPagination>, ICacheable
{
    public Guid? SectionId { get; set; }

    public string GroupName => CacheGroups.Exam.List;

    public string Key() => $"section={SectionId}:page={Page}:size={PageSize}";

    public bool AdminOnly => SectionId is null;

    public TimeSpan? AbsoluteExpiration => TimeSpan.FromMinutes(1);
}
