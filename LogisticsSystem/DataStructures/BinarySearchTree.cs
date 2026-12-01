using System.Diagnostics.CodeAnalysis;
using LogisticsSystem.Abstractions;

namespace LogisticsSystem.DataStructures;

/// <summary>
/// Binary search tree (BST) keyed by string (ordinal comparison). All operations are iterative,
/// so a degenerate tree cannot overflow the call stack. Average cost is O(log n); the worst case
/// (keys inserted in sorted order) degrades to O(n).
/// </summary>
/// <typeparam name="TValue">Type of the stored values.</typeparam>
public sealed class BinarySearchTree<TValue> : IIndex<TValue>
{
    private sealed class Node
    {
        public string Key;
        public TValue Value;
        public Node? Left;
        public Node? Right;

        public Node(string key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }

    private Node? _root;
    private int _count;
    private long _comparisons;

    /// <inheritdoc />
    public string Name => "Árbol binario de búsqueda (ABB)";

    /// <inheritdoc />
    public int Count => _count;

    /// <inheritdoc />
    public long Comparisons => _comparisons;

    /// <inheritdoc />
    public void ResetComparisons() => _comparisons = 0;

    /// <summary>Height of the tree (number of levels). O(n).</summary>
    public int Height
    {
        get
        {
            if (_root is null)
            {
                return 0;
            }

            int max = 0;
            LinkedStack<(Node Node, int Depth)> pending = new();
            pending.Push((_root, 1));
            while (!pending.IsEmpty)
            {
                (Node node, int depth) = pending.Pop();
                if (depth > max)
                {
                    max = depth;
                }

                if (node.Left is not null)
                {
                    pending.Push((node.Left, depth + 1));
                }

                if (node.Right is not null)
                {
                    pending.Push((node.Right, depth + 1));
                }
            }

            return max;
        }
    }

    /// <inheritdoc />
    public void Insert(string key, TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (_root is null)
        {
            _root = new Node(key, value);
            _count++;
            return;
        }

        Node current = _root;
        while (true)
        {
            _comparisons++;
            int order = string.CompareOrdinal(key, current.Key);
            if (order == 0)
            {
                throw new DuplicateKeyException(key);
            }

            if (order < 0)
            {
                if (current.Left is null)
                {
                    current.Left = new Node(key, value);
                    break;
                }

                current = current.Left;
            }
            else
            {
                if (current.Right is null)
                {
                    current.Right = new Node(key, value);
                    break;
                }

                current = current.Right;
            }
        }

        _count++;
    }

    /// <inheritdoc />
    public bool TryGet(string key, [MaybeNullWhen(false)] out TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);
        Node? current = _root;
        while (current is not null)
        {
            _comparisons++;
            int order = string.CompareOrdinal(key, current.Key);
            if (order == 0)
            {
                value = current.Value;
                return true;
            }

            current = order < 0 ? current.Left : current.Right;
        }

        value = default;
        return false;
    }

    /// <inheritdoc />
    public bool Remove(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        Node? parent = null;
        Node? current = _root;
        while (current is not null)
        {
            _comparisons++;
            int order = string.CompareOrdinal(key, current.Key);
            if (order == 0)
            {
                break;
            }

            parent = current;
            current = order < 0 ? current.Left : current.Right;
        }

        if (current is null)
        {
            return false;
        }

        if (current.Left is not null && current.Right is not null)
        {
            // Two children: copy the in-order successor (minimum of the right subtree) into this node
            // and then remove the successor node, which has at most one child.
            Node successorParent = current;
            Node successor = current.Right;
            while (successor.Left is not null)
            {
                successorParent = successor;
                successor = successor.Left;
            }

            current.Key = successor.Key;
            current.Value = successor.Value;
            parent = successorParent;
            current = successor;
        }

        Node? child = current.Left ?? current.Right;
        if (parent is null)
        {
            _root = child;
        }
        else if (ReferenceEquals(parent.Left, current))
        {
            parent.Left = child;
        }
        else
        {
            parent.Right = child;
        }

        current.Left = null;   // unlink the removed node
        current.Right = null;
        _count--;
        return true;
    }

    /// <summary>Returns the values ordered by key (iterative in-order traversal).</summary>
    public TValue[] ToArray()
    {
        TValue[] result = new TValue[_count];
        LinkedStack<Node> pending = new();
        Node? current = _root;
        int index = 0;
        while (current is not null || !pending.IsEmpty)
        {
            while (current is not null)
            {
                pending.Push(current);
                current = current.Left;
            }

            current = pending.Pop();
            result[index] = current.Value;
            index++;
            current = current.Right;
        }

        return result;
    }
}
