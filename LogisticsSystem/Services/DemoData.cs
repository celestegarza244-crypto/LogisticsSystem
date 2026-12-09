using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Fictitious data of a generic parcel company (no real personal data, no specific kind of content): customers,
/// vehicles, a distribution network whose delivery nodes are service zones identified by ZIP code, and sample orders.
/// Everything is related: the ZIP code of a customer, of a package and of a delivery node are the same key.
/// </summary>
public static class DemoData
{
    /// <summary>ZIP code of the central warehouse (Frontera).</summary>
    public const string WarehouseZip = "25600";

    /// <summary>ZIP code of the collection center of Monclova.</summary>
    public const string MonclovaCenterZip = "25700";

    /// <summary>ZIP code of the collection center of Castaños.</summary>
    public const string CastanosCenterZip = "25870";

    /// <summary>Service zone "Col. Centro".</summary>
    public const string CentroZip = "25000";

    /// <summary>Service zone "Col. Guadalupe".</summary>
    public const string GuadalupeZip = "25750";

    /// <summary>Service zone "Col. Hidalgo".</summary>
    public const string HidalgoZip = "25871";

    /// <summary>Loads demo customers, vehicles and a small logistics network.</summary>
    public static void Seed(WarehouseService warehouse, VehicleFleet fleet, DistributionNetwork network)
    {
        fleet.Add(new Vehicle("TRK-001", "Camioneta pickup", 400, 1.8));
        fleet.Add(new Vehicle("TRK-002", "Camioneta de carga", 900, 4.5));
        fleet.Add(new Vehicle("TRK-003", "Camión de caja", 3000, 14.0));

        DistributionNode warehouseNode = network.AddNode("Almacén Central Frontera", NodeType.CentralWarehouse, WarehouseZip);
        DistributionNode monclova = network.AddNode("Centro de Acopio Monclova", NodeType.CollectionCenter, MonclovaCenterZip);
        DistributionNode castanos = network.AddNode("Centro de Acopio Castaños", NodeType.CollectionCenter, CastanosCenterZip);
        DistributionNode centro = network.AddNode("Entrega - Col. Centro", NodeType.DeliveryAddress, CentroZip);
        DistributionNode guadalupe = network.AddNode("Entrega - Col. Guadalupe", NodeType.DeliveryAddress, GuadalupeZip);
        DistributionNode hidalgo = network.AddNode("Entrega - Col. Hidalgo", NodeType.DeliveryAddress, HidalgoZip);

        network.AddRoad(warehouseNode.Index, monclova.Index, 8.5, true);
        network.AddRoad(warehouseNode.Index, castanos.Index, 21.0, true);
        network.AddRoad(monclova.Index, centro.Index, 4.2, true);
        network.AddRoad(monclova.Index, guadalupe.Index, 6.8, true);
        network.AddRoad(castanos.Index, hidalgo.Index, 5.5, true);
        network.AddRoad(centro.Index, guadalupe.Index, 3.1, true);

        // Atajos que NO son la mejor ruta: sirven para ver que Dijkstra compara alternativas (Fase 5).
        network.AddRoad(warehouseNode.Index, centro.Index, 14.0, true);   // directo 14.0 km, pero via Monclova son 12.7 km
        network.AddRoad(castanos.Index, guadalupe.Index, 12.0, true);

        // The customers are registered after the network because the warehouse checks that their ZIP code is covered.
        // Every customer lives in one of the delivery zones (same ZIP code as the delivery node).
        warehouse.RegisterCustomer("Ana Lopez", "8661000001", "Calle Hidalgo 101, Col. Centro", CentroZip);
        warehouse.RegisterCustomer("Carlos Ruiz", "8661000002", "Av. Juarez 450, Col. Guadalupe", GuadalupeZip);
        warehouse.RegisterCustomer("Maria Torres", "8661000003", "Calle Morelos 12, Col. Hidalgo", HidalgoZip);
    }

