namespace LogisticsSystem.Abstractions;

/// <summary>
/// Abstract contract for the reception buffer that stores incoming elements in arrival order (FIFO).
/// </summary>
/// <typeparam name="T">Type of the stored elements.</typeparam>
public interface IReceivingBuffer<T>
{
    /// <summary>Human readable kind of buffer ("Static" or "Dynamic").</summary>
    string Kind { get; }

    /// <summary>Number of elements currently stored.</summary>
    int Count { get; }

    /// <summary>Number of slots currently allocated.</summary>
    int Capacity { get; }

    /// <summary>True when there are no elements.</summary>
    bool IsEmpty { get; }

    /// <summary>True when no more elements can be accepted.</summary>
    bool IsFull { get; }

    /// <summary>Estimated bytes used by the backing array (references plus array header).</summary>
    long EstimatedMemoryBytes { get; }

    /// <summary>Adds an element at the tail. Returns false (overflow) when there is no room.</summary>
    bool TryEnqueue(T item);

    /// <summary>Removes and returns the oldest element. Throws when empty.</summary>
    T Dequeue();

    /// <summary>Returns the oldest element without removing it. Throws when empty.</summary>
    T Peek();

    /// <summary>Removes a specific element preserving the order of the rest. Returns false if absent.</summary>
    bool Remove(T item);

    /// <summary>Returns a snapshot ordered from the oldest to the newest element.</summary>
    T[] ToArray();
}
