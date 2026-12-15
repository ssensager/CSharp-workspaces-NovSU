public class TaskHandler : IHandler<WorkItem>
{
    public void Handle(WorkItem item)
    {
        System.Console.WriteLine($"Обработка задачи: {item.Title}");
    }
}