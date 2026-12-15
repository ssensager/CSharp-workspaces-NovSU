public sealed class CategoryCode : IEquatable<CategoryCode>
{
    public string Code { get; }

    public CategoryCode(string code)
    {
        Code = code;
    }

    public bool Equals(CategoryCode? other)
    {
        if (other is null)
        {
            return false;
        }

        return Code == other.Code;
    }

    public override bool Equals(object? obj)
    {
        if (obj is CategoryCode category)
        {
            return Equals(category);
        }

        return false;
    }

    public override int GetHashCode()
    {
        return Code.GetHashCode();
    }

    public static bool operator ==(CategoryCode? left, CategoryCode? right)
    {
        if (left is null)
        {
            return right is null;
        }

        return left.Equals(right);
    }

    public static bool operator !=(CategoryCode? left, CategoryCode? right)
    {
        return !(left == right);
    }
}