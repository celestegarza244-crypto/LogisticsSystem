using System.Text;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;
using LogisticsSystem.Services;

namespace LogisticsSystem.Forms;

public partial class MainForm
{
    private const string NoVehicleText = "(sin vehículo)";

    private RouteResult? _lastRoute;
    private DeliveryPlan? _lastPlan;
    private string? _lastSheetName;
    private int _routeNodeCount = -1;
    private int _routeEdgeCount = -1;

    /// <summary>Calcula la ruta óptima (Dijkstra) con los nodos elegidos y muestra mapa, hoja de ruta y trazas.</summary>
    private void CalculateRoute()
    {
        if (_cmbRouteFrom.SelectedItem is not DistributionNode origin || _cmbRouteTo.SelectedItem is not DistributionNode destination)
        {
            throw new InvalidOperationException("Selecciona los nodos de origen y destino de la ruta.");
        }

        RouteResult route = _router.FindShortestPath(origin.Index, destination.Index);
        _lastRoute = route;
        ShowRoute(route);

        SetStatus(route.Found
            ? $"Ruta {origin.Code} -> {destination.Code}: {route.TotalKm:0.##} km."
            : $"No existe ruta entre {origin.Code} y {destination.Code}.");
    }

    /// <summary>
    /// Ruta de reparto del vehículo elegido: sale del almacén central, visita las zonas de los pedidos que lleva a
    /// bordo (la más cercana primero, con distancias de Dijkstra) y regresa.
    /// </summary>
    private void CalculateDeliveryRoute()
    {
        if (_cmbRouteVehicle.SelectedItem is not Vehicle vehicle)
        {
            throw new InvalidOperationException("Elige un vehículo con pedidos a bordo (despacha pedidos en «Despacho y Flota»).");
        }

        DeliveryPlan plan = _planner.Plan(vehicle);
        ShowPlan(plan);
        SetStatus(plan.HasRoute
            ? $"Reparto de {vehicle.Plate}: {plan.Stops.Length} parada(s), {plan.TotalKm:0.##} km ida y regreso."
            : $"{vehicle.Plate} no tiene pedidos a bordo para repartir.");
    }

    /// <summary>
    /// Marca como entregados todos los pedidos incluidos en la ruta del vehículo seleccionado y vacía la unidad
    /// para dejarla disponible en el almacén central.
    /// </summary>
    private void CompleteVehicleDelivery()
    {
        if (_cmbRouteVehicle.SelectedItem is not Vehicle vehicle)
        {
            throw new InvalidOperationException("Selecciona una unidad en el desplegable «Unidad» para completar su entrega.");
        }

        DeliveryPlan plan = _planner.Plan(vehicle);
        if (!plan.HasRoute)
        {
            throw new InvalidOperationException(plan.UnreachableStops.Length > 0
                ? $"Los pedidos a bordo de {vehicle.Plate} tienen destinos sin conexión en la red; revisa los caminos antes de completar la entrega."
                : $"La unidad {vehicle.Plate} no tiene pedidos a bordo para entregar.");
        }

        DynamicArray<Order> reachableOrders = new();
        for (int i = 0; i < plan.Stops.Length; i++)
        {
            Order[] stopOrders = plan.Stops[i].Orders;
            for (int j = 0; j < stopOrders.Length; j++)
            {
                reachableOrders.Add(stopOrders[j]);
            }
        }

        int deliveredCount = _dispatch.CompleteVehicleDelivery(vehicle, reachableOrders.ToArray());
        _lastPlan = null;
        RefreshAll();

        string pendingNote = vehicle.AssignedOrderCount > 0
            ? $" ({vehicle.AssignedOrderCount} pedido(s) sin ruta conectada permanecen a bordo)."
            : " La unidad quedó vacía y disponible.";

        SetStatus($"Entrega completada para {vehicle.Plate}: {deliveredCount} pedido(s) entregado(s).{pendingNote}");
    }

