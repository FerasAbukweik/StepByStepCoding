using System.Reflection;
using FluentValidation;
using StepByStepCoding.Application.Exceptions;

namespace StepByStepCoding.Application.Utilities;

public sealed class Mediator(IServiceProvider serviceProvider) : IMediator
{
    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        await ApplyValidator(request, cancellationToken);

        var handlerType = typeof(IHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));

        return await (Task<TResponse>)InvokeHandler(request, handlerType, cancellationToken);
    }

    public async Task Send(IRequest request, CancellationToken cancellationToken = default)
    {
        await ApplyValidator(request, cancellationToken);

        var handlerType = typeof(IHandler<>).MakeGenericType(request.GetType());

        await InvokeHandler(request, handlerType, cancellationToken);
    }

    private async Task ApplyValidator(object request, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var validatorType = typeof(IValidator<>).MakeGenericType(request.GetType());

        if (serviceProvider.GetService(validatorType) is not IValidator validator)
            return;

        var result = await validator.ValidateAsync(new ValidationContext<object>(request), ct);

        if (!result.IsValid)
            throw new ValidationException(result.Errors);
    }

    private Task InvokeHandler(object request, Type handlerType, CancellationToken ct)
    {
        var handler = serviceProvider.GetService(handlerType)
            ?? throw new MediatorException($"Handler was not found for {request.GetType().Name}.");

        var method = handlerType.GetMethod(nameof(IHandler<>.Handle))
            ?? throw new MediatorException($"Handle was not found on {handlerType}.");

        // Preserve the original exception so the API can map it to the correct status code.
        return method.Invoke(handler, BindingFlags.DoNotWrapExceptions, null, [request, ct], null) as Task
            ?? throw new MediatorException($"Handle returned no task for {request.GetType().Name}.");
    }
}
