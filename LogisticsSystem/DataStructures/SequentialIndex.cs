using System.Diagnostics.CodeAnalysis;
using LogisticsSystem.Abstractions;

namespace LogisticsSystem.DataStructures;

/// <summary>
/// Lista sin ordenar con búsqueda secuencial lineal O(n). Sirve como referencia base en el benchmark
/// frente al ABB y la Tabla Hash.
/// </summary>
/// <typeparam name="TValue">Tipo de los valores almacenados.</typeparam>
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

    /// <summary>Agrega sin verificar duplicados en O(1); se usa para cargar lotes grandes del benchmark.</summary>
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
