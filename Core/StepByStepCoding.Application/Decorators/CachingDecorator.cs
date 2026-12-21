using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Contracts.Services.Infrastructure;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Decorators;

public sealed class CachingDecorator<TRequest, TResponse>(
    IHandler<TRequest, TResponse> inner,
    IRedisService redis,
    CommitActions actions,
    IAcademicAccess access) : IHandler<TRequest, TResponse>
    where TRequest : class, IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, CancellationToken ct = default)
    {
        if (request is ICacheable query)
        {
            var scope = access.CurrentScope();
            var validator = inner as ICacheValidator<TRequest, TResponse>;
            var admin = scope.Role == UserRole.Admin;

            if (!admin && (query.AdminOnly || validator is null))
                return await inner.Handle(request, ct);

            var key = query.FullKey;
            if (!admin && request is PageRequestDTO)
                key += $":{scope.Role}";

            var cached = await redis.Get<TResponse>(key, ct);

            if (cached is not null && (validator is null || await validator.CanUseAsync(request, cached, ct)))
                return cached;

            var response = await inner.Handle(request, ct);
            if (validator is null || validator.CanStore(response))
                await redis.Set(key, response, query.AbsoluteExpiration, cancellationToken: ct);

            return response;
        }

        var result = await inner.Handle(request, ct);

        if (request is IInvalidateCache command)
            actions.Enqueue(() => command.InvalidateAsync(redis));

        return result;
    }
}

public sealed class CachingDecorator<TRequest>(
    IHandler<TRequest> inner,
    IRedisService redis,
    CommitActions actions) : IHandler<TRequest>
    where TRequest : class, IRequest, IInvalidateCache
{
    public async Task Handle(TRequest request, CancellationToken ct = default)
    {
        await inner.Handle(request, ct);
        actions.Enqueue(() => request.InvalidateAsync(redis));
    }
}
