using System.Runtime.CompilerServices;
using LogisticsSystem.Abstractions;

namespace LogisticsSystem.DataStructures;

/// <summary>
/// Clase base de los buffers de recepción: cola FIFO sobre un arreglo circular.
/// Las subclases definen qué ocurre al llenarse (rechazar o crecer).
/// </summary>
/// <typeparam name="T">Tipo de los elementos almacenados.</typeparam>
public abstract class CircularBuffer<T> : IReceivingBuffer<T>
{
    private const int ArrayHeaderBytes = 24;

    private T[] _items;
    private int _head;
    private int _count;

    /// <summary>Crea el buffer con una capacidad inicial.</summary>
    protected CircularBuffer(int capacity)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be positive.");
        }

        _items = new T[capacity];
    }

    /// <inheritdoc />
    public abstract string Kind { get; }

    /// <inheritdoc />
    public int Count => _count;

    /// <inheritdoc />
    public int Capacity => _items.Length;

    /// <inheritdoc />
    public bool IsEmpty => _count == 0;

    /// <inheritdoc />
    public virtual bool IsFull => _count == _items.Length;

    /// <inheritdoc />
    public long EstimatedMemoryBytes => ArrayHeaderBytes + (long)_items.Length * Unsafe.SizeOf<T>();

    /// <summary>Se invoca cuando el arreglo está lleno. Devuelve true si se liberó o amplió espacio.</summary>
    protected abstract bool MakeRoom();

    /// <inheritdoc />
    public bool TryEnqueue(T item)
    {
        if (_count == _items.Length && !MakeRoom())
        {
            return false;
        }

        // Inserción circular O(1) con aritmética modular
        _items[(_head + _count) % _items.Length] = item;
        _count++;
        return true;
    }

    /// <inheritdoc />
    public T Dequeue()
    {
        if (_count == 0)
        {
            throw new EmptyStructureException("buffer de recepción");
        }

        T value = _items[_head];
        _items[_head] = default!;
        _head = (_head + 1) % _items.Length;
        _count--;
        return value;
    }

    /// <inheritdoc />
    public T Peek()
    {
        if (_count == 0)
        {
            throw new EmptyStructureException("buffer de recepción");
        }

        return _items[_head];
    }

    /// <inheritdoc />
    public bool Remove(T item)
    {
        int found = -1;
        for (int i = 0; i < _count; i++)
        {
            if (EqualityComparer<T>.Default.Equals(_items[(_head + i) % _items.Length], item))
            {
                found = i;
                break;
            }
        }

        if (found < 0)
        {
            return false;
        }

        for (int j = found; j < _count - 1; j++)
        {
            _items[(_head + j) % _items.Length] = _items[(_head + j + 1) % _items.Length];
        }

        _items[(_head + _count - 1) % _items.Length] = default!;
        _count--;
        return true;
    }

    /// <inheritdoc />
    public T[] ToArray()
    {
        T[] result = new T[_count];
        for (int i = 0; i < _count; i++)
        {
            result[i] = _items[(_head + i) % _items.Length];
        }

        return result;
    }

    /// <summary>Copia los elementos a un arreglo nuevo del tamaño indicado, reiniciando el frente en cero.</summary>
    protected void Resize(int newCapacity)
    {
        T[] bigger = new T[newCapacity];
        for (int i = 0; i < _count; i++)
        {
            bigger[i] = _items[(_head + i) % _items.Length];
        }

        _items = bigger;
        _head = 0;
    }
}
