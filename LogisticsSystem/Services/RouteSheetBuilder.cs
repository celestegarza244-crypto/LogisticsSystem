using System.Text;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>Builds the driver's route sheet (hoja de ruta) from a <see cref="RouteResult"/>.</summary>
public static class RouteSheetBuilder
{
    /// <summary>Average speed used to estimate the travel time (the network only stores distances).</summary>
    public const double AverageSpeedKmh = 40;

    /// <summary>Splits the route into road segments with their cumulative distance. Empty when there is no route.</summary>
    public static RouteLeg[] BuildLegs(RouteResult route)
    {
        ArgumentNullException.ThrowIfNull(route);
        if (route.Path.Length < 2)
        {
            return Array.Empty<RouteLeg>();
        }

        RouteLeg[] legs = new RouteLeg[route.Path.Length - 1];
        double cumulative = 0;
        for (int i = 0; i < legs.Length; i++)
        {
            DistributionNode from = route.Path[i];
            DistributionNode to = route.Path[i + 1];
            double km = EdgeLength(from, to);
            cumulative += km;
            legs[i] = new RouteLeg(from, to, km, cumulative);
        }

        return legs;
    }

    /// <summary>Estimated travel time in minutes at <see cref="AverageSpeedKmh"/>.</summary>
    public static double EstimateMinutes(double totalKm) => totalKm / AverageSpeedKmh * 60.0;

