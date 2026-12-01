using LogisticsSystem.Tests.Support;

namespace LogisticsSystem.Tests.Models;

/// <summary>Validación de los datos de un paquete (RF-02) y de sus casos de borde numéricos.</summary>
public class PackageDraftTests
{
    [Fact]
    public void ValidDraft_PassesValidation()
    {
        PackageDraft draft = new(12.5, 30, 20, 10, "25000", ServiceType.Express);

        draft.Validate();   // does not throw
    }

    [Fact]
    public void Boundaries_AreAccepted()
    {
        new PackageDraft(1000, 1, 1, 1, "00000", ServiceType.Standard).Validate();
        new PackageDraft(0.001, 0.001, 0.001, 0.001, "99999", ServiceType.Standard).Validate();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1000.01)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void InvalidWeight_IsRejected(double weight)
    {
        PackageDraft draft = new(weight, 10, 10, 10, "64000", ServiceType.Standard);

        Assert.Throws<ArgumentException>(() => draft.Validate());
    }

    [Theory]
    [InlineData(0, 10, 10)]
    [InlineData(10, -1, 10)]
    [InlineData(10, 10, 0)]
    [InlineData(double.NaN, 10, 10)]
    [InlineData(10, double.PositiveInfinity, 10)]
    [InlineData(10, 10, double.NaN)]
    public void InvalidDimensions_AreRejected(double length, double width, double height)
    {
        PackageDraft draft = new(1, length, width, height, "64000", ServiceType.Standard);

        Assert.Throws<ArgumentException>(() => draft.Validate());
    }

    [Theory]
    [InlineData("1234")]
    [InlineData("123456")]
    [InlineData("12a45")]
    [InlineData("1234 ")]
    [InlineData("")]
    [InlineData("     ")]
    [InlineData(null)]
    public void InvalidZipCode_IsRejected(string? zip)
    {
        PackageDraft draft = new(1, 10, 10, 10, zip!, ServiceType.Standard);

        Assert.Throws<ArgumentException>(() => draft.Validate());
    }
}

/// <summary>Paquete, cliente y pedido (Fase 2).</summary>
public class PackageCustomerOrderTests
{
    [Fact]
    public void Package_StartsReceivedWithoutLocation_AndComputesVolume()
    {
        Package package = new("MX1", new PackageDraft(2, 10, 20, 30, "64000", ServiceType.Standard), null);

        Assert.Equal(ShipmentStatus.Received, package.Status);
        Assert.Equal("Sin asignar", package.Location);
        Assert.Equal(6000, package.VolumeCm3);
        Assert.Null(package.OrderId);
    }

    [Fact]
    public void Package_RejectsBlankTrackingNumber_NullDraft_AndInvalidDraft()
    {
        PackageDraft valid = TestData.Draft();

        Assert.ThrowsAny<ArgumentException>(() => new Package(" ", valid, null));
        Assert.Throws<ArgumentNullException>(() => new Package("MX1", null!, null));
        Assert.Throws<ArgumentException>(() => new Package("MX1", valid with { WeightKg = double.NaN }, null));
    }

    [Fact]
    public void Customer_ToString_ShowsIdAndName()
    {
        Customer customer = new("C-007", "Luis Pérez", "1", "Calle 2");

        Assert.Equal("C-007 - Luis Pérez", customer.ToString());
    }

    [Fact]
    public void Order_SumsWeights_AndIsExpressWhenAnyPackageIsExpress()
    {
        Package[] packages =
        {
            TestData.MakePackage("MX1", 2.5),
            TestData.MakePackage("MX2", 4, ServiceType.Express),
            TestData.MakePackage("MX3", 1.5)
        };

        Order order = new("ORD-1", TestData.MakeCustomer(), packages, 1);

        Assert.Equal(8, order.TotalWeightKg);
        Assert.Equal(ServiceType.Express, order.Service);
        Assert.Equal(3, order.PackageCount);
        Assert.Equal(ShipmentStatus.Received, order.Status);
    }

