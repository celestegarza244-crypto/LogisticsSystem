using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>Posibles resultados al intentar despachar un pedido.</summary>
public enum DispatchOutcome
{
    /// <summary>El pedido fue asignado a una unidad.</summary>
    Dispatched,

    /// <summary>No hay pedidos esperando en la cola.</summary>
    QueueEmpty,

    /// <summary>El pedido no cabe en ninguna unidad; permanece al frente de la cola.</summary>
    NoVehicleAvailable
}

/// <summary>Resultado devuelto por <see cref="DispatchService.DispatchNext"/>.</summary>
public sealed record DispatchResult(DispatchOutcome Outcome, Order? Order, Vehicle? Vehicle, string Message);
