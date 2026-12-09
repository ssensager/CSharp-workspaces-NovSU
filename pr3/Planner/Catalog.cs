namespace Planner;

public sealed class Catalog<T> : IEnumerable<T> where T : class, IIdentifiable
{
    private readonly List<T> _items = [];

    public T this[int index] => _items[index];
    public T? this[string id] => _items.FirstOrDefault(x => x.Id == id);

    public bool Add(T item)
    {
        if (_items.Any(x => x.Id == item.Id)) return false;
        _items.Add(item);
        return true;
    }

    public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}