    private void UpdateCompleteDeliveryButton()
    {
        if (btnCompleteDelivery is null)
        {
            return;
        }

        if (_cmbRouteVehicle.SelectedItem is Vehicle vehicle)
        {
            bool hasDispatched = false;
            foreach (Order order in vehicle.GetAssignedOrders())
            {
                if (order.Status == ShipmentStatus.Dispatched)
                {
                    hasDispatched = true;
                    break;
                }
            }

            btnCompleteDelivery.Enabled = hasDispatched;
        }
        else
        {
            btnCompleteDelivery.Enabled = false;
        }
    }

    private void ShowPlan(DeliveryPlan plan)
    {
        _lastPlan = plan;
        _lastRoute = null;
        _lastSheetName = $"hoja_reparto_{plan.Vehicle.Plate}.txt";
        _txtRouteSheet.Text = RouteSheetBuilder.BuildDeliverySheet(plan, DateTime.Now);
        _map.SetPlan(_network.GetNodes(), plan);
        UpdateCompleteDeliveryButton();

        if (!plan.HasRoute)
        {
            _lblRouteSummary.Text = plan.UnreachableStops.Length > 0
                ? $"{plan.Vehicle.Plate}: hay pedidos a bordo cuyas zonas no tienen camino desde el almacén (revisa la red)."
                : $"{plan.Vehicle.Plate} no tiene pedidos a bordo. Despacha pedidos en «Despacho y Flota» y vuelve a calcular.";
            Ui.Fill(_lvTrace, Array.Empty<ListViewItem>());
            Ui.Fill(_lvDistances, Array.Empty<ListViewItem>());
            return;
        }

        string[] names = new string[plan.Stops.Length + 2];
        names[0] = plan.Depot.Code;
        for (int i = 0; i < plan.Stops.Length; i++)
        {
            names[i + 1] = plan.Stops[i].Node.Code;
        }

        names[names.Length - 1] = plan.Depot.Code;
        _lblRouteSummary.Text = $"Reparto {plan.Vehicle.Plate}: {plan.Stops.Length} parada(s), {plan.TotalKm:0.##} km ida y regreso, " +
                                $"~{RouteSheetBuilder.EstimateMinutes(plan.TotalKm):0} min.  Orden: {string.Join(" -> ", names)}  " +
                                "(traza y distancias: primer tramo)";

        RouteResult first = _router.FindShortestPath(plan.Depot.Index, plan.Stops[0].Node.Index);
        FillTrace(first);
        FillDistances(first);
    }

