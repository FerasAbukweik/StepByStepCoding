using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace StepByStepCoding.Security.ExtensionMethods;

public static class RegisterServices
{
    public static IServiceCollection AddSecurityServices(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptions(configuration)
            .AddDatabase(configuration)
            .AddIdentity()
            .AddRepositories()
            .AddServices()
            .AddDecorators()
            .AddBackgroundServices()
            .AddJwtAuthentication()
            .AddAuthorization();

        return services;
    }
}
