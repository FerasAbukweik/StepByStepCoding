using StepByStepCoding.Application.Results;

namespace StepByStepCoding.Application.Features.Exams.DTOs;

public sealed class ExamPagination : Pagination<ExamDTO>
{
    public required int OpenExamsCount { get; init; }
}
