using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Constants;

public static class CacheGroups
{
    public static readonly CacheGroup Course = new("course");
    public static readonly CacheGroup Section = new("section");
    public static readonly CacheGroup Lecture = new("lecture");
    public static readonly CacheGroup Exam = new("exam");
    public static readonly CacheGroup File = new("file");
}
