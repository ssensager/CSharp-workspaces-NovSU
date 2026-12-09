namespace Planner;

public sealed class CategoryCode : IEquatable<CategoryCode>
{
    public CategoryCode(string code, string name)
    {
        Code = code;
        Name = name;
    }

    public string Code { get; }
    public string Name { get; }

    public bool Equals(CategoryCode? other) => other is not null && Code == other.Code;
    public override bool Equals(object? obj) => obj is CategoryCode other && Equals(other);
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Code);
    public static bool operator ==(CategoryCode? left, CategoryCode? right) => EqualityComparer<CategoryCode>.Default.Equals(left, right);
    public static bool operator !=(CategoryCode? left, CategoryCode? right) => !(left == right);
    public override string ToString() => $"{Code}: {Name}";
}
