using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Infrastructure.ExtensionMethods;

namespace StepByStepCoding.Infrastructure.Repositories;

public class Repository<T>(DbContext dbContext) : IRepository<T> where T : class
{
    private DbSet<T> Entities => dbContext.Set<T>();

    public void Add(T entity) => Entities.Add(entity);
    public void AddRange(IEnumerable<T> items) => Entities.AddRange(items);
    public void Remove(T entity) => Entities.Remove(entity);
    public void RemoveRange(IEnumerable<T> items) => Entities.RemoveRange(items);

    public Task<IReadOnlyList<T>> GetAsync(CancellationToken ct = default)
        => Entities.AsNoTracking().ToReadOnlyListAsync(ct);

    public Task<T?> GetAsync(Guid id, CancellationToken ct = default)
        => GetAsync(id, [], ct);

    public Task<T?> GetAsync(Guid id, Expression<Func<T, object?>>?[] include, CancellationToken ct = default)
        => Filter(entity => EF.Property<Guid>(entity, "Id") == id, include).SingleOrDefaultAsync(ct);

    public Task<T?> GetTracking(Guid id, CancellationToken ct = default)
        => Entities.FindAsync([id], ct).AsTask();

    public Task<T?> GetTracking(Guid id, Expression<Func<T, object?>>?[] include, CancellationToken ct = default)
        => Filter(entity => EF.Property<Guid>(entity, "Id") == id, include).AsTracking().SingleOrDefaultAsync(ct);

    public Task<T?> GetSingleAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        => Entities.AsNoTracking().SingleOrDefaultAsync(predicate, ct);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        => Entities.AnyAsync(predicate, ct);

    public IQueryable<T> Filter(
        Expression<Func<T, bool>> predicate,
        Expression<Func<T, object?>>?[]? include = null,
        Expression<Func<T, object?>>? orderBy = null,
        bool descending = false,
        int? skip = null,
        int? take = null)
    {
        if (skip < 0 || take < 0)
        {
            var errors = new List<string>();

            if (skip < 0) errors.Add("Skip must be non-negative.");
            if (take < 0) errors.Add("Take must be non-negative.");

            throw new ArgumentOutOfRangeException(skip < 0 ? nameof(skip) : nameof(take), string.Join(" ", errors));
        }

        var query = Entities.AsNoTracking().Where(predicate).ApplyIncludes(include);

        if (orderBy is not null)
            query = descending ? query.OrderByDescending(orderBy) : query.OrderBy(orderBy);

        if (skip.HasValue)
            query = query.Skip(skip.Value);

        if (take.HasValue)
            query = query.Take(take.Value);

        return query;
    }

    public Task<IReadOnlyList<T>> FilterAsync(
        Expression<Func<T, bool>> predicate,
        Expression<Func<T, object?>>?[]? include = null,
        Expression<Func<T, object?>>? orderBy = null,
        bool descending = false,
        int? skip = null,
        int? take = null,
        CancellationToken ct = default)
        => Filter(predicate, include, orderBy, descending, skip, take).ToReadOnlyListAsync(ct);
}
