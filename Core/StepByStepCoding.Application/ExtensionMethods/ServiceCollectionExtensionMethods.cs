using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StepByStepCoding.Application.Options;

namespace StepByStepCoding.Application.ExtensionMethods;

public static class ServiceCollectionExtensionMethods
{
    public static IServiceCollection RegisterOption<T>(
        this IServiceCollection services,
        IConfiguration configuration) where T : class, IOption
    {
        return services.Configure<T>(configuration.GetSection(T.SectionName));
    }
}
