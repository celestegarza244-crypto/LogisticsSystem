using LogisticsSystem.Abstractions;

namespace LogisticsSystem.DataStructures;

/// <summary>
/// Priority queue implemented as a binary min-heap stored in an array.
/// Enqueue and Dequeue are O(log n), Peek is O(1) and Remove(item) is O(n) (search) plus O(log n).
/// </summary>
/// <typeparam name="T">Type of the stored elements; the "smallest" element leaves first.</typeparam>
public sealed class BinaryHeapPriorityQueue<T> : IPriorityQueue<T> where T : IComparable<T>
{
    private T[] _heap;
    private int _count;

    /// <summary>Creates an empty queue.</summary>
    public BinaryHeapPriorityQueue(int initialCapacity = 16)
    {
        if (initialCapacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialCapacity));
        }

        _heap = new T[initialCapacity];
    }

    /// <inheritdoc />
    public int Count => _count;

    /// <inheritdoc />
    public bool IsEmpty => _count == 0;

    /// <inheritdoc />
    public void Enqueue(T item)
    {
        if (_count == _heap.Length)
        {
            Array.Resize(ref _heap, _heap.Length * 2);
        }

        _heap[_count] = item;
        SiftUp(_count);
        _count++;
    }

    /// <inheritdoc />
    public T Dequeue()
    {
        if (_count == 0)
        {
            throw new EmptyStructureException("cola de prioridad");
        }

        T top = _heap[0];
        _count--;
        _heap[0] = _heap[_count];
        _heap[_count] = default!;
        if (_count > 0)
        {
            SiftDown(0);
        }

        return top;
    }

    /// <inheritdoc />
    public T Peek()
    {
        if (_count == 0)
        {
            throw new EmptyStructureException("cola de prioridad");
        }

        return _heap[0];
    }

    /// <inheritdoc />
    public bool Remove(T item)
    {
        int index = -1;
        for (int i = 0; i < _count; i++)
        {
            if (EqualityComparer<T>.Default.Equals(_heap[i], item))
            {
                index = i;
                break;
            }
        }

        if (index < 0)
        {
            return false;
        }

        _count--;
        if (index == _count)
        {
            _heap[index] = default!;
            return true;
        }

        _heap[index] = _heap[_count];
        _heap[_count] = default!;
        if (index > 0 && _heap[index].CompareTo(_heap[(index - 1) / 2]) < 0)
        {
            SiftUp(index);
        }
        else
        {
            SiftDown(index);
        }

        return true;
    }

    /// <inheritdoc />
    public void Clear()
    {
        for (int i = 0; i < _count; i++)
        {
            _heap[i] = default!;
        }

        _count = 0;
    }

    /// <inheritdoc />
    public T[] ToSortedArray()
    {
        // Work on a copy so the real heap is not altered: heap-sort style extraction, O(n log n).
        BinaryHeapPriorityQueue<T> copy = new(Math.Max(_count, 1))
        {
            _heap = (T[])_heap.Clone(),
            _count = _count
        };

        T[] result = new T[_count];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = copy.Dequeue();
        }

        return result;
    }

    private void SiftUp(int index)
    {
        while (index > 0)
        {
            int parent = (index - 1) / 2;
            if (_heap[index].CompareTo(_heap[parent]) >= 0)
            {
                break;
            }

            Swap(index, parent);
            index = parent;
        }
    }

    private void SiftDown(int index)
    {
        while (true)
        {
            int left = 2 * index + 1;
            if (left >= _count)
            {
                break;
            }

            int smallest = left;
            int right = left + 1;
            if (right < _count && _heap[right].CompareTo(_heap[left]) < 0)
            {
                smallest = right;
            }

            if (_heap[smallest].CompareTo(_heap[index]) >= 0)
            {
                break;
            }

            Swap(index, smallest);
            index = smallest;
        }
    }

    private void Swap(int a, int b)
    {
        (_heap[a], _heap[b]) = (_heap[b], _heap[a]);
    }
}