    [Fact]
    public void Order_WithOnlyStandardPackages_IsStandard()
    {
        Order order = TestData.MakeOrder("ORD-1", 1);

        Assert.Equal(ServiceType.Standard, order.Service);
    }

    [Fact]
    public void Order_RejectsInvalidArguments()
    {
        Package[] one = { TestData.MakePackage("MX1") };

        Assert.Throws<ArgumentException>(() => new Order("ORD-1", TestData.MakeCustomer(), Array.Empty<Package>(), 1));
        Assert.Throws<ArgumentNullException>(() => new Order("ORD-1", TestData.MakeCustomer(), null!, 1));
        Assert.Throws<ArgumentNullException>(() => new Order("ORD-1", null!, one, 1));
        Assert.ThrowsAny<ArgumentException>(() => new Order(" ", TestData.MakeCustomer(), one, 1));
    }

    [Fact]
    public void Order_StatusChange_IsAppliedToItsPackages()
    {
        Package[] packages = { TestData.MakePackage("MX1"), TestData.MakePackage("MX2") };
        Order order = new("ORD-1", TestData.MakeCustomer(), packages, 1);

        order.SetStatus(ShipmentStatus.Dispatched);

        Assert.Equal(ShipmentStatus.Dispatched, order.Status);
        Assert.All(packages, p => Assert.Equal(ShipmentStatus.Dispatched, p.Status));
    }

    [Fact]
    public void Order_GetPackages_ReturnsACopy()
    {
        Order order = TestData.MakeOrder("ORD-1", 1);

        Package[] copy = order.GetPackages();
        copy[0] = null!;

        Assert.NotNull(order.GetPackages()[0]);
    }

    [Fact]
    public void Order_ConstructorCopiesTheInputArray()
    {
        Package[] packages = { TestData.MakePackage("MX1") };
        Order order = new("ORD-1", TestData.MakeCustomer(), packages, 1);

        packages[0] = null!;

        Assert.NotNull(order.GetPackages()[0]);
    }

    [Fact]
    public void CompareTo_ExpressGoesFirst_ThenArrivalOrder()
    {
        Order standardEarly = TestData.MakeOrder("ORD-1", 1);
        Order standardLate = TestData.MakeOrder("ORD-2", 2);
        Order expressLate = TestData.MakeOrder("ORD-3", 3, service: ServiceType.Express);

        Assert.True(expressLate.CompareTo(standardEarly) < 0);
        Assert.True(standardEarly.CompareTo(expressLate) > 0);
        Assert.True(standardEarly.CompareTo(standardLate) < 0);
        Assert.Equal(0, standardEarly.CompareTo(standardEarly));
    }

    [Fact]
    public void CompareTo_Null_FollowsTheIComparableContract()
    {
        Order order = TestData.MakeOrder("ORD-1", 1);

        Assert.True(order.CompareTo(null) > 0);
    }
}

