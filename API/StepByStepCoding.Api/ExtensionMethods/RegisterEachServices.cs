using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Options;
using Serilog;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.ExtensionMethods;
using StepByStepCoding.Options;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Services;

namespace StepByStepCoding.ExtensionMethods;

internal static class RegisterEachServices
{
    public static IServiceCollection AddSerilog(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSerilog((provider, logger) => logger
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(provider));

        return services;
    }

    public static IServiceCollection AddApiControllers(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddOpenApi();

        return services;
    }

    public static IServiceCollection AddAuthenticationCookies(this IServiceCollection services)
    {
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<CookieKeys>>((options, cookieKeys) =>
            {
                options.Events.OnMessageReceived = context =>
                {
                    // Let the bearer handler use the header when both transports are present.
                    if (!context.Request.Headers.ContainsKey("Authorization")
                        && !string.IsNullOrWhiteSpace(cookieKeys.Value.AccessToken)
                        && context.Request.Cookies.TryGetValue(cookieKeys.Value.AccessToken, out var accessToken))
                    {
                        context.Token = accessToken;
                    }

                    return Task.CompletedTask;
                };
            });

        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICookieService, CookieService>();

        return services;
    }

    public static IServiceCollection AddCorsPolicy(this IServiceCollection services)
    {
        services.AddCors();
        services.AddOptions<CorsOptions>()
            .Configure<IOptions<CorsSettings>>((options, settings) =>
            {
                options.AddPolicy("CorsPolicy", policy => policy
                    .WithOrigins(settings.Value.AllowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials());
            });

        return services;
    }

    public static IServiceCollection AddOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .RegisterOption<CookieKeys>(configuration)
            .RegisterOption<CorsSettings>(configuration);

        services.AddOptions<CookieKeys>()
            .Validate(keys => IsCookieName(keys.AccessToken) && IsCookieName(keys.RefreshToken)
                && !string.Equals(keys.AccessToken, keys.RefreshToken, StringComparison.Ordinal),
                "Token cookie names must be valid and distinct.")
            .Validate(keys => keys.RefreshTokenPath is { Length: > 1 } path && path.StartsWith('/')
                && !path.StartsWith("//", StringComparison.Ordinal) && path.IndexOfAny(['?', '#', ';']) < 0
                && !path.Any(char.IsControl),
                "CookieKeys:RefreshTokenPath must be an endpoint path starting with '/'.")
            .ValidateOnStart();

        return services;
    }

    private static bool IsCookieName(string? name)
    {
        return !string.IsNullOrEmpty(name) && name.Length <= 128
            && name.All(character => char.IsAsciiLetterOrDigit(character) || "!#$%&'*+-.^_`|~".Contains(character));
    }
}
