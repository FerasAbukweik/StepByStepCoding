using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace StepByStepCoding.Infrastructure.ExtensionMethods;

public static class ModelBuilderExtensionMethods
{
    public static void UseUtcDateTimes(this ModelBuilder builder)
    {
        var converter = new ValueConverter<DateTime, DateTime>(
            value => value.ToUniversalTime(),
            value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

        foreach (var property in builder.Model.GetEntityTypes().SelectMany(entity => entity.GetProperties()))
        {
            if ((Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType) == typeof(DateTime))
                property.SetValueConverter(converter);
        }
    }
}
