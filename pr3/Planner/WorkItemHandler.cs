namespace Planner;

public sealed class WorkItemHandler : IHandler<WorkItem>
{
    public void Handle(WorkItem value) => Console.WriteLine($"Принято обработчиком: {value.Title}");
}
