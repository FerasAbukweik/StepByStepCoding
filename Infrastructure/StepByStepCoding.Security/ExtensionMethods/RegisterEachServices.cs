using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.UnitOfWorks;
using StepByStepCoding.Application.ExtensionMethods;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Infrastructure.UnitOfWork;
using StepByStepCoding.Security.BackgroundServices;
using StepByStepCoding.Security.Contracts.Repositories;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.Decorators;
using StepByStepCoding.Security.Entities;
using StepByStepCoding.Security.Options;
using StepByStepCoding.Security.Repositories;
using StepByStepCoding.Security.Seeding;
using StepByStepCoding.Security.Services;

namespace StepByStepCoding.Security.ExtensionMethods;

internal static class RegisterEachServices
{
    public static IServiceCollection AddOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .RegisterOption<AdminSeedOptions>(configuration)
            .RegisterOption<JwtOptions>(configuration)
            .RegisterOption<RefreshTokenCleanupOptions>(configuration);

        services.AddOptions<RefreshTokenCleanupOptions>()
            .Validate(cleanup => cleanup.Interval.TotalMilliseconds is >= 1 and <= uint.MaxValue - 1,
                "RefreshTokenCleanup:Interval must be at least 1 ms and supported by Task.Delay.")
            .ValidateOnStart();

        services.AddOptions<JwtOptions>()
            .Validate(jwt => !string.IsNullOrWhiteSpace(jwt.Issuer), "JWT issuer is required.")
            .Validate(jwt => !string.IsNullOrWhiteSpace(jwt.Audience), "JWT audience is required.")
            .Validate(jwt => !string.IsNullOrWhiteSpace(jwt.Key) && Encoding.UTF8.GetByteCount(jwt.Key) >= 32,
                "JWT key must contain at least 32 bytes.")
            .Validate(jwt => jwt.AccessTokenLifeTime > 0, "Access token lifetime must be positive.")
            .Validate(jwt => jwt.RefreshTokenLifeTime > jwt.AccessTokenLifeTime,
                "Refresh token lifetime must exceed the access token lifetime.")
            .ValidateOnStart();

        return services;
    }

    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationSecurityDbContext>(options => options.UseSqlServer(
            configuration.GetConnectionString("SecurityConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:SecurityConnection is required."),
            sql => sql.EnableRetryOnFailure()));

        return services;
    }

    public static IServiceCollection AddIdentity(this IServiceCollection services)
    {
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.Password.RequiredLength = 8;
        })
        .AddRoles<ApplicationRole>()
        .AddEntityFrameworkStores<ApplicationSecurityDbContext>();

        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork<ApplicationSecurityDbContext>, UnitOfWork<ApplicationSecurityDbContext>>();

        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        services.AddScoped<UsersRepository>();
        services.AddScoped<IUsersRepository>(provider => provider.GetRequiredService<UsersRepository>());
        services.AddScoped<IUserDirectory>(provider => provider.GetRequiredService<UsersRepository>());

        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IUsersService, UsersService>();

        services.AddScoped<IAdminSeeder, AdminSeeder>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokensService, TokensService>();

        return services;
    }

    public static IServiceCollection AddDecorators(this IServiceCollection services)
    {
        services.Decorate<IAccountService, AccountServiceLoggingDecorator>();
        services.Decorate<IAuthService, AuthServiceLoggingDecorator>();
        services.Decorate<ITokensService, TokensServiceLoggingDecorator>();

        return services;
    }

    public static IServiceCollection AddBackgroundServices(this IServiceCollection services)
    {
        services.AddHostedService<ExpiredRefreshTokensCleanupService>();

        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;

                options.Events.OnTokenValidated = context =>
                {
                    var userId = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                    var roles = context.Principal?.FindAll(ClaimTypes.Role).Take(2).ToArray();

                    if (!Guid.TryParse(userId, out var id) || id == Guid.Empty)
                        context.Fail("A valid account ID is required.");
                    else if (roles is not [var role] || !Enum.IsDefined(typeof(UserRole), role.Value))
                        context.Fail("A single valid account role is required.");

                    return Task.CompletedTask;
                };

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
                };
            });

        return services;
    }
}