    /// <summary>
    /// Registers a few sample orders of the seeded customers (some of them express and one sent to a zone
    /// different from the customer's own) so the whole flow can be tried right away: they wait in the priority
    /// queue, are dispatched to vehicles and then routed from the warehouse to their zones.
    /// Does nothing when the customers of <see cref="Seed"/> are not registered.
    /// </summary>
    public static void SeedOrders(DispatchService dispatch, WarehouseService warehouse)
    {
        ArgumentNullException.ThrowIfNull(dispatch);
        ArgumentNullException.ThrowIfNull(warehouse);
        Customer[] customers = warehouse.GetCustomers();
        if (customers.Length < 3)
        {
            return;
        }

        Customer ana = customers[0];
        Customer carlos = customers[1];
        Customer maria = customers[2];

        dispatch.SubmitOrder(ana, new[]
        {
            Draft(3.5, 30, 20, 15, CentroZip, ServiceType.Standard),
            Draft(1.2, 25, 18, 5, CentroZip, ServiceType.Express)
        });
        dispatch.SubmitOrder(carlos, new[]
        {
            Draft(12, 50, 40, 30, GuadalupeZip, ServiceType.Standard)
        });
        dispatch.SubmitOrder(maria, new[]
        {
            Draft(8, 40, 30, 25, HidalgoZip, ServiceType.Standard),
            Draft(2, 25, 20, 10, CentroZip, ServiceType.Standard)   // a gift sent to another zone
        });
        dispatch.SubmitOrder(ana, new[]
        {
            Draft(25, 60, 45, 40, GuadalupeZip, ServiceType.Express)
        });
        dispatch.SubmitOrder(carlos, new[]
        {
            Draft(40, 70, 50, 50, HidalgoZip, ServiceType.Standard)
        });
        dispatch.SubmitOrder(maria, new[]
        {
            Draft(0.8, 20, 15, 5, CentroZip, ServiceType.Express)
        });
    }

    /// <summary>
    /// Random package for the warehouse stock: it always goes to a delivery zone of the network, and its size
    /// grows with its weight (a heavy package is not a flat envelope).
    /// </summary>
    public static PackageDraft RandomDraft(Random random, DistributionNode[] zones)
    {
        ArgumentNullException.ThrowIfNull(random);
        ArgumentNullException.ThrowIfNull(zones);
        if (zones.Length == 0)
        {
            throw new InvalidOperationException("La red no tiene zonas de entrega con C.P. Agrega nodos de entrega en la pestaña 4.");
        }

        double weight = Math.Round(0.3 + Math.Pow(random.NextDouble(), 2) * 29.7, 1);   // mostly small, some heavy
        double side = Math.Round(15 + Math.Cbrt(weight) * 12);
        double length = side + random.Next(0, 15);
        double height = Math.Max(8, Math.Round(side * 0.6));
        string zip = zones[random.Next(zones.Length)].ZipCode;
        ServiceType service = random.Next(4) == 0 ? ServiceType.Express : ServiceType.Standard;
        return new PackageDraft(weight, length, side, height, zip, service);
    }

    /// <summary>Shelf code of a package in the warehouse: one aisle per zone (A, B, C...), then row and level.</summary>
    public static string ShelfFor(Random random, DistributionNode[] zones, string zip)
    {
        ArgumentNullException.ThrowIfNull(random);
        ArgumentNullException.ThrowIfNull(zones);
        int aisle = 0;
        for (int i = 0; i < zones.Length; i++)
        {
            if (zones[i].ZipCode == zip)
            {
                aisle = i;
                break;
            }
        }

        char letter = (char)('A' + aisle % 26);
        return $"{letter}-{random.Next(1, 21):00}-{random.Next(1, 5):00}";
    }

    private static PackageDraft Draft(double weightKg, double lengthCm, double widthCm, double heightCm, string zip, ServiceType service) =>
        new(weightKg, lengthCm, widthCm, heightCm, zip, service);
}
