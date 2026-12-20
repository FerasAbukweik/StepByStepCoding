using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Security.Entities;

namespace StepByStepCoding.Security.Configurations;

public sealed class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {
        builder.HasData(
            CreateRole(UserRole.Admin, "019b532d-00d0-71f2-b381-30f868bbc233"),
            CreateRole(UserRole.Instructor, "019b532d-00d0-71f2-b381-30f868bbc234"),
            CreateRole(UserRole.Student, "019b532d-00d0-71f2-b381-30f868bbc235")
        );
    }

    private static ApplicationRole CreateRole(UserRole role, string id)
    {
        var name = role.ToString();

        return new ApplicationRole
        {
            Id = Guid.Parse(id),
            Name = name,
            NormalizedName = name.ToUpperInvariant(),
            ConcurrencyStamp = id
        };
    }
}
