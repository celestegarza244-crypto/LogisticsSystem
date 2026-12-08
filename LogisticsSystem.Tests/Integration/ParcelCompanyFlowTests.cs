namespace LogisticsSystem.Tests.Integration;

/// <summary>
/// Simulación de una paquetería genérica: la zona (C.P.) enlaza clientes, paquetes y red; la carga de cada vehículo
/// alimenta su ruta de reparto y la ubicación de cada paquete sigue el estado de su pedido.
/// </summary>
public class ParcelCompanyFlowTests
{
    private sealed class Company
    {
        public PackageCatalog Catalog { get; } = new(IndexKind.HashTable);
        public VehicleFleet Fleet { get; } = new();
        public DistributionNetwork Network { get; } = new();
        public WarehouseService Warehouse { get; }
        public DispatchService Dispatch { get; }
        public DeliveryPlanner Planner { get; }

        public Company()
        {
            Warehouse = new WarehouseService(Catalog, 10, Network);
            Dispatch = new DispatchService(Warehouse, Fleet);
            Planner = new DeliveryPlanner(Network, new DijkstraRouter(Network));
            DemoData.Seed(Warehouse, Fleet, Network);
        }
    }

    private static PackageDraft Draft(string zip, double kg = 1, ServiceType service = ServiceType.Standard) =>
        new(kg, 10, 10, 10, zip, service);

    [Fact]
    public void SeededCustomers_LiveInCoveredZones()
    {
        Company company = new();

        foreach (Customer customer in company.Warehouse.GetCustomers())
        {
            Assert.True(company.Network.HasCoverage(customer.ZipCode), customer.ZipCode);
        }

        Assert.Equal("25000 (Col. Centro)", company.Network.DescribeZip(DemoData.CentroZip));
        Assert.Equal(3, company.Network.GetDeliveryZones().Length);
        Assert.Contains("25750", company.Warehouse.DescribeCoverage());
    }

    [Fact]
    public void Order_ToAZoneWithoutCoverage_IsRejected_AndNothingIsRegistered()
    {
        Company company = new();
        Customer customer = company.Warehouse.GetCustomers()[0];

        // 25700 is a collection center, 99999 does not exist: the company does not deliver to either.
        Assert.Throws<ArgumentException>(() => company.Dispatch.SubmitOrder(customer, new[] { Draft("25700") }));
        Assert.Throws<ArgumentException>(() => company.Dispatch.SubmitOrder(customer, new[] { Draft(DemoData.CentroZip), Draft("99999") }));

        Assert.Equal(0, company.Warehouse.Buffer.Count);
        Assert.Equal(0, company.Catalog.Count);
        Assert.Equal(0, company.Dispatch.QueuedCount);
    }

    [Fact]
    public void Customer_NeedsACoveredZone()
    {
        Company company = new();

        Assert.Throws<ArgumentException>(() => company.Warehouse.RegisterCustomer("Luis", "8661000009", "Calle 5", "99999"));
        Assert.Throws<ArgumentException>(() => company.Warehouse.RegisterCustomer("Luis", "8661000009", "Calle 5"));
        Customer ok = company.Warehouse.RegisterCustomer("Luis", "8661000009", "Calle 5", DemoData.HidalgoZip);
        Assert.Equal(DemoData.HidalgoZip, ok.ZipCode);
    }

    [Fact]
    public void Network_RejectsDuplicatedOrInvalidZip_AndNewDeliveryNodeBecomesAServiceZone()
    {
        Company company = new();

        Assert.Throws<InvalidOperationException>(() => company.Network.AddNode("Otra zona", NodeType.DeliveryAddress, DemoData.CentroZip));
        Assert.Throws<ArgumentException>(() => company.Network.AddNode("Zona mala", NodeType.DeliveryAddress, "12A45"));
        Assert.False(company.Network.HasCoverage("26000"));

        DistributionNode added = company.Network.AddNode("Entrega - Col. Nueva", NodeType.DeliveryAddress, "26000");

        Assert.True(company.Network.HasCoverage("26000"));
        Assert.Same(added, company.Network.FindByZip("26000"));
        Assert.Equal("Col. Nueva", company.Network.ZoneName("26000"));
        Assert.Equal(DemoData.WarehouseZip, company.Network.FindCentralWarehouse()!.ZipCode);
    }

    [Fact]
    public void SeedOrders_LeavesSixOrdersWaiting_ExpressFirst()
    {
        Company company = new();

        DemoData.SeedOrders(company.Dispatch, company.Warehouse);

        Assert.Equal(6, company.Dispatch.QueuedCount);
        Order[] queue = company.Dispatch.GetQueueSnapshot();
        Assert.Equal(ServiceType.Express, queue[0].Service);
        Assert.Equal(ServiceType.Standard, queue[queue.Length - 1].Service);
        foreach (Package package in company.Catalog.GetAll())
        {
            Assert.Equal("Andén de despacho", package.Location);
            Assert.True(company.Network.HasCoverage(package.DestinationZip));
        }
    }

