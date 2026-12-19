using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Domain.Entities;

public sealed class LectureFile : CodeFile
{
    public Guid LectureId { get; private set; }

    public Lecture? Lecture { get; private set; }

    private LectureFile() { }

    public LectureFile(Guid lectureId, string fileName, ProgrammingLanguage language)
    {
        var errors = new List<string>();

        if (lectureId == Guid.Empty)
            errors.Add("LectureId is required.");

        Apply(errors, fileName, language, string.Empty);
        LectureId = lectureId;
    }
}
