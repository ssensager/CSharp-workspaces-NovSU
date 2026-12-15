public readonly struct DurationMinutes
{
    public int Value { get; }

    public DurationMinutes(int value)
    {
        if (value < 0 || value > 1440)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }

        Value = value;
    }

    public static DurationMinutes operator +(
        DurationMinutes left, DurationMinutes right)
    {
        return new DurationMinutes(checked(left.Value + right.Value));
    }

    public static bool operator >(
        DurationMinutes left, DurationMinutes right)
    {
        return left.Value > right.Value;
    }

    public static bool operator <(
        DurationMinutes left, DurationMinutes right)
    {
        return left.Value < right.Value;
    }

    public static implicit operator int(DurationMinutes duration)
    {
        return duration.Value;
    }

    public static explicit operator DurationMinutes(int value)
    {
        return new DurationMinutes(value);
    }
}