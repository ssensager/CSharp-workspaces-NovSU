namespace Planner;

public sealed class TaskSource<T>(T value) : ISource<T>
{
    public T Get() => value;
}
