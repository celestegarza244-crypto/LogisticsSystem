using System.Text.RegularExpressions;
using LogisticsSystem.Tests.Support;

namespace LogisticsSystem.Tests.Services;

/// <summary>Recepción de pedidos, buffer y clientes (RF-01 a RF-04).</summary>
public class WarehouseServiceTests
{
    private static WarehouseService Create(int bufferCapacity = 10, IndexKind kind = IndexKind.HashTable) =>
        new(new PackageCatalog(kind), bufferCapacity);

    [Fact]
    public void RegisterCustomer_AssignsSequentialIds_AndTheyCanBeFound()
    {
        WarehouseService warehouse = Create();

        Customer first = warehouse.RegisterCustomer(" Ana ", " 866 ", " Calle 1 ");
        Customer second = warehouse.RegisterCustomer("Luis", "867", "Calle 2");

        Assert.Equal("C-001", first.Id);
        Assert.Equal("C-002", second.Id);
        Assert.Equal("Ana", first.Name);
        Assert.Same(second, warehouse.FindCustomer("C-002"));
        Assert.Null(warehouse.FindCustomer("C-999"));
        Assert.Equal(2, warehouse.GetCustomers().Length);
    }

    [Theory]
    [InlineData("", "1", "x")]
    [InlineData("Ana", "  ", "x")]
    [InlineData("Ana", "1", "")]
    [InlineData(null, "1", "x")]
    public void RegisterCustomer_RejectsMissingData(string? name, string phone, string address)
    {
        WarehouseService warehouse = Create();

        Assert.Throws<ArgumentException>(() => warehouse.RegisterCustomer(name!, phone, address));
        Assert.Empty(warehouse.GetCustomers());
    }

    [Fact]
    public void CreateOrder_StoresTheOrderInTheBuffer_AndIndexesItsPackages()
    {
        WarehouseService warehouse = Create();
        Customer customer = warehouse.RegisterCustomer("Ana", "1", "x");

        Order order = warehouse.CreateOrder(customer, new[]
        {
            TestData.Draft(2), TestData.Draft(3, ServiceType.Express)
        });

        Assert.Equal("ORD-0001", order.Id);
        Assert.Equal(1, warehouse.Buffer.Count);
        Assert.Equal(2, warehouse.Catalog.Count);
        Assert.Equal(ServiceType.Express, order.Service);
        foreach (Package package in order.GetPackages())
        {
            Assert.Matches(new Regex(@"^MX\d{10}$"), package.TrackingNumber);
            Assert.Same(package, warehouse.Catalog.Find(package.TrackingNumber));
            Assert.Equal(order.Id, package.OrderId);
        }
    }

    [Fact]
    public void CreateOrder_WhenTheBufferIsFull_ThrowsAndRegistersNothing()
    {
        WarehouseService warehouse = Create(bufferCapacity: 2);
        Customer customer = warehouse.RegisterCustomer("Ana", "1", "x");
        warehouse.CreateOrder(customer, new[] { TestData.Draft() });
        warehouse.CreateOrder(customer, new[] { TestData.Draft() });

        Assert.Throws<StructureFullException>(() => warehouse.CreateOrder(customer, new[] { TestData.Draft(), TestData.Draft() }));

        Assert.Equal(2, warehouse.Buffer.Count);
        Assert.Equal(2, warehouse.Catalog.Count);   // the rejected order left no packages in the catalog
        warehouse.Buffer.Dequeue();
        Order next = warehouse.CreateOrder(customer, new[] { TestData.Draft() });
        Assert.Equal("ORD-0003", next.Id);          // the failed attempt did not consume an order number
    }

    [Fact]
    public void CreateOrder_WithOneInvalidPackage_RegistersNoneOfThem()
    {
        WarehouseService warehouse = Create();
        Customer customer = warehouse.RegisterCustomer("Ana", "1", "x");

        Assert.Throws<ArgumentException>(() =>
            warehouse.CreateOrder(customer, new[] { TestData.Draft(), TestData.Draft(zip: "12") }));

        Assert.Equal(0, warehouse.Buffer.Count);
        Assert.Equal(0, warehouse.Catalog.Count);
    }