    [Fact]
    public void PackageLocation_FollowsTheStateOfItsOrder_AlsoWhenUndone()
    {
        Company company = new();
        Customer customer = company.Warehouse.GetCustomers()[0];
        company.Dispatch.AutoRelease = false;
        Order order = company.Dispatch.SubmitOrder(customer, new[] { Draft(DemoData.CentroZip, 5) });
        Package package = order.GetPackages()[0];
        Assert.Equal(WarehouseService.ReceptionLocation, package.Location);

        company.Dispatch.ReleaseAll();
        Assert.Equal("Andén de despacho", package.Location);

        company.Dispatch.DispatchNext();
        Assert.Equal("En tránsito (TRK-001)", package.Location);

        company.Dispatch.MarkDelivered(order);
        Assert.Equal("Entregado", package.Location);

        company.Dispatch.Undo();   // delivered -> dispatched
        Assert.Equal("En tránsito (TRK-001)", package.Location);

        company.Dispatch.Undo();   // dispatched -> queued
        Assert.Equal("Andén de despacho", package.Location);
    }

    [Fact]
    public void DeliveryPlan_VisitsTheZonesOfTheLoad_NearestFirst_AndReturnsToTheWarehouse()
    {
        Company company = new();
        DemoData.SeedOrders(company.Dispatch, company.Warehouse);
        for (int i = 0; i < 6; i++)
        {
            Assert.Equal(DispatchOutcome.Dispatched, company.Dispatch.DispatchNext().Outcome);
        }

        Vehicle truck = company.Fleet.FindByPlate("TRK-001")!;
        DeliveryPlan plan = company.Planner.Plan(truck);

        Assert.True(plan.HasRoute);
        Assert.Equal("N01", plan.Depot.Code);
        Assert.Equal(new[] { "N04", "N05", "N06" }, plan.Stops.Select(s => s.Node.Code).ToArray());   // Centro, Guadalupe, Hidalgo
        Assert.Equal(new[] { 4, 2, 2 }, plan.Stops.Select(s => s.Packages.Length).ToArray());
        Assert.Equal(3, plan.Stops[0].Orders.Length);
        Assert.Equal(8, plan.Stops.Sum(s => s.Packages.Length));
        Assert.Equal(4, plan.Segments.Length);   // 3 legs + return to the warehouse
        Assert.Equal(12.7 + 3.1 + 17.5 + 26.5, plan.TotalKm, 9);
        Assert.Empty(plan.UnreachableStops);
        Assert.Empty(plan.PackagesWithoutZone);

        string sheet = RouteSheetBuilder.BuildDeliverySheet(plan, new DateTime(2026, 12, 8, 9, 0, 0));
        Assert.Contains("PARADA 1", sheet);
        Assert.Contains("REGRESO", sheet);
        Assert.Contains("TRK-001", sheet);
        Assert.Contains(plan.Stops[0].Packages[0].TrackingNumber, sheet);
    }

    [Fact]
    public void DeliveryPlan_IsEmpty_WhenNothingIsOnBoard_OrEverythingWasDelivered()
    {
        Company company = new();
        Vehicle truck = company.Fleet.FindByPlate("TRK-001")!;
        Assert.False(company.Planner.Plan(truck).HasRoute);
        Assert.Contains("no tiene pedidos a bordo",
            RouteSheetBuilder.BuildDeliverySheet(company.Planner.Plan(truck), DateTime.Now));

        DemoData.SeedOrders(company.Dispatch, company.Warehouse);
        company.Dispatch.DispatchNext();
        Assert.True(company.Planner.Plan(truck).HasRoute);

        foreach (Order order in truck.GetAssignedOrders())
        {
            company.Dispatch.MarkDelivered(order);
        }

        Assert.False(company.Planner.Plan(truck).HasRoute);
    }

    [Fact]
    public void DeliveryPlan_ReportsZonesWithoutRoad_InsteadOfFailing()
    {
        DistributionNetwork network = new();
        network.AddNode("Almacén", NodeType.CentralWarehouse, "10000");   // N01
        network.AddNode("Entrega - Zona A", NodeType.DeliveryAddress, "20000");   // N02
        network.AddNode("Entrega - Zona isla", NodeType.DeliveryAddress, "30000");   // N03 (no roads)
        network.AddRoad(0, 1, 7, true);

        PackageCatalog catalog = new();
        WarehouseService warehouse = new(catalog, 10, network);
        VehicleFleet fleet = new();
        fleet.Add(new Vehicle("TRK-001", "Prueba", 100));
        DispatchService dispatch = new(warehouse, fleet);
        Customer customer = warehouse.RegisterCustomer("Eva", "8661000010", "Calle 1", "20000");
        dispatch.SubmitOrder(customer, new[] { Draft("20000", 2), Draft("30000", 3) });
        dispatch.DispatchNext();

        DeliveryPlan plan = new DeliveryPlanner(network, new DijkstraRouter(network)).Plan(fleet.FindByPlate("TRK-001")!);

        Assert.Single(plan.Stops);
        Assert.Equal("N02", plan.Stops[0].Node.Code);
        Assert.Single(plan.UnreachableStops);
        Assert.Equal("N03", plan.UnreachableStops[0].Node.Code);
        Assert.Equal(14.0, plan.TotalKm, 9);   // there and back
        Assert.Contains("SIN CAMINO", RouteSheetBuilder.BuildDeliverySheet(plan, DateTime.Now));
    }
}
