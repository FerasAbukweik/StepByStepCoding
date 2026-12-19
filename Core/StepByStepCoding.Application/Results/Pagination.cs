namespace StepByStepCoding.Application.Results;

public sealed class Pagination<T>
{
    public required T[] Items { get; init; }

    public required int AllItemsCount { get; init; }
}
