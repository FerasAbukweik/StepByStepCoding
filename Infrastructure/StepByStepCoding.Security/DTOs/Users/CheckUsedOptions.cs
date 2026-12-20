using System.Linq.Expressions;
using StepByStepCoding.Security.Entities;

namespace StepByStepCoding.Security.DTOs.Users;

public sealed record CheckUsedOptions(string? NormalizedEmail, string? NormalizedStudentId)
{
    public Expression<Func<ApplicationUser, bool>> GetPredicate()
        => user =>
            (NormalizedEmail != null && user.NormalizedEmail == NormalizedEmail) ||
            (NormalizedStudentId != null && user.NormalizedUserName == NormalizedStudentId);
}
