namespace CatalogCollector.Models;

public readonly record struct StarRating : IComparable<StarRating>
{
    public int Value { get; }

    public StarRating(int value)
    {
        if (value < 1 || value > 5)
            throw new ArgumentOutOfRangeException(nameof(value), "Рейтинг должен быть от 1 до 5.");

        Value = value;
    }

    public string ToStars() => new string('*', Value) + new string('-', 5 - Value);

    public static StarRating ParseStars(string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length != 5)
            throw new FormatException($"Ожидалась строка из 5 звёзд, получено: '{text}'");

        int filled = 0;
        bool emptyStarted = false;

        foreach (char c in text)
        {
            if (c == '*' && !emptyStarted)
                filled++;
            else if (c == '-')
                emptyStarted = true;
            else
                throw new FormatException($"Некорректный формат звёзд: '{text}'");
        }

        return new StarRating(filled);
    }

    public int CompareTo(StarRating other) => Value.CompareTo(other.Value);

    public override string ToString() => ToStars();
}