using LogisticsSystem.Abstractions;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Builds the delivery route of a vehicle from what it really carries (Phase 3 load) over the logistics network
/// (Phase 2 graph) using the shortest paths of Phase 5. Greedy nearest-zone-first order: from the current node it
/// always drives to the closest pending zone. It is a heuristic (the optimal tour is NP-hard), but every leg is an
/// exact Dijkstra shortest path.
/// </summary>
public sealed class DeliveryPlanner
{
    private readonly DistributionNetwork _network;
    private readonly IRouteFinder _router;

    /// <summary>Creates a planner.</summary>
    public DeliveryPlanner(DistributionNetwork network, IRouteFinder router)
    {
        ArgumentNullException.ThrowIfNull(network);
        ArgumentNullException.ThrowIfNull(router);
        _network = network;
        _router = router;
    }

    /// <summary>
    /// Plans the route of the orders that are on board (status Dispatched) of the vehicle.
    /// Throws <see cref="InvalidOperationException"/> when the network has no central warehouse.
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
                continue;   // already delivered (or reverted): nothing to drive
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
            // One Dijkstra from the current node gives the distance to every pending zone.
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
                // Every remaining zone is unreachable from here.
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
