using Microsoft.AspNetCore.Identity;

namespace StepByStepCoding.Security.Entities;

public class ApplicationRole : IdentityRole<Guid>
{
    public override Guid Id { get; set; } = Guid.CreateVersion7();
}
