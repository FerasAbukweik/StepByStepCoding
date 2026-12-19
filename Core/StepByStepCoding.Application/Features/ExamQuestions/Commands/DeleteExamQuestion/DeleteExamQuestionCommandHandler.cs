using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamQuestions.Commands.DeleteExamQuestion;

public sealed class DeleteExamQuestionCommandHandler(IExamQuestionRepository repository, IAcademicAccess access)
    : IHandler<DeleteExamQuestionCommand>
{
    public async Task Handle(DeleteExamQuestionCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetForManagementAsync(
            request.Id, access.CurrentScope(), tracking: false,
            include: [question => question.Exam], ct: cancellationToken)
            ?? throw new NotFoundException("Question was not found.");

        var exam = entity.Exam!;
        CommandChecks.Version(entity, request.Version);

        // Remove attaches the graph, so EF captures the parent's original version before it changes.
        repository.Remove(entity);
        exam.RegisterQuestionChange();
        request.ExamId = exam.Id;
    }
}
