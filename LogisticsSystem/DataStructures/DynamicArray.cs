namespace LogisticsSystem.DataStructures;

/// <summary>
/// Arreglo dinámico implementado desde cero. Duplica su capacidad al llenarse para lograr
/// inserción al final en O(1) amortizado.
/// </summary>
/// <typeparam name="T">Tipo de los elementos almacenados.</typeparam>
public sealed class DynamicArray<T>
{
    private T[] _items;
    private int _count;

    /// <summary>Crea un arreglo vacío con la capacidad inicial indicada.</summary>
    public DynamicArray(int initialCapacity = 8)
    {
        if (initialCapacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialCapacity));
        }

        _items = new T[initialCapacity];
    }

    /// <summary>Cantidad de elementos almacenados.</summary>
    public int Count => _count;

    /// <summary>Cantidad de espacios reservados.</summary>
    public int Capacity => _items.Length;

    /// <summary>Obtiene o asigna el elemento en el índice indicado.</summary>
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

    /// <summary>Agrega un elemento al final. O(1) amortizado.</summary>
    public void Add(T item)
    {
        if (_count == _items.Length)
        {
            Grow();
        }

        _items[_count] = item;
        _count++;
    }

    /// <summary>Elimina el elemento en el índice desplazando los siguientes. O(n).</summary>
    public void RemoveAt(int index)
    {
        CheckIndex(index);
        for (int i = index; i < _count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }

        _count--;
        _items[_count] = default!; // libera la referencia para el recolector de basura
    }

    /// <summary>Vacía todos los elementos.</summary>
    public void Clear()
    {
        for (int i = 0; i < _count; i++)
        {
            _items[i] = default!;
        }

        _count = 0;
    }

    /// <summary>Devuelve una copia de los elementos almacenados.</summary>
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
