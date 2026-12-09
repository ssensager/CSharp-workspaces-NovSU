namespace Planner;

public partial class PlannerBoard
{
    private readonly List<WorkItem> _items = [];
    public void Add(WorkItem item) => _items.Add(item);
    public IReadOnlyList<WorkItem> Items => _items;

    public partial string BoardName { get; }
    public void ShowWelcome() => OnWelcome();
    partial void OnWelcome();
}
