using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StepByStepCoding.Application.Contracts.Services.Infrastructure;
using StepByStepCoding.Application.ExtensionMethods;
using StepByStepCoding.Infrastructure.Decorators;
using StepByStepCoding.Infrastructure.Options;
using StepByStepCoding.Infrastructure.Services;

namespace StepByStepCoding.Infrastructure.ExtensionMethods;

internal static class RegisterEachServices
{
    public static IServiceCollection AddOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .RegisterOption<CodeExecutionOptions>(configuration)
            .RegisterOption<RedisOptions>(configuration);

        services.AddOptions<CodeExecutionOptions>()
            .Validate(options => Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https", "A valid code execution URL is required.")
            .Validate(options => options.CompileTimeoutMilliseconds > 0, "Compile timeout must be positive.")
            .Validate(options => options.RunTimeoutMilliseconds > 0, "Run timeout must be positive.")
            .Validate(options => options.HttpTimeoutSeconds * 1000L > (long)options.CompileTimeoutMilliseconds + options.RunTimeoutMilliseconds,
                "HTTP timeout must exceed the combined compile and run timeouts.")
            .Validate(options => options.CompileMemoryLimitBytes > 0, "Compile memory limit must be positive.")
            .Validate(options => options.RunMemoryLimitBytes > 0, "Run memory limit must be positive.")
            .Validate(options => options.JavaRunMemoryLimitBytes > 0, "Java memory limit must be positive.")
            .ValidateOnStart();

        services.AddOptions<RedisOptions>()
            .Validate(options => options.DefaultAbsoluteExpiration > TimeSpan.Zero,
                "Redis absolute expiration must be positive.")
            .Validate(options => options.DefaultSlidingExpiration > TimeSpan.Zero,
                "Redis sliding expiration must be positive.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.KeyPrefix),
                "Redis key prefix is required.")
            .ValidateOnStart();

        return services;
    }

    public static IServiceCollection AddDecorators(this IServiceCollection services)
    {
        services.Decorate<ICodeExecutionService, CodeExecutionLoggingDecorator>();
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IRedisService, RedisService>();

        return services;
    }
}