    [Fact]
    public void CreateOrder_RejectsNullAndEmptyArguments()
    {
        WarehouseService warehouse = Create();
        Customer customer = warehouse.RegisterCustomer("Ana", "1", "x");

        Assert.Throws<ArgumentNullException>(() => warehouse.CreateOrder(null!, new[] { TestData.Draft() }));
        Assert.Throws<ArgumentNullException>(() => warehouse.CreateOrder(customer, null!));
        Assert.Throws<ArgumentException>(() => warehouse.CreateOrder(customer, Array.Empty<PackageDraft>()));
    }

    [Fact]
    public void ConfigureBuffer_IsRefusedWhileOrdersAreWaiting()
    {
        WarehouseService warehouse = Create();
        Customer customer = warehouse.RegisterCustomer("Ana", "1", "x");
        warehouse.CreateOrder(customer, new[] { TestData.Draft() });

        bool changed = warehouse.ConfigureBuffer(dynamicMode: true, capacity: 5);

        Assert.False(changed);
        Assert.Equal("Estático", warehouse.Buffer.Kind);
        Assert.Equal(1, warehouse.Buffer.Count);   // no order was lost
    }

    [Fact]
    public void ConfigureBuffer_SwitchesKindWhenEmpty_AndClampsTheCapacity()
    {
        WarehouseService warehouse = Create();

        Assert.True(warehouse.ConfigureBuffer(dynamicMode: true, capacity: 0));
        Assert.Equal("Dinámico", warehouse.Buffer.Kind);
        Assert.Equal(1, warehouse.Buffer.Capacity);

        Assert.True(warehouse.ConfigureBuffer(dynamicMode: false, capacity: 7));
        Assert.Equal("Estático", warehouse.Buffer.Kind);
        Assert.Equal(7, warehouse.Buffer.Capacity);
    }

    [Fact]
    public void DynamicBuffer_AbsorbsMoreOrdersThanItsInitialCapacity()
    {
        WarehouseService warehouse = Create();
        warehouse.ConfigureBuffer(dynamicMode: true, capacity: 2);
        Customer customer = warehouse.RegisterCustomer("Ana", "1", "x");

        for (int i = 0; i < 50; i++)
        {
            warehouse.CreateOrder(customer, new[] { TestData.Draft() });
        }

        Assert.Equal(50, warehouse.Buffer.Count);
        Assert.Equal(50, warehouse.GetInventory().Length);
    }

    [Fact]
    public void GenerateTrackingNumber_HasTheMxPlusTenDigitsFormat()
    {
        WarehouseService warehouse = Create();

        for (int i = 0; i < 100; i++)
        {
            Assert.Matches(new Regex(@"^MX\d{10}$"), warehouse.GenerateTrackingNumber());
        }
    }
}

/// <summary>Catálogo indexado por guía, con cambio de estructura en tiempo de ejecución (RF-11, RF-12).</summary>
public class PackageCatalogTests
{
    [Theory]
    [InlineData(IndexKind.BinarySearchTree)]
    [InlineData(IndexKind.HashTable)]
    public void RegisterFindRemove_WorkWithBothStructures(IndexKind kind)
    {
        PackageCatalog catalog = new(kind);
        Package package = TestData.MakePackage("MX100");

        catalog.Register(package);

        Assert.Same(package, catalog.Find("MX100"));
        Assert.Same(package, catalog.Find("  MX100  "));   // the guide is trimmed
        Assert.True(catalog.Contains("MX100"));
        Assert.True(catalog.Remove(" MX100 "));
        Assert.False(catalog.Contains("MX100"));
        Assert.False(catalog.Remove("MX100"));
    }

