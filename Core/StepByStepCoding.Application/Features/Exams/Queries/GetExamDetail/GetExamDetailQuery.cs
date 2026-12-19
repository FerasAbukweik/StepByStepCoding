using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Features.Exams.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Exams.Queries.GetExamDetail;

public sealed class GetExamDetailQuery : IRequest<ExamDTO>, ICacheable
{
    public required Guid Id { get; set; }

    public string GroupName => CacheGroups.Exam.Item(Id);

    public string Key() => "detail";
}
