using LogisticsSystem.DataStructures;

namespace LogisticsSystem.Models;

public sealed class Vehicle
{
    private readonly LinkedStack<Order> _orders = new();

    public Vehicle(string plate, string description, double capacityKg, double capacityM3 = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plate);
        if (!double.IsFinite(capacityKg) || capacityKg <= 0)
        {
            throw new ArgumentException("La capacidad de peso debe ser mayor que 0 kg.", nameof(capacityKg));
        }

        if (!double.IsFinite(capacityM3) || capacityM3 < 0)
        {
            throw new ArgumentException("La capacidad de volumen no puede ser negativa.", nameof(capacityM3));
        }

        Plate = plate.Trim().ToUpperInvariant();
        Description = description?.Trim() ?? string.Empty;
        CapacityKg = capacityKg;
        CapacityM3 = capacityM3 > 0 ? capacityM3 : Math.Round(capacityKg / 250.0, 2);
    }

    public string Plate { get; }

    public string Description { get; }

    public double CapacityKg { get; }

    public double CapacityM3 { get; }

    public int AssignedOrderCount => _orders.Count;

    public double CurrentLoadKg
    {
        get
        {
            double total = 0;
            foreach (Order order in _orders.ToArray())
            {
                if (order.Status == ShipmentStatus.Dispatched)
                {
                    total += order.TotalWeightKg;
                }
            }

            return total;
        }
    }

    public double CurrentVolumeM3
    {
        get
        {
            double total = 0;
            foreach (Order order in _orders.ToArray())
            {
                if (order.Status == ShipmentStatus.Dispatched)
                {
                    total += order.TotalVolumeM3;
                }
            }

            return total;
        }
    }

    public double AvailableKg => CapacityKg - CurrentLoadKg;

    public double AvailableM3 => CapacityM3 - CurrentVolumeM3;

    public bool CanLoad(double weightKg, double volumeM3 = 0) =>
        double.IsFinite(weightKg)
        && double.IsFinite(volumeM3)
        && weightKg <= AvailableKg + 1e-9
        && volumeM3 <= AvailableM3 + 1e-9;

    public void Load(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!CanLoad(order.TotalWeightKg, order.TotalVolumeM3))
        {
            throw new InvalidOperationException(
                $"El vehículo {Plate} solo dispone de {AvailableKg:0.##} kg y {AvailableM3:0.###} m³; " +
                $"el pedido requiere {order.TotalWeightKg:0.##} kg y {order.TotalVolumeM3:0.###} m³.");
        }

        _orders.Push(order);
    }

    public void Unload(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (_orders.IsEmpty || !ReferenceEquals(_orders.Peek(), order))
        {
            throw new InvalidOperationException($"El pedido {order.Id} no es el último pedido cargado en {Plate}.");
        }

        _orders.Pop();
    }

    /// <summary>Removes the specified delivered orders from the vehicle load stack so the vehicle becomes free.</summary>
    public void RemoveDeliveredOrders(Order[] deliveredOrders)
    {
        ArgumentNullException.ThrowIfNull(deliveredOrders);
        Order[] current = _orders.ToArray(); // top to bottom
        while (!_orders.IsEmpty)
        {
            _orders.Pop();
        }

        // Re-push in reverse (bottom to top) any orders that were not part of the delivered batch
        for (int i = current.Length - 1; i >= 0; i--)
        {
            bool wasDelivered = false;
            for (int j = 0; j < deliveredOrders.Length; j++)
            {
                if (ReferenceEquals(current[i], deliveredOrders[j]))
                {
                    wasDelivered = true;
                    break;
                }
            }

            if (!wasDelivered)
            {
                _orders.Push(current[i]);
            }
        }
    }

    /// <summary>Restores a batch of orders back onto the vehicle load stack (used when undoing a completed route).</summary>
    public void RestoreOrders(Order[] ordersTopToBottom)
    {
        ArgumentNullException.ThrowIfNull(ordersTopToBottom);
        for (int i = ordersTopToBottom.Length - 1; i >= 0; i--)
        {
            _orders.Push(ordersTopToBottom[i]);
        }
    }

    public Order[] GetAssignedOrders() => _orders.ToArray();

    public override string ToString() => $"{Plate} ({CapacityKg:0.##} kg / {CapacityM3:0.##} m³)";
}
