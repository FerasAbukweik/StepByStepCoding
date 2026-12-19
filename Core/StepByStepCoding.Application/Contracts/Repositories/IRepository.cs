using System.Linq.Expressions;

namespace StepByStepCoding.Application.Contracts.Repositories;

public interface IRepository<T> where T : class
{
    void Add(T entity);
    void AddRange(IEnumerable<T> items);
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> items);

    Task<IReadOnlyList<T>> GetAsync(CancellationToken ct = default);
    Task<T?> GetAsync(Guid id, CancellationToken ct = default);
    Task<T?> GetAsync(Guid id, Expression<Func<T, object?>>?[] include, CancellationToken ct = default);
    Task<T?> GetTracking(Guid id, CancellationToken ct = default);
    Task<T?> GetTracking(Guid id, Expression<Func<T, object?>>?[] include, CancellationToken ct = default);
    Task<T?> GetSingleAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);

    IQueryable<T> Filter(
        Expression<Func<T, bool>> predicate,
        Expression<Func<T, object?>>?[]? include = null,
        Expression<Func<T, object?>>? orderBy = null,
        bool descending = false,
        int? skip = null,
        int? take = null);

    Task<IReadOnlyList<T>> FilterAsync(
        Expression<Func<T, bool>> predicate,
        Expression<Func<T, object?>>?[]? include = null,
        Expression<Func<T, object?>>? orderBy = null,
        bool descending = false,
        int? skip = null,
        int? take = null,
        CancellationToken ct = default);
}
