namespace LogisticsSystem.Models;

/// <summary>Service level of a package. Express packages are dispatched before standard ones.</summary>
public enum ServiceType
{
    /// <summary>Regular delivery.</summary>
    Standard = 0,

    /// <summary>Priority delivery.</summary>
    Express = 1
}

/// <summary>Life-cycle state of an order or of a package.</summary>
public enum ShipmentStatus
{
    /// <summary>Stored in the reception buffer.</summary>
    Received,

    /// <summary>Waiting in the dispatch priority queue.</summary>
    Queued,

    /// <summary>Assigned to a vehicle and on its way.</summary>
    Dispatched,

    /// <summary>Delivered to the customer.</summary>
    Delivered,

    /// <summary>Cancelled before dispatch.</summary>
    Cancelled
}

/// <summary>Kind of vertex of the logistics network.</summary>
public enum NodeType
{
    /// <summary>Main warehouse.</summary>
    CentralWarehouse,

    /// <summary>Intermediate collection center.</summary>
    CollectionCenter,

    /// <summary>Delivery address of a customer.</summary>
    DeliveryAddress
}

/// <summary>Kind of operation recorded in the audit stack.</summary>
public enum OperationType
{
    /// <summary>A new order was registered.</summary>
    OrderRegistered,

    /// <summary>The state of an order changed (released to queue, delivered...).</summary>
    StatusChange,

    /// <summary>An order was assigned to a vehicle.</summary>
    Dispatch,

    /// <summary>An order was cancelled.</summary>
    Cancellation,

    /// <summary>All reachable orders on a vehicle route were delivered and the vehicle was unloaded.</summary>
    RouteCompleted
}

public enum DispatchPriorityMode
{
    ExpressThenFifo,
    ExpressThenLargestFirst
}
