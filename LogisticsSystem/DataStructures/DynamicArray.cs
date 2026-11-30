namespace LogisticsSystem.DataStructures;

/// <summary>
/// Resizable array implemented from scratch. The capacity doubles when it is exhausted,
/// so appending is O(1) amortized and the memory overhead is at most 2n slots.
/// </summary>
/// <typeparam name="T">Type of the stored elements.</typeparam>
public sealed class DynamicArray<T>
{
    private T[] _items;
    private int _count;

    /// <summary>Creates an empty array with the given initial capacity.</summary>
    public DynamicArray(int initialCapacity = 8)
    {
        if (initialCapacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialCapacity));
        }

        _items = new T[initialCapacity];
    }

    /// <summary>Number of stored elements.</summary>
    public int Count => _count;

    /// <summary>Number of allocated slots.</summary>
    public int Capacity => _items.Length;

    /// <summary>Gets or sets the element at an index.</summary>
    public T this[int index]
    {
        get
        {
            CheckIndex(index);
            return _items[index];
        }
        set
        {
            CheckIndex(index);
            _items[index] = value;
        }
    }

    /// <summary>Appends an element at the end. O(1) amortized.</summary>
    public void Add(T item)
    {
        if (_count == _items.Length)
        {
            Grow();
        }

        _items[_count] = item;
        _count++;
    }

    /// <summary>Removes the element at an index shifting the following ones. O(n).</summary>
    public void RemoveAt(int index)
    {
        CheckIndex(index);
        for (int i = index; i < _count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }

        _count--;
        _items[_count] = default!; // release the reference so it can be collected
    }

    /// <summary>Removes every element.</summary>
    public void Clear()
    {
        for (int i = 0; i < _count; i++)
        {
            _items[i] = default!;
        }

        _count = 0;
    }

    /// <summary>Returns a copy of the stored elements.</summary>
    public T[] ToArray()
    {
        T[] copy = new T[_count];
        Array.Copy(_items, copy, _count);
        return copy;
    }

    private void Grow()
    {
        T[] bigger = new T[_items.Length * 2];
        Array.Copy(_items, bigger, _count);
        _items = bigger;
    }

    private void CheckIndex(int index)
    {
        if ((uint)index >= (uint)_count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }
}