    [Theory]
    [InlineData(IndexKind.BinarySearchTree)]
    [InlineData(IndexKind.HashTable)]
    public void Register_DuplicateGuide_Throws(IndexKind kind)
    {
        PackageCatalog catalog = new(kind);
        catalog.Register(TestData.MakePackage("MX100"));

        Assert.Throws<DuplicateKeyException>(() => catalog.Register(TestData.MakePackage("MX100")));
        Assert.Throws<ArgumentNullException>(() => catalog.Register(null!));
        Assert.Equal(1, catalog.Count);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void BlankGuides_AreNotFoundAndNotRemoved(string? guide)
    {
        PackageCatalog catalog = new();
        catalog.Register(TestData.MakePackage("MX100"));

        Assert.Null(catalog.Find(guide!));
        Assert.False(catalog.Contains(guide!));
        Assert.False(catalog.Remove(guide!));
        Assert.Equal(1, catalog.Count);
    }

    [Fact]
    public void UpdateLocation_ChangesIt_AndBlankMeansUnassigned()
    {
        PackageCatalog catalog = new();
        Package package = TestData.MakePackage("MX100");
        catalog.Register(package);

        Assert.True(catalog.UpdateLocation("MX100", " A-01-03 "));
        Assert.Equal("A-01-03", package.Location);
        Assert.True(catalog.UpdateLocation("MX100", "  "));
        Assert.Equal("Sin asignar", package.Location);
        Assert.False(catalog.UpdateLocation("NOPE", "A-01"));
    }

    [Fact]
    public void SwitchTo_KeepsEveryPackage_AndResetsTheCounter()
    {
        PackageCatalog catalog = new(IndexKind.HashTable);
        for (int i = 0; i < 300; i++)
        {
            catalog.Register(TestData.MakePackage("MX" + (1_000_000_000L + i)));
        }

        catalog.SwitchTo(IndexKind.BinarySearchTree);

        Assert.Equal(IndexKind.BinarySearchTree, catalog.Kind);
        Assert.Equal(300, catalog.Count);
        Assert.Equal(0, catalog.Comparisons);
        Assert.True(catalog.Contains("MX1000000150"));
        string[] guides = catalog.GetAll().Select(p => p.TrackingNumber).ToArray();
        Assert.Equal(guides.OrderBy(g => g, StringComparer.Ordinal).ToArray(), guides);   // the BST returns them sorted

        catalog.SwitchTo(IndexKind.HashTable);
        Assert.Equal(300, catalog.Count);
        Assert.True(catalog.Contains("MX1000000299"));
    }

    [Fact]
    public void DescribeStructure_MentionsTheDataOfEachStructure()
    {
        PackageCatalog tree = new(IndexKind.BinarySearchTree);
        PackageCatalog table = new(IndexKind.HashTable);

        Assert.Contains("altura", tree.DescribeStructure());
        Assert.Contains("cubetas", table.DescribeStructure());
        Assert.Contains("hash", table.IndexName, StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>Pila de auditoría (RF-08, RF-10).</summary>
public class AuditLogTests
{
    private static AuditEntry Record(AuditLog log, string description, OperationType type = OperationType.StatusChange) =>
        log.Record(type, TestData.MakeOrder("ORD-1", 1), ShipmentStatus.Received, null, description);

    [Fact]
    public void EmptyLog_CannotBePoppedOrPeeked()
    {
        AuditLog log = new();

        Assert.True(log.IsEmpty);
        Assert.Throws<EmptyStructureException>(() => log.Pop());
        Assert.Throws<EmptyStructureException>(() => log.Peek());
    }

    [Fact]
    public void Entries_GetSequentialIds_AndComeOutNewestFirst()
    {
        AuditLog log = new();

        AuditEntry first = Record(log, "uno");
        AuditEntry second = Record(log, "dos");
        AuditEntry third = Record(log, "tres");

        Assert.Equal(new[] { 1, 2, 3 }, new[] { first.Id, second.Id, third.Id });
        Assert.Equal(new[] { "tres", "dos", "uno" }, log.GetHistoryNewestFirst().Select(e => e.Description).ToArray());
        Assert.Same(third, log.Peek());
        Assert.Same(third, log.Pop());
        Assert.Same(second, log.Pop());
        Assert.Equal(1, log.Count);
    }

    [Fact]
    public void IdsKeepGrowing_EvenAfterPops()
    {
        AuditLog log = new();
        Record(log, "uno");
        log.Pop();

        AuditEntry next = Record(log, "dos");

        Assert.Equal(2, next.Id);
    }
}

/// <summary>Despacho priorizado, carga de vehículos y reversión de operaciones (RF-05 a RF-10).</summary>
public class DispatchServiceTests
{
    [Fact]
    public void Constructor_RejectsNullDependencies()
    {
        WarehouseService warehouse = new(new PackageCatalog());

        Assert.Throws<ArgumentNullException>(() => new DispatchService(null!, new VehicleFleet()));
        Assert.Throws<ArgumentNullException>(() => new DispatchService(warehouse, null!));
    }

    [Fact]
    public void DispatchNext_ServesExpressFirst_ThenArrivalOrder()
    {
        DispatchFixture f = new();
        Order standardA = f.Submit(10);
        Order standardB = f.Submit(10);
        Order express = f.Submit(10, ServiceType.Express);

        string[] order =
        {
            f.Dispatch.DispatchNext().Order!.Id,
            f.Dispatch.DispatchNext().Order!.Id,
            f.Dispatch.DispatchNext().Order!.Id
        };

        Assert.Equal(new[] { express.Id, standardA.Id, standardB.Id }, order);
    }

    [Fact]
    public void QueueSnapshot_ShowsTheDispatchOrder_WithoutAlteringTheQueue()
    {
        DispatchFixture f = new();
        Order standard = f.Submit(10);
        Order express = f.Submit(10, ServiceType.Express);

        Order[] snapshot = f.Dispatch.GetQueueSnapshot();

        Assert.Same(express, snapshot[0]);
        Assert.Same(standard, snapshot[1]);
        Assert.Equal(2, f.Dispatch.QueuedCount);
    }

    [Fact]
    public void DispatchNext_OnAnEmptyQueue_ReportsItWithoutThrowing()
    {
        DispatchFixture f = new();

        DispatchResult result = f.Dispatch.DispatchNext();

        Assert.Equal(DispatchOutcome.QueueEmpty, result.Outcome);
        Assert.Null(result.Order);
        Assert.Null(result.Vehicle);
    }

    [Fact]
    public void DispatchNext_AssignsTheOrderToAVehicle_AndMarksItDispatched()
    {
        DispatchFixture f = new();
        Order order = f.Submit(25);

        DispatchResult result = f.Dispatch.DispatchNext();

        Assert.Equal(DispatchOutcome.Dispatched, result.Outcome);
        Assert.Same(order, result.Order);
        Assert.Equal(ShipmentStatus.Dispatched, order.Status);
        Assert.Equal(25, result.Vehicle!.CurrentLoadKg);
        Assert.Equal(0, f.Dispatch.QueuedCount);
    }

    [Fact]
    public void DispatchNext_WhenNoVehicleFits_KeepsTheOrderAtTheHeadOfTheQueue()
    {
        DispatchFixture f = new(vehicleCapacities: new[] { 50.0 });
        Order heavy = f.Submit(80);

        DispatchResult first = f.Dispatch.DispatchNext();
        DispatchResult second = f.Dispatch.DispatchNext();

        Assert.Equal(DispatchOutcome.NoVehicleAvailable, first.Outcome);
        Assert.Equal(DispatchOutcome.NoVehicleAvailable, second.Outcome);
        Assert.Same(heavy, first.Order);
        Assert.Null(first.Vehicle);
        Assert.Equal(ShipmentStatus.Queued, heavy.Status);
        Assert.Equal(1, f.Dispatch.QueuedCount);
    }

    [Fact]
    public void DispatchNext_WithAFleetWithoutVehicles_ReportsNoVehicle()
    {
        DispatchFixture f = new(vehicleCapacities: Array.Empty<double>());
        f.Submit(1);

        Assert.Equal(DispatchOutcome.NoVehicleAvailable, f.Dispatch.DispatchNext().Outcome);
    }

    [Fact]
    public void DispatchNext_UsesBestFit_KeepingTheLargeVehicleFree()
    {
        DispatchFixture f = new(vehicleCapacities: new[] { 3000.0, 400.0 });
        f.Submit(100);

        DispatchResult result = f.Dispatch.DispatchNext();

        Assert.Equal("TRK-002", result.Vehicle!.Plate);
    }

    [Fact]
    public void Capacity_IsFreedWhenTheOrderIsDelivered()
    {
        DispatchFixture f = new(vehicleCapacities: new[] { 100.0 });
        Order first = f.Submit(60);
        Order second = f.Submit(60);

        Assert.Equal(DispatchOutcome.Dispatched, f.Dispatch.DispatchNext().Outcome);
        Assert.Equal(DispatchOutcome.NoVehicleAvailable, f.Dispatch.DispatchNext().Outcome);

        f.Dispatch.MarkDelivered(first);

        DispatchResult result = f.Dispatch.DispatchNext();
        Assert.Equal(DispatchOutcome.Dispatched, result.Outcome);
        Assert.Same(second, result.Order);
    }

    [Fact]
    public void AutoReleaseOff_KeepsOrdersInTheBufferUntilReleased_InArrivalOrder()
    {
        DispatchFixture f = new(autoRelease: false);
        Order first = f.Submit(5);
        Order second = f.Submit(5, ServiceType.Express);

        Assert.Equal(0, f.Dispatch.QueuedCount);
        Assert.Equal(2, f.Warehouse.Buffer.Count);
        Assert.Equal(ShipmentStatus.Received, first.Status);

        int released = f.Dispatch.ReleaseAll();

        Assert.Equal(2, released);
        Assert.Equal(0, f.Warehouse.Buffer.Count);
        Assert.Equal(ShipmentStatus.Queued, second.Status);
        Assert.Same(second, f.Dispatch.GetQueueSnapshot()[0]);   // express still goes first
    }

    [Fact]
    public void ReleaseAll_WithAnEmptyBuffer_ReturnsZero()
    {
        DispatchFixture f = new(autoRelease: false);

        Assert.Equal(0, f.Dispatch.ReleaseAll());
    }

    [Fact]
    public void SubmitOrder_RejectsNullArguments_AndBufferOverflow()
    {
        DispatchFixture f = new(bufferCapacity: 1, autoRelease: false);
        f.Submit();

        Assert.Throws<ArgumentNullException>(() => f.Dispatch.SubmitOrder(null!, new[] { TestData.Draft() }));
        Assert.Throws<ArgumentNullException>(() => f.Dispatch.SubmitOrder(f.Customer, null!));
        Assert.Throws<StructureFullException>(() => f.Submit());
        Assert.Equal(1, f.Dispatch.Audit.Count);   // the rejected order left no audit entry
    }

    // ---------------------------------------------------------------- cancel / deliver

    [Fact]
    public void Cancel_OfAQueuedOrder_RemovesItFromTheQueue()
    {
        DispatchFixture f = new();
        Order order = f.Submit();

        f.Dispatch.Cancel(order);

        Assert.Equal(ShipmentStatus.Cancelled, order.Status);
        Assert.Equal(0, f.Dispatch.QueuedCount);
        Assert.Equal(OperationType.Cancellation, f.Dispatch.Audit.Peek().Type);
        Assert.Equal(DispatchOutcome.QueueEmpty, f.Dispatch.DispatchNext().Outcome);
    }

    [Fact]
    public void Cancel_OfAnOrderStillInTheBuffer_RemovesItFromTheBuffer()
    {
        DispatchFixture f = new(autoRelease: false);
        Order order = f.Submit();

        f.Dispatch.Cancel(order);

        Assert.Equal(0, f.Warehouse.Buffer.Count);
        Assert.Equal(ShipmentStatus.Cancelled, order.Status);
    }

    [Fact]
    public void Cancel_IsRefusedForDispatchedOrCancelledOrders_AndNull()
    {
        DispatchFixture f = new();
        Order dispatched = f.Submit();
        f.Dispatch.DispatchNext();
        Order cancelled = f.Submit();
        f.Dispatch.Cancel(cancelled);

        Assert.Throws<InvalidOperationException>(() => f.Dispatch.Cancel(dispatched));
        Assert.Throws<InvalidOperationException>(() => f.Dispatch.Cancel(cancelled));
        Assert.Throws<ArgumentNullException>(() => f.Dispatch.Cancel(null!));
        Assert.Equal(ShipmentStatus.Dispatched, dispatched.Status);
    }

    [Fact]
    public void MarkDelivered_RequiresADispatchedOrder()
    {
        DispatchFixture f = new();
        Order order = f.Submit();

        Assert.Throws<InvalidOperationException>(() => f.Dispatch.MarkDelivered(order));
        Assert.Throws<ArgumentNullException>(() => f.Dispatch.MarkDelivered(null!));

        f.Dispatch.DispatchNext();
        f.Dispatch.MarkDelivered(order);
        Assert.Equal(ShipmentStatus.Delivered, order.Status);
        Assert.Throws<InvalidOperationException>(() => f.Dispatch.MarkDelivered(order));   // twice
    }

    // ---------------------------------------------------------------- undo

    [Fact]
    public void Undo_OnAnEmptyAuditStack_ThrowsEmptyStructureException()
    {
        DispatchFixture f = new();

        Assert.Throws<EmptyStructureException>(() => f.Dispatch.Undo());
    }

    [Theory]
    [InlineData(IndexKind.BinarySearchTree)]
    [InlineData(IndexKind.HashTable)]
    public void Undo_OfARegistration_RemovesTheOrderAndItsPackages(IndexKind kind)
    {
        DispatchFixture f = new(indexKind: kind);
        Order order = f.Submit();
        Assert.Equal(1, f.Catalog.Count);

        AuditEntry undone = f.Dispatch.Undo();

        Assert.Equal(OperationType.OrderRegistered, undone.Type);
        Assert.Equal(ShipmentStatus.Cancelled, order.Status);
        Assert.Equal(0, f.Dispatch.QueuedCount);
        Assert.Equal(0, f.Catalog.Count);
        Assert.True(f.Dispatch.Audit.IsEmpty);
    }

    [Fact]
    public void Undo_OfARegistration_WhileTheOrderIsStillInTheBuffer()
    {
        DispatchFixture f = new(autoRelease: false);
        f.Submit();

        f.Dispatch.Undo();

        Assert.Equal(0, f.Warehouse.Buffer.Count);
        Assert.Equal(0, f.Catalog.Count);
    }

    [Fact]
    public void Undo_OfADispatch_ReturnsTheOrderToTheQueueAndUnloadsTheVehicle()
    {
        DispatchFixture f = new();
        Order order = f.Submit(30);
        DispatchResult dispatch = f.Dispatch.DispatchNext();

        AuditEntry undone = f.Dispatch.Undo();

        Assert.Equal(OperationType.Dispatch, undone.Type);
        Assert.Equal(ShipmentStatus.Queued, order.Status);
        Assert.Equal(1, f.Dispatch.QueuedCount);
        Assert.Equal(0, dispatch.Vehicle!.AssignedOrderCount);
        Assert.Equal(0, dispatch.Vehicle.CurrentLoadKg);
    }

    [Fact]
    public void Undo_OfADelivery_PutsTheOrderBackOnTheRoad()
    {
        DispatchFixture f = new();
        Order order = f.Submit(30);
        DispatchResult dispatch = f.Dispatch.DispatchNext();
        f.Dispatch.MarkDelivered(order);
        Assert.Equal(0, dispatch.Vehicle!.CurrentLoadKg);

        f.Dispatch.Undo();

        Assert.Equal(ShipmentStatus.Dispatched, order.Status);
        Assert.Equal(30, dispatch.Vehicle.CurrentLoadKg);
    }

    [Fact]
    public void Undo_OfACancellation_RestoresTheOrderWhereItWas()
    {
        DispatchFixture queued = new();
        Order inQueue = queued.Submit();
        queued.Dispatch.Cancel(inQueue);
        queued.Dispatch.Undo();
        Assert.Equal(ShipmentStatus.Queued, inQueue.Status);
        Assert.Equal(1, queued.Dispatch.QueuedCount);

        DispatchFixture buffered = new(autoRelease: false);
        Order inBuffer = buffered.Submit();
        buffered.Dispatch.Cancel(inBuffer);
        buffered.Dispatch.Undo();
        Assert.Equal(ShipmentStatus.Received, inBuffer.Status);
        Assert.Equal(1, buffered.Warehouse.Buffer.Count);
    }

    [Fact]
    public void Undo_OfAReleaseToTheQueue_ReturnsTheOrderToTheBuffer()
    {
        DispatchFixture f = new(autoRelease: false);
        Order order = f.Submit();
        f.Dispatch.ReleaseAll();

        AuditEntry undone = f.Dispatch.Undo();

        Assert.Equal(OperationType.StatusChange, undone.Type);
        Assert.Equal(ShipmentStatus.Received, order.Status);
        Assert.Equal(1, f.Warehouse.Buffer.Count);
        Assert.Equal(0, f.Dispatch.QueuedCount);
    }

    [Fact]
    public void Undo_ThatCannotBeApplied_LeavesTheEntryInTheStack()
    {
        DispatchFixture f = new();
        Order order = f.Submit();
        order.SetStatus(ShipmentStatus.Dispatched);   // an outside change makes the registration impossible to revert

        Assert.Throws<InvalidOperationException>(() => f.Dispatch.Undo());

        Assert.Equal(1, f.Dispatch.Audit.Count);
        Assert.Equal(OperationType.OrderRegistered, f.Dispatch.Audit.Peek().Type);
    }

    [Fact]
    public void UndoingEverything_LeavesTheSystemAsItStarted()
    {
        DispatchFixture f = new(vehicleCapacities: new[] { 500.0 });
        Order a = f.Submit(10);
        Order b = f.Submit(20, ServiceType.Express);
        Order c = f.Submit(30);
        f.Dispatch.DispatchNext();   // b (express)
        f.Dispatch.DispatchNext();   // a
        f.Dispatch.MarkDelivered(b);
        f.Dispatch.Cancel(c);
        int operations = f.Dispatch.Audit.Count;
        Assert.Equal(7, operations);   // 3 registrations + 2 dispatches + 1 delivery + 1 cancellation

        for (int i = 0; i < operations; i++)
        {
            f.Dispatch.Undo();
        }

        Assert.True(f.Dispatch.Audit.IsEmpty);
        Assert.Equal(0, f.Dispatch.QueuedCount);
        Assert.Equal(0, f.Catalog.Count);
        Assert.Equal(0, f.Fleet.ToArray()[0].AssignedOrderCount);
        Assert.Equal(0, f.Fleet.ToArray()[0].CurrentLoadKg);
        Assert.Throws<EmptyStructureException>(() => f.Dispatch.Undo());
    }

    // ---------------------------------------------------------------- dependency inversion

    [Fact]
    public void ThePriorityQueue_CanBeInjected()
    {
        SpyQueue spy = new();
        DispatchFixture f = new(queue: spy);

        f.Submit();
        f.Dispatch.DispatchNext();
        f.Dispatch.Undo();

        Assert.Equal(2, spy.EnqueueCalls);   // the submission and the revert of the dispatch
        Assert.Equal(1, spy.DequeueCalls);
        Assert.Equal(1, spy.Count);
        Assert.Equal(1, f.Dispatch.QueuedCount);
    }

    [Fact]
    public void History_ShowsTheNewestOperationFirst()
    {
        DispatchFixture f = new();
        f.Submit();
        f.Dispatch.DispatchNext();

        AuditEntry[] history = f.Dispatch.Audit.GetHistoryNewestFirst();

        Assert.Equal(OperationType.Dispatch, history[0].Type);
        Assert.Equal(OperationType.OrderRegistered, history[1].Type);
    }

    [Fact]
    public void SubmitOrder_WhenEnforceFleetCapacityEnabled_RejectsOrdersAboveLargestVehicle()
    {
        DispatchFixture f = new(vehicleCapacities: new[] { 100.0, 400.0 });
        f.Dispatch.EnforceFleetCapacityOnSubmit = true;

        // Excede el peso máximo (400 kg)
        Assert.Throws<InvalidOperationException>(() =>
            f.Dispatch.SubmitOrder(f.Customer, new[] { TestData.Draft(450.0) }));

        // Excede el volumen máximo (400 / 250 = 1.6 m³)
        PackageDraft hugeBox = new(20.0, 200, 150, 100, "25000", ServiceType.Standard); // 3.0 m³
        Assert.Throws<InvalidOperationException>(() =>
            f.Dispatch.SubmitOrder(f.Customer, new[] { hugeBox }));

        // Un pedido dentro del límite sí se acepta
        Order ok = f.Dispatch.SubmitOrder(f.Customer, new[] { TestData.Draft(250.0) });
        Assert.Equal(250.0, ok.TotalWeightKg);
        Assert.Equal(1.6, f.Fleet.MaxCapacityM3, 2);
    }
}
