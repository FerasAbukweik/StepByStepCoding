namespace StepByStepCoding.ExtensionMethods;

public static class RegisterServices
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptions(configuration)
            .AddSerilog(configuration)
            .AddApiControllers()
            .AddRequestLimits()
            .AddRealtime()
            .AddAuthenticationCookies()
            .AddCorsPolicy()
            .AddServices()
            .AddDecorators();

        return services;
    }
}
