using StepByStepCoding.Domain.Common;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Domain.Entities;

public abstract class CodeFile : AcademicEntity
{
    public string FileName { get; private set; } = null!;

    public ProgrammingLanguage Language { get; private set; }

    public string SavedContent { get; private set; } = null!;

    public long SavedRevision { get; private set; }

    protected CodeFile() { }

    public void Update(string fileName, ProgrammingLanguage language, string savedContent)
    {
        var nextRevision = checked(SavedRevision + 1);

        Apply([], fileName, language, savedContent);
        SavedRevision = nextRevision;
        MarkChanged();
    }

    protected void Apply(List<string> errors, string fileName, ProgrammingLanguage language, string savedContent)
    {
        if (!Enum.IsDefined(language))
            errors.Add("Unsupported programming language.");

        if (savedContent is null || savedContent.Length > 100000)
            errors.Add("File content must not exceed 100000 characters.");

        if (string.IsNullOrWhiteSpace(fileName) || fileName.Trim().Length > 250)
            errors.Add("FileName is required and must not exceed 250 characters.");

        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(" ", errors));

        FileName = fileName.Trim();
        Language = language;
        SavedContent = savedContent!;
    }
}
