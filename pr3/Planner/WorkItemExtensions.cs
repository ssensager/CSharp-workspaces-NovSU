namespace Planner;

public static class WorkItemExtensions
{
    public static string ToShortLabel(this WorkItem item) => $"{item.Id}: {item.Title}";
}
