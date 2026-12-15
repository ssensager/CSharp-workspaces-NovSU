public class TripTask : WorkItem
{
    public string Destination { get; set; } = "";

    public TripTask(string id, string title, DateTime dueDate) : base(id, title, dueDate) { }

    public override string GetTaskType()
    {
        return "Поездка";
    }

    public override string GetDescription()
    {
        return Title + " - " + Destination;
    }
}