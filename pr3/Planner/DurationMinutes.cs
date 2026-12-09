namespace Planner;

public readonly struct DurationMinutes
{
    public DurationMinutes(int value) => Value = value is >= 0 and <= 1440
        ? value
        : throw new ArgumentOutOfRangeException(nameof(value), "Длительность должна быть от 0 до 1440 минут.");

    public int Value { get; }

    public static DurationMinutes operator +(DurationMinutes a, DurationMinutes b) => new(checked(a.Value + b.Value));
    public static bool operator >(DurationMinutes a, DurationMinutes b) => a.Value > b.Value;
    public static bool operator <(DurationMinutes a, DurationMinutes b) => a.Value < b.Value;
    public static implicit operator int(DurationMinutes duration) => duration.Value;
    public static explicit operator DurationMinutes(int value) => new(value);
    public override string ToString() => $"{Value} мин.";
}
