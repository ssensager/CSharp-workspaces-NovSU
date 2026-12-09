using System.Diagnostics.CodeAnalysis;

namespace Planner;

public interface IIdentifiable { int Id { get; } }

public interface ICompletable
{
    void Complete();
    void PrintDefault() => Console.WriteLine("Стандартное сообщение интерфейса: объект поддерживает завершение.");
}

public interface ISummarizable { string Summary(); }

public enum TaskState { Planned, InProgress, Completed }

public abstract class WorkItem : IIdentifiable, ICompletable, ISummarizable
{
    private int _priority = 1;

    [SetsRequiredMembers]
    protected WorkItem(int id, string title, DateTime dueDate)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id), "ID должен быть положительным.");
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Название обязательно.", nameof(title));
        Id = id;
        Title = title;
        DueDate = dueDate;
    }

    public required int Id { get; init; }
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

    // field — контекстное ключевое слово C# 14 для скрытого backing field этого свойства.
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

    void ICompletable.Complete() => CompleteTask(); // Явная реализация: доступна через ICompletable.
    public string Summary() => $"#{Id} {Title} — {StateLabel}, приоритет {Priority}";
    public override string ToString() => $"{Kind} #{Id}: {Title}; срок {DueDate:dd.MM.yyyy}; {StateLabel}; оценка {CalculateEffort()} мин.";

    // Демонстрация скрытия new: это отдельный эксперимент, основной сценарий использует override.
    public string LabelForNewDemo() => "Метка базового класса";
}

public sealed class PersonalTask : WorkItem
{
    [SetsRequiredMembers]
    public PersonalTask(int id, string title, DateTime dueDate, string reminder)
        : base(id, title, dueDate) { Reminder = reminder; }
    public string Reminder { get; }
    public override string Kind => "Личная задача";
    public override int CalculateEffort() => DurationMinutes;
    public override void Start() { base.Start(); Console.WriteLine($"Напоминание: {Reminder}"); }
    public new string LabelForNewDemo() => "Метка PersonalTask";
}

public sealed class TripTask : WorkItem
{
    [SetsRequiredMembers]
    public TripTask(int id, string title, DateTime dueDate, string destination)
        : base(id, title, dueDate) { Destination = destination; }
    public string Destination { get; }
    public override string Kind => "Поездка";
    public override int CalculateEffort() => checked(DurationMinutes + 60);
}

// Соседний пример обычного свойства с явно объявленным полем; смысл тот же, что у field выше.
public sealed class ExplicitFieldExample
{
    private int _value;
    public int Value { get => _value; set { if (value < 0) throw new ArgumentOutOfRangeException(nameof(value)); _value = value; } }
}

public sealed class CategoryCode : IEquatable<CategoryCode>
{
    public CategoryCode(string code, string name) { Code = code; Name = name; }
    public string Code { get; }
    public string Name { get; }
    public bool Equals(CategoryCode? other) => other is not null && Code == other.Code;
    public override bool Equals(object? obj) => obj is CategoryCode other && Equals(other);
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Code);
    public static bool operator ==(CategoryCode? left, CategoryCode? right) => EqualityComparer<CategoryCode>.Default.Equals(left, right);
    public static bool operator !=(CategoryCode? left, CategoryCode? right) => !(left == right);
    public override string ToString() => $"{Code}: {Name}";
}

public readonly struct DurationMinutes
{
    public DurationMinutes(int value) => Value = value is >= 0 and <= 1440 ? value : throw new ArgumentOutOfRangeException(nameof(value), "Длительность должна быть от 0 до 1440 минут.");
    public int Value { get; }
    public static DurationMinutes operator +(DurationMinutes a, DurationMinutes b) => new(checked(a.Value + b.Value));
    public static bool operator >(DurationMinutes a, DurationMinutes b) => a.Value > b.Value;
    public static bool operator <(DurationMinutes a, DurationMinutes b) => a.Value < b.Value;
    public static implicit operator int(DurationMinutes duration) => duration.Value;
    public static explicit operator DurationMinutes(int value) => new(value);
    public override string ToString() => $"{Value} мин.";
}

public interface ISource<out T> { T Get(); }
public interface IHandler<in T> { void Handle(T value); }
public sealed class TaskSource<T>(T value) : ISource<T> { public T Get() => value; }
public sealed class WorkItemHandler : IHandler<WorkItem> { public void Handle(WorkItem value) => Console.WriteLine($"Принято обработчиком: {value.Title}"); }

public sealed class Catalog<T> : IEnumerable<T> where T : class, IIdentifiable
{
    private readonly List<T> _items = [];
    public T this[int index] => _items[index];
    public T? this[int id, bool byId] => byId ? _items.FirstOrDefault(x => x.Id == id) : throw new ArgumentException("Для поиска по ID укажите true.");
    public bool Add(T item)
    {
        if (_items.Any(x => x.Id == item.Id)) return false;
        _items.Add(item); return true;
    }
    public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

public sealed record SummaryFilter(TaskState State, int MinimumPriority);

public static class WorkItemExtensions
{
    public static string ToShortLabel(this WorkItem item) => $"{item.Id}: {item.Title}";
}

// C# 14 extension-блок добавляет вычисляемое свойство без изменения класса WorkItem.
public static class WorkItemExtensionProperties
{
    extension (WorkItem item)
    {
        public string IsOverdue => item.DueDate.Date < DateTime.Today && item.State != TaskState.Completed ? "просрочена" : "в срок";
    }
}
