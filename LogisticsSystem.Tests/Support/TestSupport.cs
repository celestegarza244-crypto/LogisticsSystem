using System.Globalization;

namespace LogisticsSystem.Tests.Support;

/// <summary>Sets the invariant culture for the duration of a test so formatted text ("15.3 km") is machine independent.</summary>
internal sealed class CultureScope : IDisposable
{
    private readonly CultureInfo _previous = CultureInfo.CurrentCulture;

    public CultureScope() => CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

    public void Dispose() => CultureInfo.CurrentCulture = _previous;
}

/// <summary>Small factories shared by the tests.</summary>
internal static class TestData
{
    public static PackageDraft Draft(double weightKg = 1, ServiceType service = ServiceType.Standard, string zip = "64000") =>
        new(weightKg, 10, 10, 10, zip, service);

    public static Package MakePackage(string tracking, double weightKg = 1, ServiceType service = ServiceType.Standard, string zip = "64000") =>
        new(tracking, Draft(weightKg, service, zip), null);

    public static Customer MakeCustomer(string id = "C-001") => new(id, "Cliente Prueba", "8661000000", "Calle 1");

    public static Order MakeOrder(string id, long arrival, double weightKg = 1, ServiceType service = ServiceType.Standard)
    {
        Package package = MakePackage("MX" + (1_000_000_000L + arrival), weightKg, service);
        return new Order(id, MakeCustomer(), new[] { package }, arrival);
    }
}

/// <summary>Builders of the logistics networks used by the routing tests.</summary>
internal static class TestNetworks
{
    /// <summary>The demonstration network of Section 5 (6 nodes, 8 two-way roads).</summary>
    public static DistributionNetwork Demo()
    {
        DistributionNetwork network = new();
        network.AddNode("Almacén Central Frontera", NodeType.CentralWarehouse);   // N01
        network.AddNode("Centro de Acopio Monclova", NodeType.CollectionCenter);  // N02
        network.AddNode("Centro de Acopio Castaños", NodeType.CollectionCenter);  // N03
        network.AddNode("Entrega - Col. Centro", NodeType.DeliveryAddress);       // N04
        network.AddNode("Entrega - Col. Guadalupe", NodeType.DeliveryAddress);    // N05
        network.AddNode("Entrega - Col. Hidalgo", NodeType.DeliveryAddress);      // N06
        network.AddRoad(0, 1, 8.5, true);
        network.AddRoad(0, 2, 21.0, true);
        network.AddRoad(1, 3, 4.2, true);
        network.AddRoad(1, 4, 6.8, true);
        network.AddRoad(2, 5, 5.5, true);
        network.AddRoad(3, 4, 3.1, true);
        network.AddRoad(0, 3, 14.0, true);
        network.AddRoad(2, 4, 12.0, true);
        return network;
    }

    /// <summary>A chain N01 - N02 - ... - Nn with 1 km between neighbours (two-way).</summary>
    public static DistributionNetwork Line(int nodeCount)
    {
        DistributionNetwork network = new();
        for (int i = 0; i < nodeCount; i++)
        {
            network.AddNode("Nodo " + (i + 1), NodeType.CollectionCenter);
        }

        for (int i = 0; i + 1 < nodeCount; i++)
        {
            network.AddRoad(i, i + 1, 1, true);
        }

        return network;
    }

    /// <summary>Random directed network with integer weights (exact in floating point).</summary>
    public static DistributionNetwork Random(int nodeCount, int roadAttempts, int seed)
    {
        Random random = new(seed);
        DistributionNetwork network = new();
        for (int i = 0; i < nodeCount; i++)
        {
            network.AddNode("Nodo " + (i + 1), NodeType.CollectionCenter);
        }

        for (int k = 0; k < roadAttempts; k++)
        {
            int a = random.Next(nodeCount);
            int b = random.Next(nodeCount);
            if (a == b || network.GetNode(a).HasEdgeTo(network.GetNode(b)))
            {
                continue;
            }

            network.AddRoad(a, b, random.Next(1, 50), false);
        }

        return network;
    }
}

/// <summary>
/// Independent oracle: Floyd-Warshall over the same graph. It shares no code with Dijkstra, so agreement between
/// both is strong evidence of correctness.
/// </summary>
internal static class ReferenceShortestPaths
{
    public static double[,] AllPairs(DistributionNetwork network)
    {
        int n = network.NodeCount;
        double[,] d = new double[n, n];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                d[i, j] = i == j ? 0 : double.PositiveInfinity;
            }
        }

        foreach (DistributionNode node in network.GetNodes())
        {
            foreach (RoadEdge edge in node.GetEdges())
            {
                d[node.Index, edge.Target.Index] = Math.Min(d[node.Index, edge.Target.Index], edge.DistanceKm);
            }
        }

        for (int k = 0; k < n; k++)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (d[i, k] + d[k, j] < d[i, j])
                    {
                        d[i, j] = d[i, k] + d[k, j];
                    }
                }
            }
        }

        return d;
    }
}

/// <summary>Priority queue decorator that counts the calls, used to prove that DispatchService uses the injected queue.</summary>
internal sealed class SpyQueue : IPriorityQueue<Order>
{
    private readonly BinaryHeapPriorityQueue<Order> _inner = new();

    public int EnqueueCalls { get; private set; }

    public int DequeueCalls { get; private set; }

    public int Count => _inner.Count;

    public bool IsEmpty => _inner.IsEmpty;

    public void Enqueue(Order item)
    {
        EnqueueCalls++;
        _inner.Enqueue(item);
    }

    public Order Dequeue()
    {
        DequeueCalls++;
        return _inner.Dequeue();
    }

    public Order Peek() => _inner.Peek();

    public bool Remove(Order item) => _inner.Remove(item);

    public void Clear() => _inner.Clear();

    public Order[] ToSortedArray() => _inner.ToSortedArray();
}

/// <summary>Warehouse + fleet + dispatch service wired together with fictitious data.</summary>
internal sealed class DispatchFixture
{
    public DispatchFixture(int bufferCapacity = 50, bool autoRelease = true, double[]? vehicleCapacities = null,
        IPriorityQueue<Order>? queue = null, IndexKind indexKind = IndexKind.HashTable)
    {
        Catalog = new PackageCatalog(indexKind);
        Warehouse = new WarehouseService(Catalog, bufferCapacity);
        Fleet = new VehicleFleet();
        double[] capacities = vehicleCapacities ?? new[] { 1000.0 };
        for (int i = 0; i < capacities.Length; i++)
        {
            Fleet.Add(new Vehicle("TRK-" + (i + 1).ToString("000"), "Vehículo de prueba", capacities[i]));
        }

        Dispatch = new DispatchService(Warehouse, Fleet, queue) { AutoRelease = autoRelease };
        Customer = Warehouse.RegisterCustomer("Ana Prueba", "8661000001", "Calle Falsa 123");
    }

    public PackageCatalog Catalog { get; }

    public WarehouseService Warehouse { get; }

    public VehicleFleet Fleet { get; }

    public DispatchService Dispatch { get; }

    public Customer Customer { get; }

    /// <summary>Submits an order with one package of the given weight and service.</summary>
    public Order Submit(double weightKg = 1, ServiceType service = ServiceType.Standard) =>
        Dispatch.SubmitOrder(Customer, new[] { TestData.Draft(weightKg, service) });
}
