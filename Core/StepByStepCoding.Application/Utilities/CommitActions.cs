namespace StepByStepCoding.Application.Utilities;

// One queue per request or hub invocation. Discard it if the database write fails.
public sealed class CommitActions
{
    private readonly Queue<Func<Task>> actions = new();

    public void Enqueue(Func<Task> action) => actions.Enqueue(action);

    public void Enqueue(Action action) => Enqueue(() =>
    {
        action();
        return Task.CompletedTask;
    });

    public void Clear() => actions.Clear();

    public async Task RunAsync()
    {
        while (actions.TryDequeue(out var action))
            await action();
    }
}
