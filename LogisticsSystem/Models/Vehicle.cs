using LogisticsSystem.DataStructures;

namespace LogisticsSystem.Models;

/// <summary>A delivery vehicle with a weight capacity. Assigned orders are kept in a linked stack.</summary>
public sealed class Vehicle
{
    private readonly LinkedStack<Order> _orders = new();

    /// <summary>Creates a vehicle.</summary>
    public Vehicle(string plate, string description, double capacityKg)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plate);
        if (!double.IsFinite(capacityKg) || capacityKg <= 0)
        {
            throw new ArgumentException("La capacidad debe ser mayor que 0 kg.", nameof(capacityKg));
        }

        Plate = plate.Trim().ToUpperInvariant();
        Description = description?.Trim() ?? string.Empty;
        CapacityKg = capacityKg;
    }

    /// <summary>License plate (unique).</summary>
    public string Plate { get; }

    /// <summary>Description (type of vehicle).</summary>
    public string Description { get; }

    /// <summary>Maximum load in kilograms.</summary>
    public double CapacityKg { get; }

    /// <summary>Number of orders assigned (including delivered ones).</summary>
    public int AssignedOrderCount => _orders.Count;

    /// <summary>Weight of the orders that are still on board (status Dispatched).</summary>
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

    /// <summary>Remaining capacity in kilograms.</summary>
    public double AvailableKg => CapacityKg - CurrentLoadKg;

    /// <summary>True when an additional weight fits in the vehicle.</summary>
    public bool CanLoad(double weightKg) => double.IsFinite(weightKg) && weightKg <= AvailableKg + 1e-9;

    /// <summary>Assigns an order to the vehicle. Throws when the capacity would be exceeded.</summary>
    public void Load(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!CanLoad(order.TotalWeightKg))
        {
            throw new InvalidOperationException(
                $"El vehículo {Plate} solo tiene {AvailableKg:0.##} kg disponibles; el pedido pesa {order.TotalWeightKg:0.##} kg.");
        }

        _orders.Push(order);
    }

    /// <summary>Removes the last assigned order (LIFO). Used when a dispatch is reverted.</summary>
    public void Unload(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (_orders.IsEmpty || !ReferenceEquals(_orders.Peek(), order))
        {
            throw new InvalidOperationException($"El pedido {order.Id} no es el último pedido cargado en {Plate}.");
        }

        _orders.Pop();
    }

    /// <summary>Returns the assigned orders, newest first.</summary>
    public Order[] GetAssignedOrders() => _orders.ToArray();

    /// <inheritdoc />
    public override string ToString() => $"{Plate} ({CapacityKg:0.##} kg)";
}
