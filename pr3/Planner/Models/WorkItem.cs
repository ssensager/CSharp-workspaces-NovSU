public abstract class WorkItem : ICompletable, ISummarizable
{
    public string Id { get; init; }
    public string Title { get; set; }
    public DateTime DueDate { get; set; }
    public double DurationHours => DurationMinutes / 60.0;
    private int _priority;
    public TaskState State { get; private set; }

    public abstract string GetTaskType();
    public virtual string GetDescription() => Title;

    string ISummarizable.GetSummary()
    {
        return $"{Id}: {GetDescription()} | {State}";
    }

    public int DurationMinutes
    {
        get => field;

        set
        {
            if (value < 0 || value > 1440)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(DurationMinutes),
                    "Длительность должна быть от 0 до 1440 минут"
                );
            }

            field = value;
        }
    }

    public int Priority
    {
        get { return _priority; }
        set
        {
            if (value < 1 || value > 5)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(Priority),
                    "Приоритет должен быть от 1 до 5"
                );
            }

            _priority = value;
        }
    }

    public void Start()
    {
        if (State == TaskState.Completed)
        {
            throw new InvalidOperationException(
                "Завершённую заадчу нельзя запустить снова"
            );
        }

        State = TaskState.InProgress;
    }

    public void Complete()
    {
        State = TaskState.Completed;
    }

    public override string ToString()
    {
        return $"{Id}: {Title} | {State}";
    }

    public WorkItem(string id, string title, DateTime dueDate)
    {
        Id = id;
        Title = title;
        DueDate = dueDate;
        Priority = 1;
        DurationMinutes = 0;
        State = TaskState.Created;
    }

}
