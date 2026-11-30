using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>Possible outcomes of a dispatch attempt.</summary>
public enum DispatchOutcome
{
    /// <summary>The order was assigned to a vehicle.</summary>
    Dispatched,

    /// <summary>There are no orders waiting.</summary>
    QueueEmpty,

    /// <summary>The next order does not fit in any vehicle; it stays at the head of the queue.</summary>
    NoVehicleAvailable
}

/// <summary>Result of <see cref="DispatchService.DispatchNext"/>.</summary>
public sealed record DispatchResult(DispatchOutcome Outcome, Order? Order, Vehicle? Vehicle, string Message);
