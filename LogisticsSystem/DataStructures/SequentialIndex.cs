using System.Diagnostics.CodeAnalysis;
using LogisticsSystem.Abstractions;

namespace LogisticsSystem.DataStructures;

/// <summary>
/// Unsorted list searched with a classic sequential scan, O(n). It is the baseline used by the
/// benchmark to demonstrate the advantage of the BST and the hash table.
/// </summary>
/// <typeparam name="TValue">Type of the stored values.</typeparam>
public sealed class SequentialIndex<TValue> : IIndex<TValue>
{
    private sealed class Entry
    {
        public readonly string Key;
        public readonly TValue Value;

        public Entry(string key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }

    private readonly DynamicArray<Entry> _items = new(16);
    private long _comparisons;

    /// <inheritdoc />
    public string Name => "Búsqueda secuencial (lista no ordenada)";

    /// <inheritdoc />
    public int Count => _items.Count;

    /// <inheritdoc />
    public long Comparisons => _comparisons;

    /// <inheritdoc />
    public void ResetComparisons() => _comparisons = 0;

    /// <summary>Appends without checking for duplicates (O(1)); used to load large benchmark data sets.</summary>
    public void Append(string key, TValue value) => _items.Add(new Entry(key, value));

    /// <inheritdoc />
    public void Insert(string key, TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);
        if (IndexOf(key) >= 0)
        {
            throw new DuplicateKeyException(key);
        }

        _items.Add(new Entry(key, value));
    }

    /// <inheritdoc />
    public bool TryGet(string key, [MaybeNullWhen(false)] out TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);
        int index = IndexOf(key);
        if (index < 0)
        {
            value = default;
            return false;
        }

        value = _items[index].Value;
        return true;
    }

    /// <inheritdoc />
    public bool Remove(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        int index = IndexOf(key);
        if (index < 0)
        {
            return false;
        }

        _items.RemoveAt(index);
        return true;
    }

    /// <inheritdoc />
    public TValue[] ToArray()
    {
        Entry[] entries = _items.ToArray();
        TValue[] result = new TValue[entries.Length];
        for (int i = 0; i < entries.Length; i++)
        {
            result[i] = entries[i].Value;
        }

        return result;
    }

    private int IndexOf(string key)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            _comparisons++;
            if (string.Equals(_items[i].Key, key, StringComparison.Ordinal))
            {
                return i;
            }
        }

        return -1;
    }
}
