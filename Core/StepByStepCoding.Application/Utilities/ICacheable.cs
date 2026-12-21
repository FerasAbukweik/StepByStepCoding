namespace StepByStepCoding.Application.Utilities;

public interface ICacheable
{
    string GroupName { get; }

    string Key();

    string FullKey => $"{GroupName}:{Key()}";

    // Other roles can only reuse results with a current access check.
    bool AdminOnly => true;

    TimeSpan? AbsoluteExpiration => null;
}
