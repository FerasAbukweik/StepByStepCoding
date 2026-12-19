using FluentValidation;

namespace StepByStepCoding.Application.Features.Files.Commands.RunFile;

public sealed class RunFileCommandValidator : AbstractValidator<RunFileCommand>
{
    public RunFileCommandValidator()
    {
        RuleFor(request => request.Language).IsInEnum();
        RuleFor(request => request.FileName)
            .NotEmpty().MaximumLength(250)
            .Matches(@"\A[\p{L}\p{N}_][\p{L}\p{N}_. +()-]*\z")
            .WithMessage("Provide a file name without a directory path.");

        RuleFor(request => request.Code).NotNull().MaximumLength(100000);
        RuleFor(request => request.Stdin).NotNull().MaximumLength(10000);
    }
}
