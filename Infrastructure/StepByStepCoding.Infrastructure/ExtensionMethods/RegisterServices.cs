using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace StepByStepCoding.Infrastructure.ExtensionMethods;

public static class RegisterServices
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptions(configuration)
            .AddRedis(configuration)
            .AddCodeExecution()
            .AddServices()
            .AddDecorators();

        return services;
    }
}
