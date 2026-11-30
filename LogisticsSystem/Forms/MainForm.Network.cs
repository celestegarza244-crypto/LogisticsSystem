using LogisticsSystem.Models;

namespace LogisticsSystem.Forms;

public partial class MainForm
{
    private void AddNode()
    {
        NodeType type = _cmbNodeType.SelectedIndex switch
        {
            0 => NodeType.CentralWarehouse,
            1 => NodeType.CollectionCenter,
            _ => NodeType.DeliveryAddress
        };

        DistributionNode node = _network.AddNode(_txtNodeName.Text, type);
        _txtNodeName.Clear();
        RefreshNetwork();
        SetStatus($"Nodo {node.Code} agregado.");
    }

    private void AddRoad()
    {
        if (_cmbRoadFrom.SelectedItem is not DistributionNode origin || _cmbRoadTo.SelectedItem is not DistributionNode destination)
        {
            throw new InvalidOperationException("Selecciona los nodos de origen y destino.");
        }

        if (!Ui.TryParseDouble(_txtRoadKm.Text, out double km))
        {
            throw new ArgumentException("La distancia debe ser un número válido.");
        }

        _network.AddRoad(origin.Index, destination.Index, km, _chkBidirectional.Checked);
        RefreshNetwork();
        SetStatus($"Camino {origin.Code} -> {destination.Code} ({km:0.##} km) agregado.");
    }

    private void AddVehicle()
    {
        if (!Ui.TryParseDouble(_txtVehicleCapacity.Text, out double capacity))
        {
            throw new ArgumentException("La capacidad debe ser un número válido.");
        }

        Vehicle vehicle = new(_txtPlate.Text, _txtVehicleDescription.Text.Trim(), capacity);
        _fleet.Add(vehicle);
        _txtPlate.Clear();
        _txtVehicleDescription.Clear();
        RefreshAll();
        SetStatus($"Vehículo {vehicle.Plate} agregado a la flota.");
    }

    private void RefreshNetwork()
    {
        DistributionNode[] nodes = _network.GetNodes();
        ListViewItem[] rows = new ListViewItem[nodes.Length];
        for (int i = 0; i < nodes.Length; i++)
        {
            DistributionNode n = nodes[i];
            RoadEdge[] edges = n.GetEdges();
            string[] parts = new string[edges.Length];
            for (int k = 0; k < edges.Length; k++)
            {
                parts[k] = $"{edges[k].Target.Code} ({edges[k].DistanceKm:0.##} km)";
            }

            rows[i] = Ui.Row(n, n.Code, n.Name, n.Type.ToString(), n.EdgeCount.ToString(), string.Join("  ->  ", parts));
        }

        Ui.Fill(_lvNodes, rows);
        _lblNetworkInfo.Text = $"{_network.NodeCount} nodo(s), {_network.EdgeCount} arista(s) dirigida(s). " +
                               "Calcula rutas óptimas en la pestaña 5.";

        object? previousOrigin = _cmbRoadFrom.SelectedItem;
        object? previousDestination = _cmbRoadTo.SelectedItem;
        _cmbRoadFrom.Items.Clear();
        _cmbRoadTo.Items.Clear();
        foreach (DistributionNode node in nodes)
        {
            _cmbRoadFrom.Items.Add(node);
            _cmbRoadTo.Items.Add(node);
        }

        if (_cmbRoadFrom.Items.Count > 0)
        {
            int originIndex = previousOrigin is null ? -1 : _cmbRoadFrom.Items.IndexOf(previousOrigin);
            int destinationIndex = previousDestination is null ? -1 : _cmbRoadTo.Items.IndexOf(previousDestination);
            _cmbRoadFrom.SelectedIndex = originIndex >= 0 ? originIndex : 0;
            _cmbRoadTo.SelectedIndex = destinationIndex >= 0 ? destinationIndex : 0;
        }

        Vehicle[] vehicles = _fleet.ToArray();
        ListViewItem[] fleetRows = new ListViewItem[vehicles.Length];
        for (int i = 0; i < vehicles.Length; i++)
        {
            Vehicle v = vehicles[i];
            fleetRows[i] = Ui.Row(v, v.Plate, v.Description, v.CapacityKg.ToString("0.##"),
                v.CurrentLoadKg.ToString("0.##"), v.AssignedOrderCount.ToString());
        }

        Ui.Fill(_lvFleetEditor, fleetRows);

        RefreshRoutes();
    }
}
