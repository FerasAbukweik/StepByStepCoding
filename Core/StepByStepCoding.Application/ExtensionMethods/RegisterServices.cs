using Microsoft.Extensions.DependencyInjection;

namespace StepByStepCoding.Application.ExtensionMethods;

public static class RegisterServices
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services
            .AddHandlers()
            .AddDecorators()
            .AddValidators()
            .AddServices();

        return services;
    }
}