/// <summary>Vehículo y flota (Fase 2 y 3): capacidad, mejor ajuste y pila de carga.</summary>
public class VehicleAndFleetTests
{
    [Fact]
    public void Plate_IsNormalized()
    {
        Vehicle vehicle = new("  trk-9 ", "Pickup", 100);

        Assert.Equal("TRK-9", vehicle.Plate);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void InvalidCapacity_IsRejected(double capacity)
    {
        Assert.Throws<ArgumentException>(() => new Vehicle("TRK-1", "x", capacity));
    }

    [Fact]
    public void BlankPlate_IsRejected()
    {
        Assert.ThrowsAny<ArgumentException>(() => new Vehicle("  ", "x", 10));
    }

    [Fact]
    public void NullDescription_BecomesEmptyText()
    {
        Vehicle vehicle = new("TRK-1", null!, 10);

        Assert.Equal(string.Empty, vehicle.Description);
    }

    [Fact]
    public void Load_RespectsTheCapacity_AndExactFitIsAllowed()
    {
        Vehicle vehicle = new("TRK-1", "x", 100);
        Order first = TestData.MakeOrder("ORD-1", 1, 60);
        Order tooBig = TestData.MakeOrder("ORD-2", 2, 50);
        Order exact = TestData.MakeOrder("ORD-3", 3, 40);

        vehicle.Load(first);
        first.SetStatus(ShipmentStatus.Dispatched);

        Assert.Equal(60, vehicle.CurrentLoadKg);
        Assert.Equal(40, vehicle.AvailableKg);
        Assert.False(vehicle.CanLoad(50));
        Assert.Throws<InvalidOperationException>(() => vehicle.Load(tooBig));
        Assert.True(vehicle.CanLoad(40));
        vehicle.Load(exact);
        Assert.Equal(2, vehicle.AssignedOrderCount);
    }

    [Fact]
    public void CurrentLoad_OnlyCountsOrdersStillOnBoard()
    {
        Vehicle vehicle = new("TRK-1", "x", 100);
        Order order = TestData.MakeOrder("ORD-1", 1, 70);
        vehicle.Load(order);
        order.SetStatus(ShipmentStatus.Dispatched);
        Assert.Equal(70, vehicle.CurrentLoadKg);

        order.SetStatus(ShipmentStatus.Delivered);

        Assert.Equal(0, vehicle.CurrentLoadKg);
        Assert.Equal(1, vehicle.AssignedOrderCount);   // it stays in the history of the vehicle
    }

    [Fact]
    public void CanLoad_RejectsNonFiniteWeights()
    {
        Vehicle vehicle = new("TRK-1", "x", 100);

        Assert.False(vehicle.CanLoad(double.NaN));
        Assert.False(vehicle.CanLoad(double.PositiveInfinity));
    }

    [Fact]
    public void Unload_OnlyAcceptsTheLastLoadedOrder()
    {
        Vehicle vehicle = new("TRK-1", "x", 100);
        Order first = TestData.MakeOrder("ORD-1", 1, 10);
        Order second = TestData.MakeOrder("ORD-2", 2, 10);
        vehicle.Load(first);
        vehicle.Load(second);

        Assert.Throws<InvalidOperationException>(() => vehicle.Unload(first));
        Assert.Throws<ArgumentNullException>(() => vehicle.Unload(null!));
        vehicle.Unload(second);
        vehicle.Unload(first);
        Assert.Equal(0, vehicle.AssignedOrderCount);
        Assert.Throws<InvalidOperationException>(() => vehicle.Unload(first));   // empty vehicle
    }

    [Fact]
    public void Load_Null_Throws()
    {
        Vehicle vehicle = new("TRK-1", "x", 100);

        Assert.Throws<ArgumentNullException>(() => vehicle.Load(null!));
    }

    [Fact]
    public void Fleet_RejectsDuplicatePlates_IgnoringCase()
    {
        VehicleFleet fleet = new();
        fleet.Add(new Vehicle("TRK-1", "x", 100));

        Assert.Throws<DuplicateKeyException>(() => fleet.Add(new Vehicle("trk-1", "y", 200)));
        Assert.Throws<ArgumentNullException>(() => fleet.Add(null!));
        Assert.Equal(1, fleet.Count);
    }

    [Fact]
    public void Fleet_FindByPlate_IsCaseInsensitive_AndNullSafe()
    {
        VehicleFleet fleet = new();
        fleet.Add(new Vehicle("TRK-1", "x", 100));

        Assert.NotNull(fleet.FindByPlate(" trk-1 "));
        Assert.Null(fleet.FindByPlate("NOPE"));
        Assert.Throws<ArgumentNullException>(() => fleet.FindByPlate(null!));
    }

    [Fact]
    public void Fleet_FindBestFit_ChoosesTheTightestVehicleThatFits()
    {
        VehicleFleet fleet = new();
        fleet.Add(new Vehicle("BIG", "x", 3000));
        fleet.Add(new Vehicle("MID", "x", 900));
        fleet.Add(new Vehicle("SML", "x", 400));

        Assert.Equal("SML", fleet.FindBestFit(100)!.Plate);
        Assert.Equal("MID", fleet.FindBestFit(500)!.Plate);
        Assert.Equal("BIG", fleet.FindBestFit(1500)!.Plate);
        Assert.Null(fleet.FindBestFit(5000));
    }

    [Fact]
    public void EmptyFleet_HasNoBestFitAndZeroCapacity()
    {
        VehicleFleet fleet = new();

        Assert.Null(fleet.FindBestFit(1));
        Assert.Equal(0, fleet.MaxCapacityKg);
        Assert.Empty(fleet.ToArray());
    }

    [Fact]
    public void Fleet_ToArray_KeepsInsertionOrder_AndMaxCapacityIsFound()
    {
        VehicleFleet fleet = new();
        fleet.Add(new Vehicle("A", "x", 10));
        fleet.Add(new Vehicle("B", "x", 30));
        fleet.Add(new Vehicle("C", "x", 20));

        Assert.Equal(new[] { "A", "B", "C" }, fleet.ToArray().Select(v => v.Plate).ToArray());
        Assert.Equal(30, fleet.MaxCapacityKg);
    }
}

/// <summary>Vértices y aristas de la red logística (Fase 2 y 5).</summary>
public class DistributionNodeTests
{
    private static DistributionNode Node(int index) => new(index, "Nodo " + index, NodeType.CollectionCenter);

