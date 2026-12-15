public class ExplicitFieldExample
{
    private int _durationMinutes;

    public int DurationMinutes
    {
        get => _durationMinutes;
        set
        {
            if (value < 0 || value > 1440)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(DurationMinutes)
                );
            }

            _durationMinutes = value;
        }
    }
}