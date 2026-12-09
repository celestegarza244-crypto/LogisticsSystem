using LogisticsSystem.Abstractions;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Dispatch module: priority queue of orders, assignment to vehicles (load module) and revert of
/// operations through the audit stack.
/// </summary>
public sealed class DispatchService
{
    private readonly WarehouseService _warehouse;
    private readonly IPriorityQueue<Order> _queue;

    /// <summary>Creates the service.</summary>
    /// <param name="warehouse">Reception buffer and catalog.</param>
    /// <param name="fleet">Vehicles that receive the loads.</param>
    /// <param name="queue">
    /// Priority queue of orders waiting for dispatch (Dependency Inversion: any <see cref="IPriorityQueue{T}"/> works).
    /// When null, a <see cref="BinaryHeapPriorityQueue{T}"/> is used.
    /// </param>
    public DispatchService(WarehouseService warehouse, VehicleFleet fleet, IPriorityQueue<Order>? queue = null)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(fleet);
        _warehouse = warehouse;
        Fleet = fleet;
        _queue = queue ?? new BinaryHeapPriorityQueue<Order>();
    }

    /// <summary>Fleet used to assign loads.</summary>
    public VehicleFleet Fleet { get; }

    /// <summary>Audit stack.</summary>
    public AuditLog Audit { get; } = new();

    /// <summary>When true, new orders move from the reception buffer to the priority queue immediately.</summary>
    public bool AutoRelease { get; set; } = true;

    /// <summary>Number of orders waiting in the priority queue.</summary>
    public int QueuedCount => _queue.Count;

    /// <summary>Orders in dispatch order (express first, then FIFO).</summary>

    public void SetPriorityMode(DispatchPriorityMode mode)
    {
        Order.DispatchMode = mode;
        Order[] items = _queue.ToSortedArray();
        while (!_queue.IsEmpty)
        {
            _queue.Dequeue();
        }

        foreach (Order item in items)
        {
            _queue.Enqueue(item);
        }
    }

    public Order[] GetQueueSnapshot() => _queue.ToSortedArray();

    /// <summary>Registers an order (reception buffer + audit) and optionally releases it to the queue.</summary>
    public Order SubmitOrder(Customer customer, PackageDraft[] drafts)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(drafts);
        Order order = _warehouse.CreateOrder(customer, drafts);
        Audit.Record(OperationType.OrderRegistered, order, ShipmentStatus.Received, null,
            $"Pedido {order.Id} registrado para {customer.Name} ({order.PackageCount} paquete(s), {order.Service}).");

        if (AutoRelease)
        {
            MoveToQueue(order, recordAudit: false);
        }

        return order;
    }

    /// <summary>Moves every order of the reception buffer into the priority queue (FIFO order). Returns how many.</summary>
    public int ReleaseAll()
    {
        Order[] waiting = _warehouse.Buffer.ToArray();
        foreach (Order order in waiting)
        {
            MoveToQueue(order, recordAudit: true);
        }

        return waiting.Length;
    }

    /// <summary>
    /// Takes the highest-priority order and assigns it to the best-fit vehicle.
    /// The order is only removed from the queue when a vehicle can carry it.
    /// </summary>
    public DispatchResult DispatchNext()
    {
        if (_queue.IsEmpty)
        {
            return new DispatchResult(DispatchOutcome.QueueEmpty, null, null, "No hay pedidos en espera de despacho.");
        }

        Order next = _queue.Peek();
        Vehicle? vehicle = Fleet.FindBestFit(next.TotalWeightKg, next.TotalVolumeM3);
        if (vehicle is null)
        {
            return new DispatchResult(DispatchOutcome.NoVehicleAvailable, next, null,
                $"Ningún vehículo tiene {next.TotalWeightKg:0.##} kg y {next.TotalVolumeM3:0.###} m³ disponibles para {next.Id}. El pedido permanece al inicio de la cola.");
        }

        _queue.Dequeue();
        vehicle.Load(next);
        next.SetStatus(ShipmentStatus.Dispatched);
        ApplyLocations(next);
        Audit.Record(OperationType.Dispatch, next, ShipmentStatus.Queued, vehicle,
            $"Pedido {next.Id} ({next.Service}, {next.TotalWeightKg:0.##} kg, {next.TotalVolumeM3:0.###} m³) asignado a {vehicle.Plate}.");

        return new DispatchResult(DispatchOutcome.Dispatched, next, vehicle,
            $"Pedido {next.Id} ({next.Service}, {next.TotalWeightKg:0.##} kg, {next.TotalVolumeM3:0.###} m³) asignado a {vehicle.Plate}.");
    }

    /// <summary>Cancels an order that has not been dispatched yet.</summary>
    public void Cancel(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        ShipmentStatus previous = order.Status;
        if (previous == ShipmentStatus.Received)
        {
            _warehouse.Buffer.Remove(order);
        }
        else if (previous == ShipmentStatus.Queued)
        {
            _queue.Remove(order);
        }
        else
        {
            throw new InvalidOperationException("Solo se pueden cancelar los pedidos que esperan en el buffer o en la cola.");
        }

        order.SetStatus(ShipmentStatus.Cancelled);
        ApplyLocations(order);
        Audit.Record(OperationType.Cancellation, order, previous, null, $"Pedido {order.Id} cancelado.");
    }

    /// <summary>Marks a dispatched order as delivered.</summary>
    public void MarkDelivered(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (order.Status != ShipmentStatus.Dispatched)
        {
            throw new InvalidOperationException("Solo los pedidos despachados pueden marcarse como entregados.");
        }

        order.SetStatus(ShipmentStatus.Delivered);
        ApplyLocations(order);
        Audit.Record(OperationType.StatusChange, order, ShipmentStatus.Dispatched, null,
            $"Pedido {order.Id} entregado.");
    }

    /// <summary>
    /// Marks the dispatched orders of a vehicle as delivered and unloads them from the vehicle so the unit becomes
    /// empty and ready for a new route. Returns how many orders were delivered.
    /// </summary>
    public int CompleteVehicleDelivery(Vehicle vehicle, Order[]? ordersToDeliver = null)
    {
        ArgumentNullException.ThrowIfNull(vehicle);

        Order[] assigned = vehicle.GetAssignedOrders();
        DynamicArray<Order> batch = new();
        for (int i = 0; i < assigned.Length; i++)
        {
            Order candidate = assigned[i];
            if (candidate.Status != ShipmentStatus.Dispatched)
            {
                continue;
            }

            if (ordersToDeliver is not null)
            {
                bool included = false;
                for (int j = 0; j < ordersToDeliver.Length; j++)
                {
                    if (ReferenceEquals(candidate, ordersToDeliver[j]))
                    {
                        included = true;
                        break;
                    }
                }

                if (!included)
                {
                    continue;
                }
            }

            batch.Add(candidate);
        }

        if (batch.Count == 0)
        {
            throw new InvalidOperationException($"El vehículo {vehicle.Plate} no tiene pedidos entregables a bordo.");
        }

        Order[] delivered = batch.ToArray();
        double deliveredKg = 0;
        double deliveredM3 = 0;
        for (int i = 0; i < delivered.Length; i++)
        {
            deliveredKg += delivered[i].TotalWeightKg;
            deliveredM3 += delivered[i].TotalVolumeM3;
            delivered[i].SetStatus(ShipmentStatus.Delivered);
            ApplyLocations(delivered[i]);
        }

        vehicle.RemoveDeliveredOrders(delivered);

        Audit.Record(
            OperationType.RouteCompleted,
            delivered[0],
            ShipmentStatus.Dispatched,
            vehicle,
            $"Ruta de {vehicle.Plate} completada: {delivered.Length} pedido(s) entregado(s) ({deliveredKg:0.##} kg, {deliveredM3:0.###} m³); unidad vacía.",
            delivered);

        return delivered.Length;
    }

    /// <summary>Reverts the last recorded operation (pop of the audit stack) and returns it.</summary>
    public AuditEntry Undo()
    {
        if (Audit.IsEmpty)
        {
            throw new EmptyStructureException("pila de auditoría");
        }

        AuditEntry entry = Audit.Peek();
        Revert(entry);   // if it fails, the entry stays in the stack
        Audit.Pop();
        return entry;
    }

    private void MoveToQueue(Order order, bool recordAudit)
    {
        if (!_warehouse.Buffer.Remove(order))
        {
            throw new InvalidOperationException($"El pedido {order.Id} no está en el buffer de recepción.");
        }

        order.SetStatus(ShipmentStatus.Queued);
        ApplyLocations(order);
        _queue.Enqueue(order);
        if (recordAudit)
        {
            Audit.Record(OperationType.StatusChange, order, ShipmentStatus.Received, null,
                $"Pedido {order.Id} liberado a la cola de prioridad.");
        }
    }

    private void Revert(AuditEntry entry)
    {
        switch (entry.Type)
        {
            case OperationType.OrderRegistered:
                RevertRegistration(entry.Order);
                break;

            case OperationType.StatusChange:
                RevertStatusChange(entry);
                break;

            case OperationType.Dispatch:
                RevertDispatch(entry);
                break;

            case OperationType.Cancellation:
                RevertCancellation(entry);
                break;

            case OperationType.RouteCompleted:
                RevertRouteCompleted(entry);
                break;

            default:
                throw new InvalidOperationException("Operación desconocida.");
        }
    }

    /// <summary>Undo of a registration: the order leaves the buffer or the queue and its packages leave the catalog.</summary>
    private void RevertRegistration(Order order)
    {
        if (order.Status == ShipmentStatus.Received)
        {
            _warehouse.Buffer.Remove(order);
        }
        else if (order.Status == ShipmentStatus.Queued)
        {
            _queue.Remove(order);
        }
        else
        {
            throw new InvalidOperationException("El registro no se puede revertir porque el pedido ya salió de la cola.");
        }

        foreach (Package package in order.GetPackages())
        {
            _warehouse.Catalog.Remove(package.TrackingNumber);
        }

        order.SetStatus(ShipmentStatus.Cancelled);
        ApplyLocations(order);
    }

    /// <summary>Undo of a state change: queue -> buffer (release) or delivered -> dispatched.</summary>
    private void RevertStatusChange(AuditEntry entry)
    {
        Order order = entry.Order;
        if (order.Status == ShipmentStatus.Queued && entry.PreviousStatus == ShipmentStatus.Received)
        {
            if (!_warehouse.Buffer.TryEnqueue(order))
            {
                throw new StructureFullException("buffer de recepción");
            }

            _queue.Remove(order);
            order.SetStatus(ShipmentStatus.Received);
            ApplyLocations(order);
        }
        else if (order.Status == ShipmentStatus.Delivered && entry.PreviousStatus == ShipmentStatus.Dispatched)
        {
            order.SetStatus(ShipmentStatus.Dispatched);
            ApplyLocations(order);
        }
        else
        {
            throw new InvalidOperationException("Este cambio de estado no se puede revertir.");
        }
    }

    /// <summary>Undo of a dispatch: the order leaves the vehicle (LIFO) and returns to the priority queue.</summary>
    private void RevertDispatch(AuditEntry entry)
    {
        if (entry.Vehicle is null)
        {
            throw new InvalidOperationException("La entrada de auditoría no tiene vehículo.");
        }

        entry.Vehicle.Unload(entry.Order);
        entry.Order.SetStatus(ShipmentStatus.Queued);
        ApplyLocations(entry.Order);
        _queue.Enqueue(entry.Order);
    }

    /// <summary>Undo of a completed vehicle route: restores all delivered orders back to Dispatched and reloads the vehicle.</summary>
    private void RevertRouteCompleted(AuditEntry entry)
    {
        if (entry.Vehicle is null)
        {
            throw new InvalidOperationException("La entrada de auditoría no tiene vehículo.");
        }

        Order[] orders = entry.AffectedOrders;
        entry.Vehicle.RestoreOrders(orders);
        for (int i = 0; i < orders.Length; i++)
        {
            orders[i].SetStatus(ShipmentStatus.Dispatched);
            ApplyLocations(orders[i]);
        }
    }

    /// <summary>Undo of a cancellation: the order returns to the structure where it was waiting.</summary>
    private void RevertCancellation(AuditEntry entry)
    {
        Order order = entry.Order;
        if (entry.PreviousStatus == ShipmentStatus.Received)
        {
            if (!_warehouse.Buffer.TryEnqueue(order))
            {
                throw new StructureFullException("buffer de recepción");
            }
        }
        else
        {
            _queue.Enqueue(order);
        }

        order.SetStatus(entry.PreviousStatus);
        ApplyLocations(order);
    }

    /// <summary>
    /// Keeps the warehouse location of every package of the order consistent with its state, so the catalog
    /// always says where the package physically is (reception, dispatch dock, inside a vehicle...).
    /// </summary>
    private void ApplyLocations(Order order)
    {
        string location = order.Status switch
        {
            ShipmentStatus.Received => WarehouseService.ReceptionLocation,
            ShipmentStatus.Queued => "Andén de despacho",
            ShipmentStatus.Dispatched => $"En tránsito ({FindVehicleOf(order)?.Plate ?? "vehículo"})",
            ShipmentStatus.Delivered => "Entregado",
            ShipmentStatus.Cancelled => "Cancelado",
            _ => "Sin asignar"
        };

        foreach (Package package in order.GetPackages())
        {
            package.Location = location;
        }
    }

    /// <summary>Vehicle that carries the order (it is in the order stack of exactly one vehicle), or null.</summary>
    private Vehicle? FindVehicleOf(Order order)
    {
        foreach (Vehicle vehicle in Fleet.ToArray())
        {
            foreach (Order assigned in vehicle.GetAssignedOrders())
            {
                if (ReferenceEquals(assigned, order))
                {
                    return vehicle;
                }
            }
        }

        return null;
    }
}
