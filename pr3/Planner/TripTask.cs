using System.Diagnostics.CodeAnalysis;

namespace Planner;

public sealed class TripTask : WorkItem
{
    [SetsRequiredMembers]
    public TripTask(string id, string title, DateTime dueDate, string destination)
        : base(id, title, dueDate) => Destination = destination;

    public string Destination { get; }
    public override string Kind => "Поездка";
    public override int CalculateEffort() => checked(DurationMinutes + 60);
}
