using LogisticsSystem.Abstractions;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Construye la ruta de reparto de un vehículo según su carga actual usando Dijkstra (Fase 5).
/// Aplica una heurística voraz (zona pendiente más cercana primero) con tramos mínimos exactos.
/// </summary>
public sealed class DeliveryPlanner
{
    private readonly DistributionNetwork _network;
    private readonly IRouteFinder _router;

    /// <summary>Crea un planificador de reparto.</summary>
    public DeliveryPlanner(DistributionNetwork network, IRouteFinder router)
    {
        ArgumentNullException.ThrowIfNull(network);
        ArgumentNullException.ThrowIfNull(router);
        _network = network;
        _router = router;
    }

    /// <summary>
    /// Planifica el recorrido de los pedidos a bordo (en tránsito) del vehículo.
    /// Lanza <see cref="InvalidOperationException"/> si la red no tiene almacén central.
    /// </summary>
    public DeliveryPlan Plan(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        DistributionNode depot = _network.FindCentralWarehouse()
            ?? throw new InvalidOperationException("La red no tiene un almacén central desde donde salga el vehículo.");

        int nodeCount = _network.NodeCount;
        DynamicArray<Package>?[] packagesByNode = new DynamicArray<Package>?[nodeCount];
        DynamicArray<Order>?[] ordersByNode = new DynamicArray<Order>?[nodeCount];
        DynamicArray<Package> withoutZone = new();

        foreach (Order order in vehicle.GetAssignedOrders())
        {
            if (order.Status != ShipmentStatus.Dispatched)
            {
                continue;   // pedido ya entregado o revertido: no requiere recorrido
            }

            foreach (Package package in order.GetPackages())
            {
                DistributionNode? node = _network.FindByZip(package.DestinationZip);
                if (node is null)
                {
                    withoutZone.Add(package);
                    continue;
                }

                packagesByNode[node.Index] ??= new DynamicArray<Package>();
                packagesByNode[node.Index]!.Add(package);
                ordersByNode[node.Index] ??= new DynamicArray<Order>();
                AddOrderOnce(ordersByNode[node.Index]!, order);
            }
        }

        bool[] pending = new bool[nodeCount];
        int pendingCount = 0;
        for (int i = 0; i < nodeCount; i++)
        {
            if (packagesByNode[i] is not null)
            {
                pending[i] = true;
                pendingCount++;
            }
        }

        DynamicArray<DeliveryStop> stops = new();
        DynamicArray<DeliveryStop> unreachable = new();
        DynamicArray<RouteResult> segments = new();
        int current = depot.Index;

        while (pendingCount > 0)
        {
            // Un solo Dijkstra desde el nodo actual obtiene la distancia a todas las zonas pendientes
            RouteResult distances = _router.FindShortestPath(current, current, recordTrace: false);
            int best = -1;
            double bestKm = double.PositiveInfinity;
            for (int i = 0; i < nodeCount; i++)
            {
                double km = distances.DistanceTo(i);
                if (pending[i] && km < bestKm)
                {
                    best = i;
                    bestKm = km;
                }
            }

            if (best < 0)
            {
                // Las zonas restantes son inalcanzables desde este punto
                for (int i = 0; i < nodeCount; i++)
                {
                    if (pending[i])
                    {
                        unreachable.Add(BuildStop(i, packagesByNode, ordersByNode));
                        pending[i] = false;
                    }
                }

                break;
            }

            segments.Add(_router.FindShortestPath(current, best, recordTrace: false));
            stops.Add(BuildStop(best, packagesByNode, ordersByNode));
            pending[best] = false;
            pendingCount--;
            current = best;
        }

        if (stops.Count > 0 && current != depot.Index)
        {
            RouteResult back = _router.FindShortestPath(current, depot.Index, recordTrace: false);
            if (back.Found)
            {
                segments.Add(back);
            }
        }

        return new DeliveryPlan(vehicle, depot, stops.ToArray(), segments.ToArray(), unreachable.ToArray(),
            withoutZone.ToArray());
    }

    private DeliveryStop BuildStop(int nodeIndex, DynamicArray<Package>?[] packagesByNode, DynamicArray<Order>?[] ordersByNode) =>
        new(_network.GetNode(nodeIndex), ordersByNode[nodeIndex]!.ToArray(), packagesByNode[nodeIndex]!.ToArray());

    private static void AddOrderOnce(DynamicArray<Order> orders, Order order)
    {
        for (int i = 0; i < orders.Count; i++)
        {
            if (ReferenceEquals(orders[i], order))
            {
                return;
            }
        }

        orders.Add(order);
    }
}
