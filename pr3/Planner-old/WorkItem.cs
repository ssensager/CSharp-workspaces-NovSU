using System.Diagnostics.CodeAnalysis;

namespace Planner;

public abstract class WorkItem : IIdentifiable, ICompletable, ISummarizable
{
    private int _priority = 1;

    [SetsRequiredMembers]
    protected WorkItem(string id, string title, DateTime dueDate)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("ID обязателен.", nameof(id));
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Название обязательно.", nameof(title));
        Id = id;
        Title = title;
        DueDate = dueDate;
    }

    public required string Id { get; init; }
    public required string Title { get; init; }
    public DateTime DueDate { get; init; }
    public TaskState State { get; private set; } = TaskState.Planned;

    public int Priority
    {
        get => _priority;
        set
        {
            if (value is < 1 or > 5) throw new ArgumentOutOfRangeException(nameof(value), "Приоритет должен быть от 1 до 5.");
            _priority = value;
        }
    }

    // field — ключевое слово C# 14 для доступа к скрытому полю этого свойства.
    public int DurationMinutes
    {
        get => field;
        set
        {
            if (value is < 0 or > 1440) throw new ArgumentOutOfRangeException(nameof(value), "Длительность должна быть от 0 до 1440 минут.");
            field = value;
        }
    }

    public int RemainingDays => Math.Max(0, (DueDate.Date - DateTime.Today).Days);
    public string StateLabel => State switch { TaskState.Planned => "запланирована", TaskState.InProgress => "в работе", _ => "завершена" };
    public abstract string Kind { get; }
    public abstract int CalculateEffort();

    public virtual void Start()
    {
        if (State == TaskState.Completed) throw new InvalidOperationException("Завершённую задачу нельзя запустить снова.");
        State = TaskState.InProgress;
    }

    public void CompleteTask()
    {
        if (State == TaskState.Completed) throw new InvalidOperationException("Задача уже завершена.");
        State = TaskState.Completed;
    }

    void ICompletable.Complete() => CompleteTask();
    public string Summary() => $"#{Id} {Title} — {StateLabel}, приоритет {Priority}";
    public override string ToString() => $"{Kind} #{Id}: {Title}; срок {DueDate:dd.MM.yyyy}; {StateLabel}; оценка {CalculateEffort()} мин.";

    // В отдельном примере new скрывает метод базы; вызов зависит от типа ссылки.
    public string LabelForNewDemo() => "Метка базового класса";
}
