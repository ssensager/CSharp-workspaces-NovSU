public class PersonalTask : WorkItem
{
    public string Reminder { get; set; } = "";
    public PersonalTask(string id, string title, DateTime dueDate) : base(id, title, dueDate)
    {
    }

    public override string GetTaskType()
    {
        return "Личное дело";
    }
}