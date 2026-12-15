namespace Planner;

public partial class PlannerBoard
{
    public partial string BoardName => $"Планировщик: {_items.Count} задач";
    partial void OnWelcome() => Console.WriteLine($"Добро пожаловать. {BoardName}");
}
