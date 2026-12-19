using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace StepByStepCoding.Persistence.ExtensionMethods;

public static class RegisterServices
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddDatabase(configuration)
            .AddRepositories();

        return services;
    }
}
