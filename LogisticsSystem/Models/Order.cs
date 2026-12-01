namespace LogisticsSystem.Models;

/// <summary>
/// An order groups one or more packages of a customer. Orders are compared by dispatch priority:
/// express before standard and, with equal service, by arrival order (FIFO).
/// </summary>
public sealed class Order : IComparable<Order>
{
    private readonly Package[] _packages;

    /// <summary>Creates an order.</summary>
    public Order(string id, Customer customer, Package[] packages, long arrivalSequence)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(packages);
        if (packages.Length == 0)
        {
            throw new ArgumentException("Un pedido necesita al menos un paquete.", nameof(packages));
        }

        Id = id;
        Customer = customer;
        ArrivalSequence = arrivalSequence;
        CreatedAt = DateTime.Now;
        _packages = (Package[])packages.Clone();

        double total = 0;
        ServiceType service = ServiceType.Standard;
        foreach (Package package in _packages)
        {
            total += package.WeightKg;
            if (package.Service == ServiceType.Express)
            {
                service = ServiceType.Express;
            }
        }

        TotalWeightKg = total;
        Service = service;
        SetStatus(ShipmentStatus.Received);
    }

    /// <summary>Order identifier (for example ORD-0001).</summary>
    public string Id { get; }

    /// <summary>Customer that placed the order.</summary>
    public Customer Customer { get; }

    /// <summary>Monotonic arrival number used as FIFO tie-breaker.</summary>
    public long ArrivalSequence { get; }

    /// <summary>Creation timestamp.</summary>
    public DateTime CreatedAt { get; }

    /// <summary>Sum of the weights of its packages.</summary>
    public double TotalWeightKg { get; }

    /// <summary>Express when at least one package is express; otherwise standard.</summary>
    public ServiceType Service { get; }

    /// <summary>Current state of the order.</summary>
    public ShipmentStatus Status { get; private set; }

    /// <summary>Number of packages.</summary>
    public int PackageCount => _packages.Length;

    /// <summary>Returns a copy of the package array.</summary>
    public Package[] GetPackages() => (Package[])_packages.Clone();

    /// <summary>Changes the state of the order and of all of its packages.</summary>
    public void SetStatus(ShipmentStatus status)
    {
        Status = status;
        foreach (Package package in _packages)
        {
            package.Status = status;
        }
    }

    /// <summary>Negative when this order must be dispatched before <paramref name="other"/>.</summary>
    public int CompareTo(Order? other)
    {
        if (other is null)
        {
            return 1;   // IComparable contract: any instance is greater than null
        }

        if (Service != other.Service)
        {
            return Service == ServiceType.Express ? -1 : 1;
        }

        return ArrivalSequence.CompareTo(other.ArrivalSequence);
    }

    /// <inheritdoc />
    public override string ToString() => $"{Id} ({Service}, {TotalWeightKg:0.##} kg)";
}
