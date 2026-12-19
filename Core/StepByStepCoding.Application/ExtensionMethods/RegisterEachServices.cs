using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Decorators;
using StepByStepCoding.Application.Services;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.ExtensionMethods;

internal static class RegisterEachServices
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IMediator, Mediator>();
        services.AddScoped<IAcademicAccess, AcademicAccess>();
        services.AddScoped<CommitActions>();
        services.AddSingleton(TimeProvider.System);
        return services;
    }

    public static IServiceCollection AddHandlers(this IServiceCollection services)
    {
        services.Scan(scan => scan.FromAssemblyOf<Mediator>()
            .AddClasses(classes => classes.AssignableTo(typeof(IHandler<,>))
                .Where(type => !type.ContainsGenericParameters), publicOnly: false)
            .AsImplementedInterfaces()
            .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(IHandler<>))
                .Where(type => !type.ContainsGenericParameters), publicOnly: false)
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        return services;
    }

    public static IServiceCollection AddDecorators(this IServiceCollection services)
    {
        var handlers = services.Select(descriptor => descriptor.ServiceType)
            .Where(type => type.IsConstructedGenericType &&
                (type.GetGenericTypeDefinition() == typeof(IHandler<,>) ||
                 type.GetGenericTypeDefinition() == typeof(IHandler<>)))
            .ToArray();

        foreach (var group in handlers.GroupBy(type => type.GenericTypeArguments[0]))
        {
            var handler = group.Single();
            var request = group.Key;

            if (!typeof(ICacheable).IsAssignableFrom(request) && !typeof(IInvalidateCache).IsAssignableFrom(request))
                continue;

            var arguments = handler.GenericTypeArguments;
            var decorator = arguments.Length == 1 ? typeof(CachingDecorator<>) : typeof(CachingDecorator<,>);
            services.TryDecorate(handler, decorator.MakeGenericType(arguments));
        }

        services.TryDecorate(typeof(IHandler<,>), typeof(LoggingDecorator<,>));
        services.TryDecorate(typeof(IHandler<>), typeof(LoggingDecorator<>));
        return services;
    }

    public static IServiceCollection AddValidators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(Mediator).Assembly, ServiceLifetime.Scoped, includeInternalTypes: true);
        return services;
    }
}
