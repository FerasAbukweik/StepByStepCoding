using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Infrastructure.ExtensionMethods;
using StepByStepCoding.Security.Entities;

namespace StepByStepCoding.Security;

public class ApplicationSecurityDbContext(DbContextOptions<ApplicationSecurityDbContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationSecurityDbContext).Assembly);

        builder.UseUtcDateTimes();
    }


    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }
}
