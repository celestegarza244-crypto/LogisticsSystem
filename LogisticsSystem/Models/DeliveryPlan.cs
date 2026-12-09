namespace LogisticsSystem.Models;

/// <summary>Parada de una ruta de reparto: nodo de entrega con los pedidos y paquetes que se bajan ahí.</summary>
public sealed class DeliveryStop
{
    /// <summary>Crea una parada de reparto.</summary>
    public DeliveryStop(DistributionNode node, Order[] orders, Package[] packages)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(orders);
        ArgumentNullException.ThrowIfNull(packages);
        Node = node;
        Orders = (Order[])orders.Clone();
        Packages = (Package[])packages.Clone();
    }

    /// <summary>Nodo de entrega (zona de servicio) de la parada.</summary>
    public DistributionNode Node { get; }

    /// <summary>Pedidos distintos con al menos un paquete en esta parada.</summary>
    public Order[] Orders { get; }

    /// <summary>Paquetes entregados en esta parada.</summary>
    public Package[] Packages { get; }

    /// <summary>Peso total entregado en esta parada.</summary>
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
/// Plan de reparto de un vehículo: sale del almacén central, visita las zonas de sus pedidos
/// (zona más cercana primero con Dijkstra) y regresa al almacén.
/// </summary>
public sealed class DeliveryPlan
{
    /// <summary>Crea un plan de reparto.</summary>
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

    /// <summary>Vehículo que realiza el recorrido.</summary>
    public Vehicle Vehicle { get; }

    /// <summary>Punto de salida y regreso (almacén central).</summary>
    public DistributionNode Depot { get; }

    /// <summary>Paradas alcanzables en orden de visita.</summary>
    public DeliveryStop[] Stops { get; }

    /// <summary>
    /// Rutas más cortas en orden de recorrido: del almacén a la primera parada, entre paradas consecutivas
    /// y de regreso al almacén.
    /// </summary>
    public RouteResult[] Segments { get; }

    /// <summary>Paradas cuya zona no tiene camino conectado desde la posición del vehículo.</summary>
    public DeliveryStop[] UnreachableStops { get; }

    /// <summary>Paquetes cuyo C.P. destino no pertenece a ningún nodo de la red.</summary>
    public Package[] PackagesWithoutZone { get; }

    /// <summary>True cuando existe al menos una parada entregable en la ruta.</summary>
    public bool HasRoute => Stops.Length > 0;

    /// <summary>Distancia total de todos los tramos en kilómetros.</summary>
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
