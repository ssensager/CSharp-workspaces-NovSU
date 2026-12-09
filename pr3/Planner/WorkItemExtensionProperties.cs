namespace Planner;

// Extension-блок C# 14 добавляет вычисляемое свойство для WorkItem.
public static class WorkItemExtensionProperties
{
    extension (WorkItem item)
    {
        public string IsOverdue => item.DueDate.Date < DateTime.Today && item.State != TaskState.Completed ? "просрочена" : "в срок";
    }
}
