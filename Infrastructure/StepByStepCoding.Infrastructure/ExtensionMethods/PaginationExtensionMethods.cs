using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Results;

namespace StepByStepCoding.Infrastructure.ExtensionMethods;

public static class PaginationExtensionMethods
{
    public static (int Skip, int Size) ToOffset(this PageRequestDTO page)
    {
        var errors = new List<string>();

        if (page.Page < 1)
            errors.Add("Page must be positive.");

        if (page.PageSize is < 1 or > 100)
            errors.Add("Page size must be between 1 and 100.");

        if (errors.Count > 0)
            throw new ArgumentOutOfRangeException(nameof(page), string.Join(" ", errors));

        var skip = (int)Math.Min((long)(page.Page - 1) * page.PageSize, int.MaxValue);
        return (skip, page.PageSize);
    }

    public static async Task<Pagination<T>> ToPaginationAsync<T>(
        this IOrderedQueryable<T> query,
        PageRequestDTO page,
        CancellationToken ct = default)
    {
        var (skip, size) = page.ToOffset();

        // The count survives an out-of-range page, and both results use one SQL command.
        return await query
            .GroupBy(_ => 1)
            .Select(group => new Pagination<T>
            {
                AllItemsCount = group.Count(),
                Items = query
                    .Skip(skip)
                    .Take(size)
                    .ToArray()
            })
            .AsSingleQuery()
            .SingleOrDefaultAsync(ct) ?? new Pagination<T> { Items = [], AllItemsCount = 0 };
    }
}
