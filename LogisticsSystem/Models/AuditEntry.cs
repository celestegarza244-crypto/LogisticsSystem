namespace LogisticsSystem.Models;

/// <summary>One transaction stored in the audit stack; it contains what is needed to revert it.</summary>
public sealed class AuditEntry
{
    /// <summary>Creates an audit entry.</summary>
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

    /// <summary>Sequential number of the entry.</summary>
    public int Id { get; }

    /// <summary>Kind of operation.</summary>
    public OperationType Type { get; }

    /// <summary>Primary order affected by the operation.</summary>
    public Order Order { get; }

    /// <summary>All orders affected when an operation spans a vehicle delivery batch.</summary>
    public Order[] AffectedOrders { get; }

    /// <summary>State of the order before the operation (used to restore it).</summary>
    public ShipmentStatus PreviousStatus { get; }

    /// <summary>Vehicle involved (for dispatches and completed routes).</summary>
    public Vehicle? Vehicle { get; }

    /// <summary>Human readable description.</summary>
    public string Description { get; }

    /// <summary>Moment in which the operation happened.</summary>
    public DateTime Timestamp { get; }
}
