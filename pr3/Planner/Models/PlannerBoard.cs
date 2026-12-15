public partial class PlannerBoard
{
    public Catalog<WorkItem> Tasks { get; } = new Catalog<WorkItem>();

    public string Name { get; set; } = "Мой планировщик";

    public partial string DisplayText { get; }

    public partial void PrintTasks();
}