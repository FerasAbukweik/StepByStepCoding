using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StepByStepCoding.Security.Entities;

namespace StepByStepCoding.Security.Configurations;

internal sealed class RefreshTokenConfig : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(token => token.Id);

        builder.Property(token => token.Token)
            .UseCollation("Latin1_General_100_BIN2")
            .IsRequired();

        builder.HasIndex(token => token.Token)
            .IsUnique();

        builder.HasIndex(token => token.UserId);

        builder.HasIndex(token => token.ExpiresAt);

        builder.HasOne<ApplicationUser>()
            .WithMany(user => user.RefreshTokens)
            .HasForeignKey(token => token.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
