namespace StepByStepCoding.Application.Utilities;

public interface IHandler<TRequest> where TRequest : class, IRequest
{
    Task Handle(TRequest request, CancellationToken ct = default);
}

public interface IHandler<TRequest, TResponse> where TRequest : class, IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken ct = default);
}
