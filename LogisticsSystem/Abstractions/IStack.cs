namespace LogisticsSystem.Abstractions;

/// <summary>
/// Abstract contract for a LIFO (last in, first out) stack.
/// </summary>
/// <typeparam name="T">Type of the stored elements.</typeparam>
public interface IStack<T>
{
    /// <summary>Number of elements currently stored.</summary>
    int Count { get; }

    /// <summary>True when the stack holds no elements.</summary>
    bool IsEmpty { get; }

    /// <summary>Places an element on top of the stack.</summary>
    void Push(T item);

    /// <summary>Removes and returns the top element. Throws when the stack is empty.</summary>
    T Pop();

    /// <summary>Returns the top element without removing it. Throws when the stack is empty.</summary>
    T Peek();

    /// <summary>Removes every element.</summary>
    void Clear();

    /// <summary>Returns a snapshot of the elements ordered from the top to the bottom.</summary>
    T[] ToArray();
}
