using System.Collections;

public class Catalog<T> : IEnumerable<T> where T : WorkItem
{
    private List<T> _items = new List<T>();

    public bool Add(T item)
    {
        foreach (T existing in _items)
        {
            if (existing.Id == item.Id)
            {
                return false;
            }
        }

        _items.Add(item);
        return true;
    }

    public T this[int index]
    {
        get
        {
            return _items[index];
        }
    }

    public T? this[string id]
    {
        get
        {
            foreach (T item in _items)
            {
                if (item.Id == id)
                {
                    return item;
                }
            }

            return null;
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}