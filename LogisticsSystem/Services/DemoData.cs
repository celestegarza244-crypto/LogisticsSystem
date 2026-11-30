using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>Fictitious data used to try the application quickly (no real personal data).</summary>
public static class DemoData
{
    /// <summary>Loads demo customers, vehicles and a small logistics network.</summary>
    public static void Seed(WarehouseService warehouse, VehicleFleet fleet, DistributionNetwork network)
    {
        warehouse.RegisterCustomer("Ana Lopez", "8661000001", "Calle Hidalgo 101, Frontera");
        warehouse.RegisterCustomer("Carlos Ruiz", "8661000002", "Av. Juarez 450, Monclova");
        warehouse.RegisterCustomer("Maria Torres", "8661000003", "Blvd. Harold R. Pape 12, Monclova");

        fleet.Add(new Vehicle("TRK-001", "Camioneta pickup", 400));
        fleet.Add(new Vehicle("TRK-002", "Camioneta de carga", 900));
        fleet.Add(new Vehicle("TRK-003", "Camión de caja", 3000));

        DistributionNode warehouseNode = network.AddNode("Almacén Central Frontera", NodeType.CentralWarehouse);
        DistributionNode monclova = network.AddNode("Centro de Acopio Monclova", NodeType.CollectionCenter);
        DistributionNode castanos = network.AddNode("Centro de Acopio Castaños", NodeType.CollectionCenter);
        DistributionNode centro = network.AddNode("Entrega - Col. Centro", NodeType.DeliveryAddress);
        DistributionNode guadalupe = network.AddNode("Entrega - Col. Guadalupe", NodeType.DeliveryAddress);
        DistributionNode hidalgo = network.AddNode("Entrega - Col. Hidalgo", NodeType.DeliveryAddress);

        network.AddRoad(warehouseNode.Index, monclova.Index, 8.5, true);
        network.AddRoad(warehouseNode.Index, castanos.Index, 21.0, true);
        network.AddRoad(monclova.Index, centro.Index, 4.2, true);
        network.AddRoad(monclova.Index, guadalupe.Index, 6.8, true);
        network.AddRoad(castanos.Index, hidalgo.Index, 5.5, true);
        network.AddRoad(centro.Index, guadalupe.Index, 3.1, true);

        // Atajos que NO son la mejor ruta: sirven para ver que Dijkstra compara alternativas (Fase 5).
        network.AddRoad(warehouseNode.Index, centro.Index, 14.0, true);   // directo 14.0 km, pero via Monclova son 12.7 km
        network.AddRoad(castanos.Index, guadalupe.Index, 12.0, true);
    }
}
