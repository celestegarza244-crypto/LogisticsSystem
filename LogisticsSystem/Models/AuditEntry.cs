namespace LogisticsSystem.Models;

/// <summary>Registro guardado en la pila de auditoría con los datos necesarios para revertir una operación.</summary>
public sealed class AuditEntry
{
    /// <summary>Crea una entrada de auditoría.</summary>
    public AuditEntry(int id, OperationType type, Order order, ShipmentStatus previousStatus,
        Vehicle? vehicle, string description, Order[]? affectedOrders = null)
    {
        Id = id;
        Type = type;
        Order = order;
        PreviousStatus = previousStatus;
        Vehicle = vehicle;
        Description = description;
        AffectedOrders = affectedOrders is null ? new[] { order } : (Order[])affectedOrders.Clone();
        Timestamp = DateTime.Now;
    }

    /// <summary>Número consecutivo de la operación.</summary>
    public int Id { get; }

    /// <summary>Tipo de operación registrada.</summary>
    public OperationType Type { get; }

    /// <summary>Pedido principal afectado por la operación.</summary>
    public Order Order { get; }

    /// <summary>Todos los pedidos afectados cuando se completa la entrega de una unidad.</summary>
    public Order[] AffectedOrders { get; }

    /// <summary>Estado del pedido antes de la operación (para restaurarlo al deshacer).</summary>
    public ShipmentStatus PreviousStatus { get; }

    /// <summary>Vehículo involucrado en despachos o entregas completadas.</summary>
    public Vehicle? Vehicle { get; }

    /// <summary>Descripción legible de la operación.</summary>
    public string Description { get; }

    /// <summary>Fecha y hora en que ocurrió la operación.</summary>
    public DateTime Timestamp { get; }
}
