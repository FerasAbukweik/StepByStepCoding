using Microsoft.AspNetCore.Identity;

namespace StepByStepCoding.Security.Models;

public class ApplicationRole : IdentityRole<Guid>
{
    public override Guid Id { get; set; } = Guid.CreateVersion7();
}
