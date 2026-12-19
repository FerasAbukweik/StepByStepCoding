using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Features.ExamQuestions.Commands.CreateExamQuestions;

public sealed class CreateExamQuestionsCommandHandler(
    IExamQuestionRepository repository,
    IAcademicAccess access,
    IExamRepository exams)
    : IHandler<CreateExamQuestionsCommand, Guid[]>
{
    public async Task<Guid[]> Handle(CreateExamQuestionsCommand request, CancellationToken cancellationToken)
    {
        var exam = await exams.GetForManagementAsync(
            request.ExamId, access.CurrentScope(), tracking: true, cancellationToken)
            ?? throw new NotFoundException("Exam was not found.");

        var questions = request.Questions
            .Select(item => new ExamQuestion(
                exam.Id, item.Title, item.Description, item.ImagePath, item.MaxScore, item.DisplayOrder))
            .ToArray();

        exam.RegisterQuestionChange();
        repository.AddRange(questions);

        return questions.Select(question => question.Id).ToArray();
    }
}
