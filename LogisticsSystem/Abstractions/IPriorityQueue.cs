namespace LogisticsSystem.Abstractions;

/// <summary>
/// Abstract contract for a priority queue. The element that compares as "smaller"
/// (<see cref="IComparable{T}.CompareTo"/> &lt; 0) is the first one to leave the queue.
/// </summary>
/// <typeparam name="T">Type of the stored elements.</typeparam>
public interface IPriorityQueue<T> where T : IComparable<T>
{
    /// <summary>Number of elements currently stored.</summary>
    int Count { get; }

    /// <summary>True when the queue holds no elements.</summary>
    bool IsEmpty { get; }

    /// <summary>Inserts an element.</summary>
    void Enqueue(T item);

    /// <summary>Removes and returns the element with the highest priority. Throws when empty.</summary>
    T Dequeue();

    /// <summary>Returns the element with the highest priority without removing it. Throws when empty.</summary>
    T Peek();

    /// <summary>Removes a specific element (used by cancellations and by undo). Returns false if it is not present.</summary>
    bool Remove(T item);

    /// <summary>Removes every element.</summary>
    void Clear();

    /// <summary>Returns a snapshot of all elements in dispatch order (highest priority first) without altering the queue.</summary>
    T[] ToSortedArray();
}
