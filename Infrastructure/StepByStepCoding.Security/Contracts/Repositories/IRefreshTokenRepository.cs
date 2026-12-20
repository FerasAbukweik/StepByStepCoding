using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Security.Entities;

namespace StepByStepCoding.Security.Contracts.Repositories;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<int> DeleteExpired(CancellationToken cancellationToken = default);
}
