public partial class PlannerBoard
{
    public partial string DisplayText
    {
        get
        {
            return $"Планировщик: {Name}";
        }
    }

    public partial void PrintTasks()
    {
        foreach (WorkItem task in Tasks)
        {
            System.Console.WriteLine(task);
        }
    }
}