    [Theory]
    [InlineData(0, "N01")]
    [InlineData(9, "N10")]
    [InlineData(99, "N100")]
    public void Code_IsOneBased(int index, string expected)
    {
        Assert.Equal(expected, Node(index).Code);
    }

    [Fact]
    public void AddEdge_StoresTheRoad_AndGetEdgesReturnsNewestFirst()
    {
        DistributionNode a = Node(0);
        DistributionNode b = Node(1);
        DistributionNode c = Node(2);

        a.AddEdge(b, 5);
        a.AddEdge(c, 7.5);

        RoadEdge[] edges = a.GetEdges();
        Assert.Equal(2, a.EdgeCount);
        Assert.Same(c, edges[0].Target);
        Assert.Same(b, edges[1].Target);
        Assert.Equal(7.5, edges[0].DistanceKm);
        Assert.True(a.HasEdgeTo(b));
        Assert.False(b.HasEdgeTo(a));   // one-way unless the reverse road is added
    }

    [Fact]
    public void AddEdge_RejectsLoopsNullsAndDuplicates()
    {
        DistributionNode a = Node(0);
        DistributionNode b = Node(1);
        a.AddEdge(b, 5);

        Assert.Throws<ArgumentException>(() => a.AddEdge(a, 1));
        Assert.Throws<ArgumentNullException>(() => a.AddEdge(null!, 1));
        Assert.Throws<InvalidOperationException>(() => a.AddEdge(b, 9));
        Assert.Equal(1, a.EdgeCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void AddEdge_RejectsWeightsThatBreakDijkstra(double distance)
    {
        DistributionNode a = Node(0);
        DistributionNode b = Node(1);

        Assert.Throws<ArgumentException>(() => a.AddEdge(b, distance));

        Assert.Equal(0, a.EdgeCount);
        Assert.Null(a.FirstEdge);
    }

    [Fact]
    public void RouteResult_CopiesItsArrays_SoItCannotBeAltered()
    {
        DistributionNode origin = Node(0);
        DistributionNode destination = Node(1);
        double[] distances = { 0, 5 };
        int[] previous = { -1, 0 };
        DistributionNode[] path = { origin, destination };

        RouteResult result = new(origin, destination, distances, previous, path, Array.Empty<DijkstraStep>());
        distances[1] = 999;
        previous[1] = -1;
        path[1] = origin;

        Assert.True(result.Found);
        Assert.Equal(5, result.TotalKm);
        Assert.Equal(0, result.PreviousOf(1));
        Assert.Same(destination, result.Path[1]);
        Assert.Equal(2, result.NodeCount);
        Assert.True(result.PathContains(1));
        Assert.False(result.PathContains(7));
    }
}
