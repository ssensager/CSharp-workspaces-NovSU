public static class WorkItemExtensions
{
    public static bool IsCompleted(this WorkItem item)
    {
        return item.State == TaskState.Completed;
    }

    extension(WorkItem item)
    {
        public bool IsHighPriority => item.Priority >= 4;
    }
}