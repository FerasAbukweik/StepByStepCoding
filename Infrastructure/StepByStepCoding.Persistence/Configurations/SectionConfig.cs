using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Persistence.Configurations;

internal sealed class SectionConfig : IEntityTypeConfiguration<Section>
{
    public void Configure(EntityTypeBuilder<Section> builder)
    {
        builder.ToTable("Sections");
        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.Id)
            .ValueGeneratedNever();

        builder.Property(entity => entity.Version)
            .IsConcurrencyToken();

        builder.Property(entity => entity.Name)
            .HasMaxLength(150)
            .IsRequired();

        var daysConverter = new ValueConverter<IReadOnlyList<DaysEnum>, string>(
            value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
            value => string.IsNullOrWhiteSpace(value)
                ? Array.Empty<DaysEnum>()
                : JsonSerializer.Deserialize<DaysEnum[]>(value, (JsonSerializerOptions?)null) ?? Array.Empty<DaysEnum>());

        var daysComparer = new ValueComparer<IReadOnlyList<DaysEnum>>(
            (left, right) => left != null && right != null && left.SequenceEqual(right),
            value => value.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
            value => value.ToArray());

        builder.Property(entity => entity.Days)
            .HasConversion(daysConverter, daysComparer)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(entity => new { entity.CourseId, entity.Name })
            .IsUnique();

        builder.HasIndex(entity => entity.InstructorId);

        builder.HasOne(entity => entity.Course)
            .WithMany(entity => entity.Sections)
            .HasForeignKey(entity => entity.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
