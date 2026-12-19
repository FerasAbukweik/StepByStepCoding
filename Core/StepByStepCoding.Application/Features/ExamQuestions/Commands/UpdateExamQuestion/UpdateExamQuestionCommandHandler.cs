using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamQuestions.Commands.UpdateExamQuestion;

public sealed class UpdateExamQuestionCommandHandler(IExamQuestionRepository repository, IAcademicAccess access)
    : IHandler<UpdateExamQuestionCommand>
{
    public async Task Handle(UpdateExamQuestionCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetForManagementAsync(
            request.Id, access.CurrentScope(), tracking: true,
            include: [question => question.Exam], ct: cancellationToken)
            ?? throw new NotFoundException("Question was not found.");

        if (entity.ExamId != request.ExamId)
            throw new NotFoundException("Question was not found in this exam.");

        CommandChecks.Version(entity, request.Version);

        if (request.Title is null && request.Description is null && request.ImagePath is null &&
            request.MaxScore is null && request.DisplayOrder is null)
            return;

        entity.Exam!.RegisterQuestionChange();
        entity.Update(
            request.Title ?? entity.Title,
            request.Description ?? entity.Description,
            request.ImagePath ?? entity.ImagePath,
            request.MaxScore ?? entity.MaxScore,
            request.DisplayOrder ?? entity.DisplayOrder);
    }
}
