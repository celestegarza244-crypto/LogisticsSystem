using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;
using LogisticsSystem.Services;

namespace LogisticsSystem.Forms;

public partial class MainForm
{
    private const int InventoryDisplayLimit = 300;

    private readonly Random _demoRandom = new();

    private void SwitchIndex()
    {
        IndexKind kind = _cmbIndexKind.SelectedIndex == 1 ? IndexKind.BinarySearchTree : IndexKind.HashTable;
        _catalog.SwitchTo(kind);
        RefreshCatalog();
        SetStatus($"Índice cambiado a {_catalog.IndexName}; {_catalog.Count:N0} paquete(s) reindexado(s).");
    }

    private void SearchGuide()
    {
        _catalog.ResetComparisons();
        Package? package = _catalog.Find(_txtSearchGuide.Text);
        long comparisons = _catalog.Comparisons;

        if (package is null)
        {
            _lblSearchResult.Text = $"Guía no encontrada ({comparisons} comparación(es) usando {_catalog.IndexName}).";
            SetStatus("Guía no encontrada.");
            return;
        }

        _lblSearchResult.Text =
            $"Encontrada con {comparisons} comparación(es) usando {_catalog.IndexName}.{Environment.NewLine}" +
            $"Guía {package.TrackingNumber} | pedido {package.OrderId ?? "-"} | {package.WeightKg:0.##} kg | " +
            $"C.P. {_network.DescribeZip(package.DestinationZip)} | {ServiceText(package.Service)}{Environment.NewLine}" +
            $"Estado {StatusText(package.Status)} | ubicación {package.Location}";
        SetStatus($"Guía {package.TrackingNumber} encontrada.");
    }

    private void DeleteGuide()
    {
        Package? package = _catalog.Find(_txtSearchGuide.Text);
        if (package is null)
        {
            throw new InvalidOperationException("No se encontró la guía.");
        }

        bool active = package.OrderId is not null
            && package.Status is ShipmentStatus.Received or ShipmentStatus.Queued or ShipmentStatus.Dispatched;
        if (active)
        {
            throw new InvalidOperationException(
                $"El paquete pertenece al pedido activo {package.OrderId}. Cancela el pedido en lugar de eliminar el paquete.");
        }

        _catalog.Remove(package.TrackingNumber);
        RefreshCatalog();
        _lblSearchResult.Text = $"Guía {package.TrackingNumber} eliminada.";
        SetStatus($"Guía {package.TrackingNumber} eliminada del catálogo.");
    }

    private void UpdateLocation()
    {
        if (!_catalog.UpdateLocation(_txtSearchGuide.Text, _txtLocation.Text))
        {
            throw new InvalidOperationException("No se encontró la guía.");
        }

        RefreshCatalog();
        SetStatus("Ubicación actualizada.");
    }

    private void GenerateDemoPackages()
    {
        if (!int.TryParse(_txtDemoCount.Text, out int count) || count < 1 || count > 100_000)
        {
            throw new ArgumentException("La cantidad debe ser un entero entre 1 y 100,000.");
        }

        // El lote solo usa zonas cubiertas por la red y asigna un pasillo de bodega por zona
        DistributionNode[] zones = _network.GetDeliveryZones();
        if (zones.Length == 0)
        {
            throw new InvalidOperationException("La red no tiene zonas de entrega con C.P. Agrega nodos de entrega en la sección «Red y Unidades».");
        }

        Cursor = Cursors.WaitCursor;
        try
        {
            for (int i = 0; i < count; i++)
            {
                PackageDraft draft = DemoData.RandomDraft(_demoRandom, zones);
                Package package = new(_warehouse.GenerateTrackingNumber(), draft, null);
                package.Location = DemoData.ShelfFor(_demoRandom, zones, draft.DestinationZip);
                _catalog.Register(package);
            }
        }
        finally
        {
            Cursor = Cursors.Default;
        }

        RefreshCatalog();
        SetStatus($"{count:N0} paquete(s) de bodega insertado(s) en {_catalog.IndexName} (destinos: zonas de la red; ubicación: pasillo por zona).");
    }

