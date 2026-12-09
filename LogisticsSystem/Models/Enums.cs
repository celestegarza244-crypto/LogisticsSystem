namespace LogisticsSystem.Models;

/// <summary>Nivel de servicio de un paquete. Los envíos Express tienen prioridad sobre los Estándar.</summary>
public enum ServiceType
{
    /// <summary>Envío regular.</summary>
    Standard = 0,

    /// <summary>Envío prioritario.</summary>
    Express = 1
}

/// <summary>Estado del ciclo de vida de un pedido o paquete.</summary>
public enum ShipmentStatus
{
    /// <summary>Almacenado en el buffer de recepción.</summary>
    Received,

    /// <summary>En espera dentro de la cola de prioridad.</summary>
    Queued,

    /// <summary>Asignado a un vehículo en tránsito.</summary>
    Dispatched,

    /// <summary>Entregado al cliente.</summary>
    Delivered,

    /// <summary>Cancelado antes del despacho.</summary>
    Cancelled
}

/// <summary>Tipo de vértice en la red logística.</summary>
public enum NodeType
{
    /// <summary>Almacén central.</summary>
    CentralWarehouse,

    /// <summary>Centro de acopio intermedio.</summary>
    CollectionCenter,

    /// <summary>Domicilio o zona de entrega.</summary>
    DeliveryAddress
}

/// <summary>Tipo de operación registrada en la pila de auditoría.</summary>
public enum OperationType
{
    /// <summary>Se registró un nuevo pedido.</summary>
    OrderRegistered,

    /// <summary>Cambió el estado de un pedido (liberado a cola, entregado...).</summary>
    StatusChange,

    /// <summary>Un pedido fue asignado a un vehículo.</summary>
    Dispatch,

    /// <summary>Un pedido fue cancelado.</summary>
    Cancellation,

    /// <summary>Se completó la entrega de una unidad y se vació su carga.</summary>
    RouteCompleted
}

public enum DispatchPriorityMode
{
    ExpressThenFifo,
    ExpressThenLargestFirst
}
