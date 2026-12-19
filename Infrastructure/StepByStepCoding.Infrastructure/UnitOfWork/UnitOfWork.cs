using System.Runtime.ExceptionServices;
using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.Contracts.UnitOfWorks;

namespace StepByStepCoding.Infrastructure.UnitOfWork;

public sealed class UnitOfWork<TContext>(TContext db) : IUnitOfWork<TContext> where TContext : DbContext
{
    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken ct = default)
    {
        var strategy = db.Database.CreateExecutionStrategy();

        // Retry opening the transaction, but never replay an action that has already run.
        var failure = await strategy.ExecuteAsync(async token =>
        {
            var started = false;

            try
            {
                await using var transaction = await db.Database.BeginTransactionAsync(token);
                started = true;

                await operation(token);
                return null;
            }
            catch (Exception error) when (started)
            {
                // Disposal rolls back any uncommitted transaction before the original error escapes.
                db.ChangeTracker.Clear();
                return ExceptionDispatchInfo.Capture(error);
            }
        }, ct);

        failure?.Throw();
    }

    public async Task CommitAsync(CancellationToken ct = default)
    {
        await db.SaveChangesAsync(ct);

        if (db.Database.CurrentTransaction is { } transaction)
            await transaction.CommitAsync(ct);
    }

    public async Task RollbackAsync(CancellationToken ct = default)
    {
        if (db.Database.CurrentTransaction is { } transaction)
            await transaction.RollbackAsync(ct);

        db.ChangeTracker.Clear();
    }
}
