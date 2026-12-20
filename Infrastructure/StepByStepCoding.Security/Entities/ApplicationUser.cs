using Microsoft.AspNetCore.Identity;

namespace StepByStepCoding.Security.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public override Guid Id { get; set; } = Guid.CreateVersion7();

    public string FullName { get; set; } = string.Empty;

    public ICollection<RefreshToken> RefreshTokens { get; private set; } = [];
}
