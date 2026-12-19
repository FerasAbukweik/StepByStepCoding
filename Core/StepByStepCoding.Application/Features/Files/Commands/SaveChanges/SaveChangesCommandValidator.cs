using FluentValidation;

namespace StepByStepCoding.Application.Features.Files.Commands.SaveChanges;

public sealed class SaveChangesCommandValidator : AbstractValidator<SaveChangesCommand>
{
    public SaveChangesCommandValidator()
    {
        RuleFor(request => request.FileName).NotEmpty().MaximumLength(250).When(request => request.FileName is not null);
        RuleFor(request => request.Language).Must(language => language is null || Enum.IsDefined(language.Value));

        RuleFor(request => request.FileId).NotEmpty();
        RuleFor(request => request.BatchId).NotEmpty();
        RuleFor(request => request.BaseRevision).GreaterThanOrEqualTo(0).LessThan(long.MaxValue);

        RuleFor(request => request.ChangeSets).NotNull();
        When(request => request.ChangeSets is not null, () =>
        {
            RuleFor(request => request.ChangeSets)
                .Must(sets => sets.Count <= 64).WithMessage("A batch cannot exceed 64 change sets.")
                .Must((request, sets) => sets.Count > 0 || request.FileName is not null || request.Language is not null)
                .WithMessage("Provide code changes, a file name or a language.");

            RuleFor(request => request.ChangeSets).Custom((sets, context) =>
            {
                long edits = 0;
                long characters = 0;

                for (var i = 0; i < sets.Count; i++)
                {
                    var changes = sets[i]?.Changes;
                    if (changes is not { Count: > 0 and <= 256 })
                        context.AddFailure($"ChangeSets[{i}]", "Provide between 1 and 256 edits.");

                    if (changes is null) continue;

                    edits += changes.Count;
                    for (var j = 0; j < changes.Count; j++)
                    {
                        var edit = changes[j];
                        if (edit is null || edit.RangeOffset < 0 || edit.RangeLength < 0 || edit.Text is null)
                            context.AddFailure($"ChangeSets[{i}].Changes[{j}]", "Provide a non-negative range and edit text.");

                        characters += edit?.Text?.Length ?? 0;
                    }
                }

                if (edits > 1000) context.AddFailure("A batch cannot exceed 1000 edits.");
                if (characters > 100000) context.AddFailure("A batch cannot exceed 100000 inserted characters.");
            });
        });
    }
}
