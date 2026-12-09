using LogisticsSystem.Abstractions;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>Historial de operaciones guardado en una pila LIFO para poder revertir la última acción.</summary>
public sealed class AuditLog
{
    private readonly IStack<AuditEntry> _stack = new LinkedStack<AuditEntry>();
    private int _nextId = 1;

    /// <summary>Cantidad de operaciones disponibles para revertir.</summary>
    public int Count => _stack.Count;

    /// <summary>True cuando no hay operaciones registradas para revertir.</summary>
    public bool IsEmpty => _stack.IsEmpty;

    /// <summary>Apila una nueva operación de auditoría.</summary>
    public AuditEntry Record(OperationType type, Order order, ShipmentStatus previousStatus,
        Vehicle? vehicle, string description, Order[]? affectedOrders = null)
    {
        AuditEntry entry = new(_nextId, type, order, previousStatus, vehicle, description, affectedOrders);
        _nextId++;
        _stack.Push(entry);
        return entry;
    }

    /// <summary>Devuelve la última operación sin retirarla de la pila.</summary>
    public AuditEntry Peek() => _stack.Peek();

    /// <summary>Retira y devuelve la última operación registrada.</summary>
    public AuditEntry Pop() => _stack.Pop();

    /// <summary>Devuelve el historial de la operación más reciente a la más antigua.</summary>
    public AuditEntry[] GetHistoryNewestFirst() => _stack.ToArray();
}
