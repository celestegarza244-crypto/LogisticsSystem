namespace LogisticsSystem.Models;

/// <summary>One transaction stored in the audit stack; it contains what is needed to revert it.</summary>
public sealed class AuditEntry
{
    /// <summary>Creates an audit entry.</summary>
    public AuditEntry(int id, OperationType type, Order order, ShipmentStatus previousStatus,
        Vehicle? vehicle, string description)
    {
        Id = id;
        Type = type;
        Order = order;
        PreviousStatus = previousStatus;
        Vehicle = vehicle;
        Description = description;
        Timestamp = DateTime.Now;
    }

    /// <summary>Sequential number of the entry.</summary>
    public int Id { get; }

    /// <summary>Kind of operation.</summary>
    public OperationType Type { get; }

    /// <summary>Order affected by the operation.</summary>
    public Order Order { get; }

    /// <summary>State of the order before the operation (used to restore it).</summary>
    public ShipmentStatus PreviousStatus { get; }

    /// <summary>Vehicle involved (only for dispatches).</summary>
    public Vehicle? Vehicle { get; }

    /// <summary>Human readable description.</summary>
    public string Description { get; }

    /// <summary>Moment in which the operation happened.</summary>
    public DateTime Timestamp { get; }
}