    /// <summary>Formats the route sheet as plain text (monospaced font recommended).</summary>
    /// <param name="route">Result of the shortest-path query.</param>
    /// <param name="vehicle">Vehicle that will drive the route, or null when none was chosen.</param>
    /// <param name="generatedAt">Timestamp printed in the header.</param>
    public static string Build(RouteResult route, Vehicle? vehicle, DateTime generatedAt)
    {
        ArgumentNullException.ThrowIfNull(route);
        StringBuilder sb = new();
        sb.AppendLine("HOJA DE RUTA DEL TRANSPORTISTA");
        sb.AppendLine(new string('=', 62));
        sb.AppendLine($"Fecha:     {generatedAt:yyyy-MM-dd HH:mm}");
        sb.AppendLine(vehicle is null
            ? "Vehículo:  (sin vehículo asignado)"
            : $"Vehículo:  {vehicle.Plate} - {vehicle.Description} ({vehicle.CapacityKg:0.##} kg)");
        sb.AppendLine($"Origen:    {route.Origin}");
        sb.AppendLine($"Destino:   {route.Destination}");
        sb.AppendLine();

        if (!route.Found)
        {
            int reachable = CountReachable(route);
            sb.AppendLine("SIN RUTA: no existe un camino entre el origen y el destino.");
            sb.AppendLine($"Desde {route.Origin.Code} se pueden alcanzar {reachable} de {route.NodeCount} nodo(s).");
            sb.AppendLine("La red no es conexa para este par de nodos: agrega un camino que los una.");
            return sb.ToString();
        }

        if (route.Path.Length == 1)
        {
            sb.AppendLine("El origen y el destino son el mismo nodo: distancia 0 km, sin tramos que recorrer.");
            return sb.ToString();
        }

        RouteLeg[] legs = BuildLegs(route);
        sb.AppendLine($"Distancia total:  {route.TotalKm:0.##} km");
        sb.AppendLine($"Tiempo estimado:  {EstimateMinutes(route.TotalKm):0} min (a {AverageSpeedKmh:0} km/h promedio)");
        sb.AppendLine($"Paradas: {route.Path.Length} nodo(s), {legs.Length} tramo(s)");
        sb.AppendLine();
        sb.AppendLine($"{"#",-3}{"Instrucción",-44}{"Tramo",8}{"Acum.",9}");
        sb.AppendLine(new string('-', 64));
        sb.AppendLine($"{0,-3}{"Salir de " + Describe(route.Path[0]),-44}{"",8}{0.0,9:0.##}");
        for (int i = 0; i < legs.Length; i++)
        {
            RouteLeg leg = legs[i];
            string action = i == legs.Length - 1 ? "Llegar a " : "Continuar a ";
            sb.AppendLine($"{i + 1,-3}{action + Describe(leg.To),-44}{leg.LegKm,8:0.##}{leg.CumulativeKm,9:0.##}");
        }

        sb.AppendLine(new string('-', 64));
        sb.AppendLine($"{"",-47}{"Total:",8}{route.TotalKm,9:0.##} km");
        return sb.ToString();
    }

    /// <summary>
    /// Formats the driver's sheet of a whole delivery route: stops in visiting order with the orders and packages
    /// to hand over at each one, the road path of every leg and the totals.
    /// </summary>
    public static string BuildDeliverySheet(DeliveryPlan plan, DateTime generatedAt)
    {
        ArgumentNullException.ThrowIfNull(plan);
        Vehicle vehicle = plan.Vehicle;
        StringBuilder sb = new();
        sb.AppendLine("HOJA DE RUTA DE REPARTO");
        sb.AppendLine(new string('=', 62));
        sb.AppendLine($"Fecha:     {generatedAt:yyyy-MM-dd HH:mm}");
        sb.AppendLine($"Vehículo:  {vehicle.Plate} - {vehicle.Description} ({vehicle.CapacityKg:0.##} kg)");
        sb.AppendLine($"Carga:     {vehicle.CurrentLoadKg:0.##} / {vehicle.CapacityKg:0.##} kg  |  Volumen: {vehicle.CurrentVolumeM3:0.###} / {vehicle.CapacityM3:0.##} m³");
        sb.AppendLine($"Salida:    {plan.Depot}");
        sb.AppendLine();

        if (!plan.HasRoute && plan.UnreachableStops.Length == 0 && plan.PackagesWithoutZone.Length == 0)
        {
            sb.AppendLine("El vehículo no tiene pedidos a bordo: despacha pedidos en la pestaña 2.");
            return sb.ToString();
        }

        for (int i = 0; i < plan.Stops.Length; i++)
        {
            DeliveryStop stop = plan.Stops[i];
            RouteResult segment = plan.Segments[i];
            sb.AppendLine($"PARADA {i + 1}: {stop.Node} (C.P. {stop.Node.ZipCode})");
            sb.AppendLine($"  Camino:  {PathText(segment)}  ({segment.TotalKm:0.##} km)");
            foreach (Order order in stop.Orders)
            {
                sb.AppendLine($"  Pedido {order.Id} - {order.Customer.Name} - {order.Customer.Phone}");
                foreach (Package package in stop.Packages)
                {
                    if (package.OrderId == order.Id)
                    {
                        string service = package.Service == ServiceType.Express ? "Express" : "Estándar";
                        sb.AppendLine($"    Guía {package.TrackingNumber}  {package.WeightKg,7:0.##} kg  {service}");
                    }
                }
            }

            sb.AppendLine($"  Entrega en esta parada: {stop.Packages.Length} paquete(s), {stop.WeightKg:0.##} kg");
            sb.AppendLine();
        }

        if (plan.HasRoute && plan.Segments.Length > plan.Stops.Length)
        {
            RouteResult back = plan.Segments[plan.Segments.Length - 1];
            sb.AppendLine($"REGRESO:  {PathText(back)}  ({back.TotalKm:0.##} km)");
            sb.AppendLine();
        }

        if (plan.UnreachableStops.Length > 0)
        {
            sb.AppendLine("SIN CAMINO (no se pueden entregar con la red actual):");
            foreach (DeliveryStop stop in plan.UnreachableStops)
            {
                sb.AppendLine($"  {stop.Node}: {stop.Packages.Length} paquete(s)");
            }

            sb.AppendLine();
        }

        if (plan.PackagesWithoutZone.Length > 0)
        {
            sb.AppendLine("SIN ZONA (el C.P. de destino no pertenece a ningún nodo de la red):");
            foreach (Package package in plan.PackagesWithoutZone)
            {
                sb.AppendLine($"  Guía {package.TrackingNumber}  C.P. {package.DestinationZip}");
            }

            sb.AppendLine();
        }

        sb.AppendLine(new string('-', 62));
        sb.AppendLine($"Paradas:          {plan.Stops.Length}");
        sb.AppendLine($"Distancia total:  {plan.TotalKm:0.##} km (ida y regreso al almacén)");
        sb.AppendLine($"Tiempo estimado:  {EstimateMinutes(plan.TotalKm):0} min de conducción (a {AverageSpeedKmh:0} km/h promedio)");
        return sb.ToString();
    }

    private static string PathText(RouteResult route)
    {
        if (!route.Found)
        {
            return "(sin camino)";
        }

        string[] codes = new string[route.Path.Length];
        for (int i = 0; i < codes.Length; i++)
        {
            codes[i] = route.Path[i].Code;
        }

        return string.Join(" -> ", codes);
    }

    private static string Describe(DistributionNode node)
    {
        string text = $"{node.Code} {node.Name}";
        return text.Length <= 32 ? text : text.Substring(0, 31) + "…";
    }

    private static double EdgeLength(DistributionNode from, DistributionNode to)
    {
        for (RoadEdge? e = from.FirstEdge; e is not null; e = e.Next)
        {
            if (ReferenceEquals(e.Target, to))
            {
                return e.DistanceKm;
            }
        }

        throw new InvalidOperationException($"No existe un camino directo de {from.Code} a {to.Code}.");
    }

    private static int CountReachable(RouteResult route)
    {
        int total = 0;
        for (int i = 0; i < route.NodeCount; i++)
        {
            if (!double.IsPositiveInfinity(route.DistanceTo(i)))
            {
                total++;
            }
        }

        return total;
    }
}
