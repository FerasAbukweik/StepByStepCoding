namespace StepByStepCoding.Application.Utilities;

public sealed class CacheGroup(string prefix)
{
    public string All => prefix;

    public string List { get; } = $"{prefix}:list";

    public string Item(Guid id) => $"{prefix}:{id}";

    public IEnumerable<string> ItemAndLists(Guid id) => [Item(id), List];
}
