namespace LogisticsSystem.Models;

/// <summary>One stop of a delivery route: a delivery node with the orders and packages that are dropped there.</summary>
public sealed class DeliveryStop
{
    /// <summary>Creates a stop.</summary>
    public DeliveryStop(DistributionNode node, Order[] orders, Package[] packages)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(orders);
        ArgumentNullException.ThrowIfNull(packages);
        Node = node;
        Orders = (Order[])orders.Clone();
        Packages = (Package[])packages.Clone();
    }

    /// <summary>Delivery node (service zone) of the stop.</summary>
    public DistributionNode Node { get; }

    /// <summary>Distinct orders that have at least one package at this stop.</summary>
    public Order[] Orders { get; }

    /// <summary>Packages delivered at this stop.</summary>
    public Package[] Packages { get; }

    /// <summary>Total weight delivered at this stop.</summary>
    public double WeightKg
    {
        get
        {
            double total = 0;
            foreach (Package package in Packages)
            {
                total += package.WeightKg;
            }

            return total;
        }
    }
}

/// <summary>
/// Delivery route of a vehicle: it leaves the central warehouse, visits the zones of the orders it carries
/// (nearest zone first, distances from Dijkstra) and returns to the warehouse.
/// </summary>
public sealed class DeliveryPlan
{
    /// <summary>Creates a plan.</summary>
    public DeliveryPlan(
        Vehicle vehicle,
        DistributionNode depot,
        DeliveryStop[] stops,
        RouteResult[] segments,
        DeliveryStop[] unreachableStops,
        Package[] packagesWithoutZone)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        ArgumentNullException.ThrowIfNull(depot);
        Vehicle = vehicle;
        Depot = depot;
        Stops = (DeliveryStop[])stops.Clone();
        Segments = (RouteResult[])segments.Clone();
        UnreachableStops = (DeliveryStop[])unreachableStops.Clone();
        PackagesWithoutZone = (Package[])packagesWithoutZone.Clone();
    }

    /// <summary>Vehicle that drives the route.</summary>
    public Vehicle Vehicle { get; }

    /// <summary>Departure and arrival point (central warehouse).</summary>
    public DistributionNode Depot { get; }

    /// <summary>Reachable stops in visiting order.</summary>
    public DeliveryStop[] Stops { get; }

    /// <summary>
    /// Shortest paths in driving order: warehouse to the first stop, between consecutive stops and, last,
    /// from the last stop back to the warehouse.
    /// </summary>
    public RouteResult[] Segments { get; }

    /// <summary>Stops whose zone cannot be reached by road from where the vehicle is (disconnected network).</summary>
    public DeliveryStop[] UnreachableStops { get; }

    /// <summary>Packages whose destination ZIP code does not belong to any node of the network.</summary>
    public Package[] PackagesWithoutZone { get; }

    /// <summary>True when there is something to deliver along a route.</summary>
    public bool HasRoute => Stops.Length > 0;

    /// <summary>Total distance of all segments in km.</summary>
    public double TotalKm
    {
        get
        {
            double total = 0;
            foreach (RouteResult segment in Segments)
            {
                if (segment.Found)
                {
                    total += segment.TotalKm;
                }
            }

            return total;
        }
    }
}
