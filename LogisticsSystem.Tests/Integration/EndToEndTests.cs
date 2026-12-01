using LogisticsSystem.Tests.Support;

namespace LogisticsSystem.Tests.Integration;

/// <summary>
/// Pruebas de integración: varios módulos de las fases 2 a 6 trabajando juntos con los datos de demostración,
/// igual que en la aplicación.
/// </summary>
public class EndToEndTests
{
    private sealed class App
    {
        public PackageCatalog Catalog { get; } = new(IndexKind.HashTable);
        public VehicleFleet Fleet { get; } = new();
        public DistributionNetwork Network { get; } = new();
        public WarehouseService Warehouse { get; }
        public DispatchService Dispatch { get; }
        public DijkstraRouter Router { get; }

        public App()
        {
            Warehouse = new WarehouseService(Catalog);
            Dispatch = new DispatchService(Warehouse, Fleet);
            Router = new DijkstraRouter(Network);
            DemoData.Seed(Warehouse, Fleet, Network);
        }
    }

    [Fact]
    public void FullDeliveryFlow_Register_Dispatch_Route_Deliver_Undo()
    {
        using CultureScope culture = new();
        App app = new();
        Customer customer = app.Warehouse.GetCustomers()[0];

        Order standard = app.Dispatch.SubmitOrder(customer, new[] { TestData.Draft(20) });
        Order express = app.Dispatch.SubmitOrder(customer, new[] { TestData.Draft(5, ServiceType.Express), TestData.Draft(8) });

        DispatchResult first = app.Dispatch.DispatchNext();
        Assert.Same(express, first.Order);                       // express is attended first
        Assert.Equal(13, first.Vehicle!.CurrentLoadKg);

        RouteResult route = app.Router.FindShortestPath(0, 4);   // warehouse -> Col. Guadalupe
        string sheet = RouteSheetBuilder.Build(route, first.Vehicle, new DateTime(2026, 11, 30, 9, 0, 0));
        Assert.Contains(first.Vehicle.Plate, sheet);
        Assert.Contains("15.3 km", sheet);

        app.Dispatch.MarkDelivered(express);
        Assert.Equal(0, first.Vehicle.CurrentLoadKg);

        app.Dispatch.Undo();   // delivery
        app.Dispatch.Undo();   // dispatch
        Assert.Equal(ShipmentStatus.Queued, express.Status);
        Assert.Equal(2, app.Dispatch.QueuedCount);
        Assert.Same(express, app.Dispatch.GetQueueSnapshot()[0]);
        Assert.Equal(ShipmentStatus.Queued, standard.Status);
    }

    [Fact]
    public void CatalogSortingAndSearch_AgreeAcrossBothIndexStructures()
    {
        Package[] batch = SortBenchmark.GeneratePackages(2500, new Random(11));
        PackageCatalog catalog = new(IndexKind.HashTable);
        foreach (Package package in batch)
        {
            catalog.Register(package);
        }

        Package[] fromHash = catalog.GetAll();
        catalog.SwitchTo(IndexKind.BinarySearchTree);
        Package[] fromTree = catalog.GetAll();

        new QuickSorter().Sort(fromHash, PackageComparers.For(SortCriterion.Weight));
        new MergeSorter().Sort(fromTree, PackageComparers.For(SortCriterion.Weight));

        Assert.Equal(2500, fromHash.Length);
        for (int i = 0; i < fromHash.Length; i++)
        {
            Assert.Same(fromTree[i], fromHash[i]);
        }

        foreach (Package package in batch.Take(100))
        {
            Assert.Same(package, catalog.Find(package.TrackingNumber));
            Assert.True(catalog.Remove(package.TrackingNumber));
        }

        Assert.Equal(2400, catalog.Count);
    }

    [Fact]
    public void RoutesAreRecalculated_WhenTheNetworkGrows_AndDisconnectedNodesAreReported()
    {
        using CultureScope culture = new();
        App app = new();
        DistributionNode far = app.Network.AddNode("Rancho lejano", NodeType.DeliveryAddress);   // N07, no roads yet

        RouteResult unreachable = app.Router.FindShortestPath(0, far.Index);
        Assert.False(unreachable.Found);
        Assert.Contains("SIN RUTA", RouteSheetBuilder.Build(unreachable, null, DateTime.Now));

        app.Network.AddRoad(5, far.Index, 9.5, true);   // N06 <-> N07
        RouteResult reachable = app.Router.FindShortestPath(0, far.Index);

        Assert.True(reachable.Found);
        Assert.Equal(36, reachable.TotalKm, 9);   // 26.5 to N06 plus 9.5
        Assert.Equal(new[] { "N01", "N03", "N06", "N07" }, reachable.Path.Select(n => n.Code).ToArray());
    }

    [Fact]
    public void DemoDataSeed_IsConsistentWithTheWholeApplication()
    {
        App app = new();

        Assert.Equal(3, app.Fleet.Count);
        Assert.Equal(3000, app.Fleet.MaxCapacityKg);
        Assert.Equal(0, app.Dispatch.QueuedCount);
        Assert.True(app.Dispatch.Audit.IsEmpty);

        for (int from = 0; from < app.Network.NodeCount; from++)
        {
            for (int to = 0; to < app.Network.NodeCount; to++)
            {
                Assert.True(app.Router.FindShortestPath(from, to, false).Found, $"{from} -> {to}");   // connected network
            }
        }
    }

    [Fact]
    public void StressTest_ManyOrders_ThroughTheWholePipeline()
    {
        DispatchFixture f = new(bufferCapacity: 5000, vehicleCapacities: new[] { 1_000_000.0 });
        for (int i = 0; i < 2000; i++)
        {
            f.Submit(1 + i % 10, i % 5 == 0 ? ServiceType.Express : ServiceType.Standard);
        }

        Assert.Equal(2000, f.Dispatch.QueuedCount);
        Assert.Equal(2000, f.Catalog.Count);

        bool expressPhase = true;
        for (int i = 0; i < 2000; i++)
        {
            Order order = f.Dispatch.DispatchNext().Order!;
            if (order.Service == ServiceType.Standard)
            {
                expressPhase = false;
            }
            else
            {
                Assert.True(expressPhase, "an express order was served after a standard one");
            }
        }

        Assert.Equal(0, f.Dispatch.QueuedCount);
        Assert.Equal(DispatchOutcome.QueueEmpty, f.Dispatch.DispatchNext().Outcome);
        Assert.Equal(4000, f.Dispatch.Audit.Count);   // 2000 registrations + 2000 dispatches
    }
}
