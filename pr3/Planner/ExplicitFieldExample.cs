namespace Planner;

public sealed class ExplicitFieldExample
{
    private int _value;

    public int Value
    {
        get => _value;
        set
        {
            if (value < 0 || value > 1440) throw new ArgumentOutOfRangeException(nameof(value));
            _value = value;
        }
    }
}
