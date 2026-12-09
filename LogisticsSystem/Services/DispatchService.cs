using LogisticsSystem.Abstractions;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Servicio de despacho: cola de prioridad de pedidos, asignación a vehículos y reversión
/// de operaciones mediante la pila de auditoría.
/// </summary>
public sealed class DispatchService
{
    private readonly WarehouseService _warehouse;
    private readonly IPriorityQueue<Order> _queue;

    /// <summary>Crea el servicio de despacho.</summary>
    /// <param name="warehouse">Buffer de recepción y catálogo de paquetes.</param>
    /// <param name="fleet">Flota de vehículos disponible.</param>
    /// <param name="queue">
    /// Cola de prioridad de pedidos (cualquier <see cref="IPriorityQueue{T}"/>).
    /// Si es null, usa <see cref="BinaryHeapPriorityQueue{T}"/>.
    /// </param>
    public DispatchService(WarehouseService warehouse, VehicleFleet fleet, IPriorityQueue<Order>? queue = null)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(fleet);
        _warehouse = warehouse;
        Fleet = fleet;
        _queue = queue ?? new BinaryHeapPriorityQueue<Order>();
    }

    /// <summary>Flota utilizada para asignar cargas.</summary>
    public VehicleFleet Fleet { get; }

    /// <summary>Pila de auditoría de operaciones.</summary>
    public AuditLog Audit { get; } = new();

    /// <summary>Si es true, los pedidos nuevos pasan del buffer a la cola de prioridad de inmediato.</summary>
    public bool AutoRelease { get; set; } = true;

    /// <summary>Si es true, valida al registrar que el pedido no supere la capacidad del vehículo más grande.</summary>
    public bool EnforceFleetCapacityOnSubmit { get; set; }

    /// <summary>Cantidad de pedidos esperando en la cola de prioridad.</summary>
    public int QueuedCount => _queue.Count;

    /// <summary>Cambia la política de prioridad y reconstruye el montículo con el nuevo criterio.</summary>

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

    /// <summary>Registra un pedido (buffer + auditoría) y opcionalmente lo libera a la cola.</summary>
    public Order SubmitOrder(Customer customer, PackageDraft[] drafts)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(drafts);

        // Validación de límite máximo de carga y espacio de la flota
        if (EnforceFleetCapacityOnSubmit && drafts.Length > 0)
        {
            double totalKg = 0;
            double totalM3 = 0;
            for (int i = 0; i < drafts.Length; i++)
            {
                drafts[i].Validate();
                totalKg += drafts[i].WeightKg;
                totalM3 += (drafts[i].LengthCm * drafts[i].WidthCm * drafts[i].HeightCm) / 1_000_000.0;
            }

            Fleet.EnsureOrderFitsCapacity(totalKg, totalM3);
        }

        Order order = _warehouse.CreateOrder(customer, drafts);
        Audit.Record(OperationType.OrderRegistered, order, ShipmentStatus.Received, null,
            $"Pedido {order.Id} registrado para {customer.Name} ({order.PackageCount} paquete(s), {order.Service}).");

        if (AutoRelease)
        {
            MoveToQueue(order, recordAudit: false);
        }

        return order;
    }

    /// <summary>Pasa todos los pedidos del buffer de recepción a la cola de prioridad en orden FIFO.</summary>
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
    /// Toma el pedido de mayor prioridad y lo asigna a la unidad con mejor ajuste (Best-Fit).
    /// Solo lo extrae de la cola si existe un vehículo con capacidad suficiente.
    /// </summary>
    public DispatchResult DispatchNext()
    {
        if (_queue.IsEmpty)
        {
            return new DispatchResult(DispatchOutcome.QueueEmpty, null, null, "No hay pedidos en espera de despacho.");
        }

        // Consulta el pedido más prioritario sin extraerlo hasta confirmar cupo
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

    /// <summary>Cancela un pedido que aún espera en el buffer o en la cola.</summary>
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

    /// <summary>Marca un pedido en tránsito como entregado.</summary>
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
    /// Marca como entregados los pedidos en tránsito de una unidad y la descarga para dejarla disponible.
    /// Devuelve la cantidad de pedidos entregados.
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

    /// <summary>Revierte la última operación registrada en la pila de auditoría y la devuelve.</summary>
    public AuditEntry Undo()
    {
        if (Audit.IsEmpty)
        {
            throw new EmptyStructureException("pila de auditoría");
        }

        AuditEntry entry = Audit.Peek();
        Revert(entry);   // si falla, la entrada se mantiene en la pila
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

    /// <summary>Deshace un registro: retira el pedido del buffer o cola y elimina sus paquetes del catálogo.</summary>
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

    /// <summary>Deshace un cambio de estado: cola a buffer o entregado a en tránsito.</summary>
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

    /// <summary>Deshace un despacho: descarga el pedido del vehículo (LIFO) y lo devuelve a la cola.</summary>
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

    /// <summary>Deshace una entrega completada: vuelve los pedidos a tránsito y los recarga en la unidad.</summary>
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

    /// <summary>Deshace una cancelación devolviendo el pedido a la estructura donde esperaba.</summary>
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
    /// Sincroniza la ubicación física de los paquetes del pedido con su estado actual
    /// (recepción, andén, vehículo, entregado o cancelado).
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

    /// <summary>Devuelve el vehículo que transporta el pedido, o null si no está cargado.</summary>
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
