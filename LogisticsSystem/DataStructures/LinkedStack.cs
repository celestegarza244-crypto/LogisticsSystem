using LogisticsSystem.Abstractions;

namespace LogisticsSystem.DataStructures;

/// <summary>
/// LIFO stack built on a singly linked list (dynamic memory). It never overflows and
/// every operation is O(1) except <see cref="ToArray"/> and <see cref="Clear"/> which are O(n).
/// </summary>
/// <typeparam name="T">Type of the stored elements.</typeparam>
public sealed class LinkedStack<T> : IStack<T>
{
    private sealed class Node
    {
        public T Value;
        public Node? Next;

        public Node(T value, Node? next)
        {
            Value = value;
            Next = next;
        }
    }

    private Node? _top;
    private int _count;

    /// <inheritdoc />
    public int Count => _count;

    /// <inheritdoc />
    public bool IsEmpty => _top is null;

    /// <inheritdoc />
    public void Push(T item)
    {
        _top = new Node(item, _top);
        _count++;
    }

    /// <inheritdoc />
    public T Pop()
    {
        if (_top is null)
        {
            throw new EmptyStructureException("pila");
        }

        Node removed = _top;
        T value = removed.Value;
        _top = removed.Next;
        removed.Next = null;          // unlink the node so it can be collected
        removed.Value = default!;     // drop the reference to the payload
        _count--;
        return value;
    }

    /// <inheritdoc />
    public T Peek()
    {
        if (_top is null)
        {
            throw new EmptyStructureException("pila");
        }

        return _top.Value;
    }

    /// <inheritdoc />
    public void Clear()
    {
        Node? current = _top;
        while (current is not null)
        {
            Node? next = current.Next;
            current.Next = null;
            current.Value = default!;
            current = next;
        }

        _top = null;
        _count = 0;
    }

    /// <inheritdoc />
    public T[] ToArray()
    {
        T[] result = new T[_count];
        Node? current = _top;
        int index = 0;
        while (current is not null)
        {
            result[index] = current.Value;
            index++;
            current = current.Next;
        }

        return result;
    }
}
