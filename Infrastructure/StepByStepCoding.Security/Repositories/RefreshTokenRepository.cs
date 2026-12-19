using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Infrastructure.Repositories;
using StepByStepCoding.Security.Contracts.Repositories;
using StepByStepCoding.Security.Models;

namespace StepByStepCoding.Security.Repositories;

public sealed class RefreshTokenRepository(ApplicationSecurityDbContext context) : Repository<RefreshToken>(context), IRefreshTokenRepository
{
    public Task<int> DeleteExpired(CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;

        return context.RefreshTokens.Where(token => token.ExpiresAt <= now).ExecuteDeleteAsync(cancellationToken);
    }
}
