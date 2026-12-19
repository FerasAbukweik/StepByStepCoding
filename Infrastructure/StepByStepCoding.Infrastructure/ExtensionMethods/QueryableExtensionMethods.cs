using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace StepByStepCoding.Infrastructure.ExtensionMethods;

public static class QueryableExtensionMethods
{
    public static IQueryable<T> ApplyIncludes<T>(
        this IQueryable<T> query,
        Expression<Func<T, object?>>?[]? include) where T : class
    {
        if (include is null)
            return query;

        foreach (var navigation in include)
        {
            if (navigation is not null)
                query = query.Include(navigation);
        }

        return query;
    }

    public static async Task<IReadOnlyList<T>> ToReadOnlyListAsync<T>(
        this IQueryable<T> query,
        CancellationToken cancellationToken = default)
        => await query.ToListAsync(cancellationToken);
}
