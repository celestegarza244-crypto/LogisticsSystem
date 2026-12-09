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

        if (type == NodeType.DeliveryAddress && string.IsNullOrWhiteSpace(_txtNodeZip.Text))
        {
            throw new ArgumentException("Un nodo de entrega es una zona de servicio: escribe su C.P. de 5 dígitos.");
        }

        DistributionNode node = _network.AddNode(_txtNodeName.Text, type, _txtNodeZip.Text);
        _txtNodeName.Clear();
        _txtNodeZip.Clear();
        RefreshNetwork();
        SetStatus(node.Type == NodeType.DeliveryAddress
            ? $"Nodo {node.Code} agregado: ahora se aceptan clientes y paquetes con C.P. {node.ZipCode}. Conéctalo con un camino."
            : $"Nodo {node.Code} agregado.");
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
            throw new ArgumentException("La capacidad en kg debe ser un número válido.");
        }

        if (!Ui.TryParseDouble(_txtVehicleVolume.Text, out double volumeM3) || volumeM3 <= 0)
        {
            throw new ArgumentException("La capacidad en m³ debe ser mayor que 0.");
        }

        Vehicle vehicle = new(_txtPlate.Text, _txtVehicleDescription.Text.Trim(), capacity, volumeM3);
        _fleet.Add(vehicle);
        _txtPlate.Clear();
        _txtVehicleDescription.Clear();
        RefreshAll();
        SetStatus($"Vehículo {vehicle.Plate} ({capacity:0.##} kg, {volumeM3:0.##} m³) agregado a la flota.");
    }

    /// <summary>Opción del combo de zonas: el C.P. y el texto que se muestra.</summary>
    private sealed class ZoneItem
    {
        public ZoneItem(string zip, string text)
        {
            Zip = zip;
            Text = text;
        }

        public string Zip { get; }

        public string Text { get; }

        public override string ToString() => Text;
    }

    private static string NodeTypeText(NodeType type) => type switch
    {
        NodeType.CentralWarehouse => "Almacén central",
        NodeType.CollectionCenter => "Centro de acopio",
        _ => "Domicilio de entrega"
    };

    /// <summary>Llena el combo de zona del cliente con las zonas de entrega de la red (solo ahí hay servicio).</summary>
    private void RefreshCustomerZones()
    {
        string? previousZip = (_cmbCustomerZip.SelectedItem as ZoneItem)?.Zip;
        _cmbCustomerZip.Items.Clear();
        foreach (DistributionNode zone in _network.GetDeliveryZones())
        {
            _cmbCustomerZip.Items.Add(new ZoneItem(zone.ZipCode, _network.DescribeZip(zone.ZipCode)));
        }

        int selected = 0;
        for (int i = 0; i < _cmbCustomerZip.Items.Count; i++)
        {
            if (previousZip is not null && ((ZoneItem)_cmbCustomerZip.Items[i]!).Zip == previousZip)
            {
                selected = i;
                break;
            }
        }

        if (_cmbCustomerZip.Items.Count > 0)
        {
            _cmbCustomerZip.SelectedIndex = selected;
        }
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

            rows[i] = Ui.Row(n, n.Code, n.Name, NodeTypeText(n.Type), n.ZipCode.Length == 0 ? "-" : n.ZipCode,
                n.EdgeCount.ToString(), string.Join("  ->  ", parts));
        }

        Ui.Fill(_lvNodes, rows);
        _lblNetworkInfo.Text = $"{_network.NodeCount} nodo(s), {_network.EdgeCount} arista(s) dirigida(s). " +
                               $"Zonas con servicio (nodos de entrega): {_warehouse.DescribeCoverage()}.";
        RefreshCustomerZones();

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
                v.CurrentLoadKg.ToString("0.##"), v.CapacityM3.ToString("0.##"),
                v.CurrentVolumeM3.ToString("0.###"), v.AssignedOrderCount.ToString());
        }

        Ui.Fill(_lvFleetEditor, fleetRows);

        RefreshRoutes();
    }
}