    /// <summary>Guarda la hoja de ruta mostrada en un archivo de texto.</summary>
    private void SaveRouteSheet()
    {
        if (_lastSheetName is null)
        {
            throw new InvalidOperationException("Primero calcula una ruta para generar la hoja de ruta.");
        }

        using SaveFileDialog dialog = new()
        {
            Title = "Guardar hoja de ruta",
            Filter = "Texto (*.txt)|*.txt",
            FileName = _lastSheetName
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            File.WriteAllText(dialog.FileName, _txtRouteSheet.Text, Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException("No se pudo guardar el archivo: " + ex.Message);
        }

        SetStatus("Hoja de ruta guardada en " + dialog.FileName);
    }

    private void ShowRoute(RouteResult route)
    {
        _lastPlan = null;
        _lastSheetName = $"hoja_ruta_{route.Origin.Code}_{route.Destination.Code}.txt";
        Vehicle? vehicle = _cmbRouteVehicle.SelectedItem as Vehicle;
        _txtRouteSheet.Text = RouteSheetBuilder.Build(route, vehicle, DateTime.Now);
        _map.SetData(_network.GetNodes(), route);
        UpdateCompleteDeliveryButton();

        if (route.Found)
        {
            string[] codes = new string[route.Path.Length];
            for (int i = 0; i < codes.Length; i++)
            {
                codes[i] = route.Path[i].Code;
            }

            _lblRouteSummary.Text = $"Ruta óptima: {route.TotalKm:0.##} km, {route.Path.Length} nodo(s), " +
                                    $"~{RouteSheetBuilder.EstimateMinutes(route.TotalKm):0} min.  Camino: {string.Join(" -> ", codes)}";
        }
        else
        {
            _lblRouteSummary.Text = $"SIN RUTA: {route.Destination.Code} no es alcanzable desde {route.Origin.Code} (la red no es conexa).";
        }

        FillTrace(route);
        FillDistances(route);
    }

    private void FillTrace(RouteResult route)
    {
        DijkstraStep[] steps = route.Trace;
        ListViewItem[] rows = new ListViewItem[steps.Length];
        for (int i = 0; i < steps.Length; i++)
        {
            DijkstraStep step = steps[i];
            string relaxations;
            if (step.Relaxations.Length == 0)
            {
                relaxations = "(sin vecinos pendientes)";
            }
            else
            {
                string[] parts = new string[step.Relaxations.Length];
                for (int k = 0; k < parts.Length; k++)
                {
                    Relaxation r = step.Relaxations[k];
                    string before = double.IsPositiveInfinity(r.PreviousKm) ? "∞" : r.PreviousKm.ToString("0.##");
                    parts[k] = $"{r.Target.Code}: {before} -> {r.CandidateKm:0.##} " + (r.Improved ? "(mejora)" : "(sin mejora)");
                }

                relaxations = string.Join(";  ", parts);
            }

            ListViewItem row = Ui.Row(step, step.Number.ToString(), step.Settled.ToString(),
                step.DistanceKm.ToString("0.##"), relaxations, step.QueueSnapshot);
            if (route.Found && route.PathContains(step.Settled.Index))
            {
                row.BackColor = Color.FromArgb(255, 236, 232);
            }

            rows[i] = row;
        }

        Ui.Fill(_lvTrace, rows);
    }

    private void FillDistances(RouteResult route)
    {
        ListViewItem[] rows = new ListViewItem[route.NodeCount];
        DistributionNode[] nodes = _network.GetNodes();
        for (int i = 0; i < rows.Length; i++)
        {
            double km = route.DistanceTo(i);
            int previous = route.PreviousOf(i);
            rows[i] = Ui.Row(nodes[i], nodes[i].ToString(),
                double.IsPositiveInfinity(km) ? "∞ (sin ruta)" : km.ToString("0.##"),
                previous < 0 ? "-" : nodes[previous].Code,
                route.Found && route.PathContains(i) ? "Sí" : "");
        }

        Ui.Fill(_lvDistances, rows);
    }

    /// <summary>
    /// Actualiza los combos de la pestaña de rutas. Si la red cambió (nodos o caminos), la ruta mostrada ya no es
    /// válida y se limpia; si solo cambió otra cosa (por ejemplo un despacho), el resultado se conserva.
    /// </summary>
    private void RefreshRoutes()
    {
        DistributionNode[] nodes = _network.GetNodes();

        object? previousFrom = _cmbRouteFrom.SelectedItem;
        object? previousTo = _cmbRouteTo.SelectedItem;
        object? previousVehicle = _cmbRouteVehicle.SelectedItem;

        _cmbRouteFrom.Items.Clear();
        _cmbRouteTo.Items.Clear();
        foreach (DistributionNode node in nodes)
        {
            _cmbRouteFrom.Items.Add(node);
            _cmbRouteTo.Items.Add(node);
        }

        _cmbRouteVehicle.Items.Clear();
        _cmbRouteVehicle.Items.Add(NoVehicleText);
        foreach (Vehicle vehicle in _fleet.ToArray())
        {
            _cmbRouteVehicle.Items.Add(vehicle);
        }

        if (nodes.Length > 0)
        {
            int fromIndex = previousFrom is null ? -1 : _cmbRouteFrom.Items.IndexOf(previousFrom);
            int toIndex = previousTo is null ? -1 : _cmbRouteTo.Items.IndexOf(previousTo);
            _cmbRouteFrom.SelectedIndex = fromIndex >= 0 ? fromIndex : 0;
            _cmbRouteTo.SelectedIndex = toIndex >= 0 ? toIndex : nodes.Length - 1;
        }

        int vehicleIndex = previousVehicle is null ? -1 : _cmbRouteVehicle.Items.IndexOf(previousVehicle);
        _cmbRouteVehicle.SelectedIndex = vehicleIndex >= 0 ? vehicleIndex : 0;
        UpdateCompleteDeliveryButton();
        RefreshRoadBlockSelector();

        bool networkChanged = _routeNodeCount != _network.NodeCount || _routeEdgeCount != _network.EdgeCount;
        _routeNodeCount = _network.NodeCount;
        _routeEdgeCount = _network.EdgeCount;
        if (networkChanged)
        {
            ClearRoute(nodes);
        }
        else if (_lastPlan is not null)
        {
            ShowPlan(_planner.Plan(_lastPlan.Vehicle));
        }
        else
        {
            _map.SetData(nodes, _lastRoute);
        }
    }

    private void ClearRoute(DistributionNode[] nodes)
    {
        _lastRoute = null;
        _lastPlan = null;
        _lastSheetName = null;
        _txtRouteSheet.Clear();
        _lblRouteSummary.Text = "Elige origen y destino (ruta punto a punto) o una unidad con pedidos a bordo (ruta de reparto).";
        Ui.Fill(_lvTrace, Array.Empty<ListViewItem>());
        Ui.Fill(_lvDistances, Array.Empty<ListViewItem>());
        _map.SetData(nodes, null);
        UpdateCompleteDeliveryButton();
    }

    private sealed class RoadSegmentItem
    {
        public RoadSegmentItem(int fromIndex, int toIndex, bool bidirectional, string label)
        {
            FromIndex = fromIndex;
            ToIndex = toIndex;
            Bidirectional = bidirectional;
            Label = label;
        }

        public int FromIndex { get; }

        public int ToIndex { get; }

        public bool Bidirectional { get; }

        public string Label { get; }

        public override string ToString() => Label;
    }

    private void RefreshRoadBlockSelector()
    {
        if (_cmbRoadBlock is null)
        {
            return;
        }

        RoadSegmentItem? previous = _cmbRoadBlock.SelectedItem as RoadSegmentItem;
        _cmbRoadBlock.Items.Clear();

        DistributionNode[] nodes = _network.GetNodes();
        int selectedIndex = -1;
        for (int i = 0; i < nodes.Length; i++)
        {
            DistributionNode node = nodes[i];
            for (RoadEdge? edge = node.FirstEdge; edge is not null; edge = edge.Next)
            {
                DistributionNode target = edge.Target;
                RoadEdge? reverse = target.FindEdgeTo(node);
                bool twoWay = reverse is not null;
                if (twoWay && node.Index > target.Index)
                {
                    continue;
                }

                bool blocked = edge.IsBlocked || (reverse is not null && reverse.IsBlocked);
                string arrow = twoWay ? "<->" : "->";
                string prefix = blocked ? "[BLOQUEADA] " : string.Empty;
                string label = $"{prefix}{node.Code} {arrow} {target.Code} ({edge.DistanceKm:0.##} km) — {ShortNodeLabel(node.Name)} / {ShortNodeLabel(target.Name)}";
                RoadSegmentItem item = new(node.Index, target.Index, twoWay, label);
                int addedIndex = _cmbRoadBlock.Items.Add(item);

                if (previous is not null && previous.FromIndex == node.Index && previous.ToIndex == target.Index)
                {
                    selectedIndex = addedIndex;
                }
            }
        }

        if (_cmbRoadBlock.Items.Count > 0)
        {
            _cmbRoadBlock.SelectedIndex = selectedIndex >= 0 ? selectedIndex : 0;
        }

        UpdateRoadBlockControls();
    }

    private void UpdateRoadBlockControls()
    {
        if (btnToggleRoadBlock is null || btnUnblockAllRoads is null || _lblBlockedCount is null)
        {
            return;
        }

        int blockedCount = _network.CountBlockedRoads();
        btnUnblockAllRoads.Enabled = blockedCount > 0;
        _lblBlockedCount.Text = blockedCount == 0
            ? "Sin tramos bloqueados"
            : $"{blockedCount} tramo(s) bloqueado(s) — Dijkstra los esquiva";
        _lblBlockedCount.ForeColor = blockedCount == 0
            ? Color.FromArgb(100, 116, 139)
            : Color.FromArgb(194, 65, 12);

        if (_cmbRoadBlock.SelectedItem is RoadSegmentItem item)
        {
            bool blocked = _network.IsRoadBlocked(item.FromIndex, item.ToIndex);
            btnToggleRoadBlock.Enabled = true;
            btnToggleRoadBlock.Text = blocked ? "Desbloquear tramo" : "Bloquear tramo";
            btnToggleRoadBlock.BackColor = blocked
                ? Color.FromArgb(22, 163, 74)
                : Color.FromArgb(234, 88, 12);
        }
        else
        {
            btnToggleRoadBlock.Enabled = false;
            btnToggleRoadBlock.Text = "Bloquear tramo";
            btnToggleRoadBlock.BackColor = Color.FromArgb(234, 88, 12);
        }
    }

    /// <summary>Bloquea o reabre el tramo seleccionado y recalcula en vivo la ruta o el reparto mostrado.</summary>
    private void ToggleSelectedRoadBlock()
    {
        if (_cmbRoadBlock.SelectedItem is not RoadSegmentItem item)
        {
            throw new InvalidOperationException("No hay tramos viales cargados para bloquear.");
        }

        bool newState = !_network.IsRoadBlocked(item.FromIndex, item.ToIndex);
        _network.SetRoadBlocked(item.FromIndex, item.ToIndex, newState, item.Bidirectional);

        DistributionNode from = _network.GetNode(item.FromIndex);
        DistributionNode to = _network.GetNode(item.ToIndex);
        string arrow = item.Bidirectional ? "<->" : "->";

        RefreshRoadBlockSelector();
        RecalculateActiveRoute();

        SetStatus(newState
            ? $"Tramo {from.Code} {arrow} {to.Code} bloqueado. Ruta recalculada automáticamente."
            : $"Tramo {from.Code} {arrow} {to.Code} reabierto. Ruta recalculada automáticamente.");
    }

    /// <summary>Reabre todos los tramos bloqueados de la red y recalcula la ruta activa.</summary>
    private void UnblockAllRoads()
    {
        int reopened = _network.UnblockAllRoads();
        RefreshRoadBlockSelector();
        RecalculateActiveRoute();
        SetStatus(reopened > 0
            ? $"Se reabrieron {reopened} tramo(s) bloqueado(s)."
            : "No había tramos bloqueados.");
    }

    private void RecalculateActiveRoute()
    {
        if (_lastPlan is not null)
        {
            ShowPlan(_planner.Plan(_lastPlan.Vehicle));
            return;
        }

        if (_lastRoute is not null)
        {
            RouteResult updated = _router.FindShortestPath(_lastRoute.Origin.Index, _lastRoute.Destination.Index);
            _lastRoute = updated;
            ShowRoute(updated);
            return;
        }

        _map.SetData(_network.GetNodes(), null);
    }

    private static string ShortNodeLabel(string name)
    {
        const string deliveryPrefix = "Entrega - ";
        const string centerPrefix = "Centro de Acopio ";
        if (name.StartsWith(deliveryPrefix, StringComparison.Ordinal))
        {
            return name.Substring(deliveryPrefix.Length);
        }

        if (name.StartsWith(centerPrefix, StringComparison.Ordinal))
        {
            return name.Substring(centerPrefix.Length);
        }

        return name;
    }
}
