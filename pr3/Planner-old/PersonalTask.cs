using System.Diagnostics.CodeAnalysis;

namespace Planner;

public sealed class PersonalTask : WorkItem
{
    [SetsRequiredMembers]
    public PersonalTask(string id, string title, DateTime dueDate, string reminder)
        : base(id, title, dueDate) => Reminder = reminder;

    public string Reminder { get; }
    public override string Kind => "Личная задача";
    public override int CalculateEffort() => DurationMinutes;
    public override void Start()
    {
        base.Start();
        Console.WriteLine($"Напоминание: {Reminder}");
    }

    public new string LabelForNewDemo() => "Метка PersonalTask";
}
