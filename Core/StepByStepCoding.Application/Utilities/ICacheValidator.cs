namespace StepByStepCoding.Application.Utilities;

public interface ICacheValidator<in TRequest, in TResponse>
{
    Task<bool> CanUseAsync(TRequest request, TResponse cached, CancellationToken ct);

    bool CanStore(TResponse response) => true;
}