    private async Task RunBenchmarkAsync()
    {
        if (!int.TryParse(_txtSearches.Text, out int searches) || searches < 100 || searches > 100_000)
        {
            MessageBox.Show(this, "Las búsquedas por tamaño deben ser un entero entre 100 y 100,000.", "Prueba de rendimiento",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int[] sizes = { 10_000, 50_000, 100_000 };
        SearchBenchmarkResult[] results = new SearchBenchmarkResult[sizes.Length];
        _btnBenchmark.Enabled = false;
        _lvBenchmark.Items.Clear();
        _chart.SetResults(Array.Empty<SearchBenchmarkResult>());

        try
        {
            for (int i = 0; i < sizes.Length; i++)
            {
                int size = sizes[i];
                _lblBenchmark.Text = $"Ejecutando n = {size:N0} ...";
                SetStatus($"Prueba en ejecución para n = {size:N0}.");
                results[i] = await Task.Run(() => SearchBenchmark.Run(size, searches));
                if (IsDisposed)
                {
                    return;   // la ventana se cerró mientras corría la prueba
                }

                SearchBenchmarkResult r = results[i];
                _lvBenchmark.Items.Add(Ui.Row(r, r.Size.ToString("N0"), r.SequentialMicros.ToString("0.###"),
                    r.BstMicros.ToString("0.###"), r.HashMicros.ToString("0.###"),
                    r.SequentialComparisons.ToString("N1"), r.BstComparisons.ToString("N1"),
                    r.HashComparisons.ToString("N2"), r.BstInsertMs.ToString("N1"), r.HashInsertMs.ToString("N1"),
                    r.BstHeight.ToString(), r.HashLoadFactor.ToString("0.00")));
                _chart.SetResults(results[..(i + 1)]);
            }

            _lblBenchmark.Text = "Terminado. µs = microsegundos por búsqueda; comp = comparaciones de clave promedio por búsqueda.";
            SetStatus("Prueba terminada.");
        }
        finally
        {
            if (!IsDisposed)
            {
                _btnBenchmark.Enabled = true;
            }
        }
    }

    private void SelectPackageFromList(ListView table)
    {
        if (table.SelectedItems.Count == 0 || table.SelectedItems[0].Tag is not Package package)
        {
            return;
        }

        _txtSearchGuide.Text = package.TrackingNumber;
        _txtLocation.Text = package.Location == "Sin asignar" ? string.Empty : package.Location;
        _lblSearchResult.Text =
            $"Seleccionado desde tabla ({_catalog.IndexName}).{Environment.NewLine}" +
            $"Guía {package.TrackingNumber} | pedido {package.OrderId ?? "-"} | {package.WeightKg:0.##} kg | " +
            $"C.P. {_network.DescribeZip(package.DestinationZip)} | {ServiceText(package.Service)}{Environment.NewLine}" +
            $"Estado {StatusText(package.Status)} | ubicación {package.Location}";
        SetStatus($"Guía {package.TrackingNumber} seleccionada.");
    }

    private bool _updatingInventoryFilters;

    private void OnInventoryFilterChanged()
    {
        if (_updatingInventoryFilters)
        {
            return;
        }

        if (_cmbFilterStatus is not null && _cmbFilterStatus.SelectedIndex == 4
            && _chkShowDelivered is not null && !_chkShowDelivered.Checked)
        {
            _updatingInventoryFilters = true;
            _chkShowDelivered.Checked = true;
            _updatingInventoryFilters = false;
        }

        RefreshCatalog();
    }

    private void OnShowDeliveredChanged()
    {
        if (_updatingInventoryFilters)
        {
            return;
        }

        if (_chkShowDelivered is not null && !_chkShowDelivered.Checked
            && _cmbFilterStatus is not null && _cmbFilterStatus.SelectedIndex == 4)
        {
            _updatingInventoryFilters = true;
            _cmbFilterStatus.SelectedIndex = 0;
            _updatingInventoryFilters = false;
        }

        RefreshCatalog();
    }

    private void ClearInventoryFilters()
    {
        _updatingInventoryFilters = true;
        _cmbFilterStatus.SelectedIndex = 0;
        _cmbFilterService.SelectedIndex = 0;
        if (_chkShowDelivered is not null)
        {
            _chkShowDelivered.Checked = true;
        }

        _updatingInventoryFilters = false;
        RefreshCatalog();
    }

    private void RefreshCatalog()
    {
        if (_catalog is null || _network is null || _lvInventory is null)
        {
            return;
        }

        int statusFilter = _cmbFilterStatus?.SelectedIndex ?? 0;
        int serviceFilter = _cmbFilterService?.SelectedIndex ?? 0;
        bool showDelivered = _chkShowDelivered?.Checked ?? true;
        bool hasFilter = statusFilter > 0 || serviceFilter > 0 || !showDelivered;

        if (btnClearInventoryFilters is not null)
        {
            btnClearInventoryFilters.Enabled = hasFilter;
        }

        Package[] all = _catalog.GetAll();
        DynamicArray<Package> filtered = new(Math.Max(all.Length, 8));
        for (int i = 0; i < all.Length; i++)
        {
            Package p = all[i];
            if (!MatchesInventoryFilters(p, statusFilter, serviceFilter, showDelivered))
            {
                continue;
            }

            filtered.Add(p);
        }

        int shown = Math.Min(filtered.Count, InventoryDisplayLimit);
        ListViewItem[] rows = new ListViewItem[shown];
        for (int i = 0; i < shown; i++)
        {
            Package p = filtered[i];
            ListViewItem row = Ui.Row(p, p.TrackingNumber, p.WeightKg.ToString("0.##"),
                _network.DescribeZip(p.DestinationZip), ServiceText(p.Service),
                StatusText(p.Status), p.OrderId ?? "-", p.Location);
            ApplyPackageRowStyle(row, p);
            rows[i] = row;
        }

        Ui.Fill(_lvInventory, rows);
        _lblInventory.Text = hasFilter
            ? $"Mostrando {shown:N0} de {filtered.Count:N0} coincidencia(s) (total en catálogo: {all.Length:N0})."
            : $"Mostrando {shown:N0} de {all.Length:N0} paquete(s).";
        _lblStructure.Text = _catalog.DescribeStructure();
    }

    private static bool MatchesInventoryFilters(Package package, int statusFilter, int serviceFilter, bool showDelivered)
    {
        if (!showDelivered && package.Status == ShipmentStatus.Delivered)
        {
            return false;
        }

        if (statusFilter > 0)
        {
            ShipmentStatus expected = statusFilter switch
            {
                1 => ShipmentStatus.Received,
                2 => ShipmentStatus.Queued,
                3 => ShipmentStatus.Dispatched,
                4 => ShipmentStatus.Delivered,
                5 => ShipmentStatus.Cancelled,
                _ => package.Status
            };

            if (package.Status != expected)
            {
                return false;
            }
        }

        if (serviceFilter == 1 && package.Service != ServiceType.Express)
        {
            return false;
        }

        if (serviceFilter == 2 && package.Service != ServiceType.Standard)
        {
            return false;
        }

        return true;
    }

    private static void ApplyPackageRowStyle(ListViewItem row, Package package)
    {
        if (package.Status == ShipmentStatus.Cancelled)
        {
            row.BackColor = Color.FromArgb(241, 245, 249);
            row.ForeColor = Color.FromArgb(148, 163, 184);
        }
        else if (package.Status == ShipmentStatus.Delivered)
        {
            row.BackColor = Color.FromArgb(220, 252, 231);
        }
        else if (package.Service == ServiceType.Express)
        {
            row.BackColor = Color.FromArgb(255, 241, 204);
        }
        else if (package.Status == ShipmentStatus.Dispatched)
        {
            row.BackColor = Color.FromArgb(224, 242, 254);
        }
    }

    private static string StatusText(ShipmentStatus status) => status switch
    {
        ShipmentStatus.Received => "Recibido",
        ShipmentStatus.Queued => "En cola",
        ShipmentStatus.Dispatched => "En tránsito",
        ShipmentStatus.Delivered => "Entregado",
        ShipmentStatus.Cancelled => "Cancelado",
        _ => status.ToString()
    };
}
