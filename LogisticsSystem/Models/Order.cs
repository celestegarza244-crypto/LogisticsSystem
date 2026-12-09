namespace LogisticsSystem.Models;

public sealed class Order : IComparable<Order>
{
    public static DispatchPriorityMode DispatchMode { get; set; } = DispatchPriorityMode.ExpressThenFifo;

    private readonly Package[] _packages;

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

        double totalWeight = 0;
        double totalVolumeCm3 = 0;
        ServiceType service = ServiceType.Standard;
        foreach (Package package in _packages)
        {
            totalWeight += package.WeightKg;
            totalVolumeCm3 += package.VolumeCm3;
            if (package.Service == ServiceType.Express)
            {
                service = ServiceType.Express;
            }
        }

        TotalWeightKg = totalWeight;
        TotalVolumeCm3 = totalVolumeCm3;
        Service = service;
        SetStatus(ShipmentStatus.Received);
    }

    public string Id { get; }

    public Customer Customer { get; }

    public long ArrivalSequence { get; }

    public DateTime CreatedAt { get; }

    public double TotalWeightKg { get; }

    public double TotalVolumeCm3 { get; }

    public double TotalVolumeM3 => TotalVolumeCm3 / 1_000_000.0;

    public ServiceType Service { get; }

    public ShipmentStatus Status { get; private set; }

    public int PackageCount => _packages.Length;

    public Package[] GetPackages() => (Package[])_packages.Clone();

    public void SetStatus(ShipmentStatus status)
    {
        Status = status;
        foreach (Package package in _packages)
        {
            package.Status = status;
        }
    }

    public int CompareTo(Order? other)
    {
        if (other is null)
        {
            return 1;
        }

        if (Service != other.Service)
        {
            return Service == ServiceType.Express ? -1 : 1;
        }

        if (DispatchMode == DispatchPriorityMode.ExpressThenLargestFirst)
        {
            int byVolume = other.TotalVolumeCm3.CompareTo(TotalVolumeCm3);
            if (byVolume != 0)
            {
                return byVolume;
            }

            int byWeight = other.TotalWeightKg.CompareTo(TotalWeightKg);
            if (byWeight != 0)
            {
                return byWeight;
            }
        }

        return ArrivalSequence.CompareTo(other.ArrivalSequence);
    }

    public override string ToString() => $"{Id} ({Service}, {TotalWeightKg:0.##} kg, {TotalVolumeM3:0.###} m³)";
}
