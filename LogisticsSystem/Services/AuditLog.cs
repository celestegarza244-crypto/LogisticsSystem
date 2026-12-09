using LogisticsSystem.Abstractions;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>Transaction history of the system stored in a stack so the last operation can be reverted.</summary>
public sealed class AuditLog
{
    private readonly IStack<AuditEntry> _stack = new LinkedStack<AuditEntry>();
    private int _nextId = 1;

    /// <summary>Number of operations that can still be reverted.</summary>
    public int Count => _stack.Count;

    /// <summary>True when there is nothing to revert.</summary>
    public bool IsEmpty => _stack.IsEmpty;

    /// <summary>Pushes a new transaction.</summary>
    public AuditEntry Record(OperationType type, Order order, ShipmentStatus previousStatus,
        Vehicle? vehicle, string description, Order[]? affectedOrders = null)
    {
        AuditEntry entry = new(_nextId, type, order, previousStatus, vehicle, description, affectedOrders);
        _nextId++;
        _stack.Push(entry);
        return entry;
    }

    /// <summary>Returns the last transaction without removing it.</summary>
    public AuditEntry Peek() => _stack.Peek();

    /// <summary>Removes and returns the last transaction.</summary>
    public AuditEntry Pop() => _stack.Pop();

    /// <summary>Returns the history in reverse chronological order (newest first).</summary>
    public AuditEntry[] GetHistoryNewestFirst() => _stack.ToArray();
}
