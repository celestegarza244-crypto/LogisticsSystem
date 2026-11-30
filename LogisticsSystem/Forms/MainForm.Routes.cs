using System.Text;
using LogisticsSystem.Models;
using LogisticsSystem.Services;

namespace LogisticsSystem.Forms;

public partial class MainForm
{
    private const string NoVehicleText = "(sin vehículo)";

    private RouteResult? _lastRoute;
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

    /// <summary>Guarda la hoja de ruta mostrada en un archivo de texto.</summary>
    private void SaveRouteSheet()
    {
        if (_lastRoute is null)
        {
            throw new InvalidOperationException("Primero calcula una ruta para generar la hoja de ruta.");
        }

        using SaveFileDialog dialog = new()
        {
            Title = "Guardar hoja de ruta",
            Filter = "Texto (*.txt)|*.txt",
            FileName = $"hoja_ruta_{_lastRoute.Origin.Code}_{_lastRoute.Destination.Code}.txt"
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
        Vehicle? vehicle = _cmbRouteVehicle.SelectedItem as Vehicle;
        _txtRouteSheet.Text = RouteSheetBuilder.Build(route, vehicle, DateTime.Now);
        _map.SetData(_network.GetNodes(), route);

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
                row.BackColor = Color.FromArgb(255, 236, 232); // the node belongs to the optimal route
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

        bool networkChanged = _routeNodeCount != _network.NodeCount || _routeEdgeCount != _network.EdgeCount;
        _routeNodeCount = _network.NodeCount;
        _routeEdgeCount = _network.EdgeCount;
        if (networkChanged)
        {
            ClearRoute(nodes);
        }
        else
        {
            _map.SetData(nodes, _lastRoute);
        }
    }

    private void ClearRoute(DistributionNode[] nodes)
    {
        _lastRoute = null;
        _txtRouteSheet.Clear();
        _lblRouteSummary.Text = "Elige origen y destino y presiona \"Calcular ruta óptima\".";
        Ui.Fill(_lvTrace, Array.Empty<ListViewItem>());
        Ui.Fill(_lvDistances, Array.Empty<ListViewItem>());
        _map.SetData(nodes, null);
    }
}
