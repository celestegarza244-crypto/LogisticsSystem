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
            $"Estado {package.Status} | ubicación {package.Location}";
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

    private void InsertManual()
    {
        if (!Ui.TryParseDouble(_txtManualWeight.Text, out double weight))
        {
            throw new ArgumentException("El peso debe ser un número válido.");
        }

        ServiceType service = _cmbManualService.SelectedIndex == 1 ? ServiceType.Express : ServiceType.Standard;
        PackageDraft draft = new(weight, 10, 10, 10, _txtManualZip.Text.Trim(), service);
        draft.Validate();
        _warehouse.EnsureCovered(draft.DestinationZip);
        string guide = string.IsNullOrWhiteSpace(_txtManualGuide.Text)
            ? _warehouse.GenerateTrackingNumber()
            : _txtManualGuide.Text.Trim();

        _catalog.Register(new Package(guide, draft, null));
        _txtManualGuide.Clear();
        RefreshCatalog();
        SetStatus($"Paquete {guide} insertado.");
    }

    private void GenerateDemoPackages()
    {
        if (!int.TryParse(_txtDemoCount.Text, out int count) || count < 1 || count > 100_000)
        {
            throw new ArgumentException("La cantidad debe ser un entero entre 1 y 100,000.");
        }

        // The stock only goes to zones that the network delivers to; each zone has its own aisle in the warehouse.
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
                    return;   // the window was closed while the benchmark was running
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

    private void RefreshCatalog()
    {
        Package[] all = _catalog.GetAll();
        int shown = Math.Min(all.Length, InventoryDisplayLimit);
        ListViewItem[] rows = new ListViewItem[shown];
        for (int i = 0; i < shown; i++)
        {
            Package p = all[i];
            rows[i] = Ui.Row(p, p.TrackingNumber, p.WeightKg.ToString("0.##"), _network.DescribeZip(p.DestinationZip), ServiceText(p.Service),
                p.Status.ToString(), p.OrderId ?? "-", p.Location);
        }

        Ui.Fill(_lvInventory, rows);
        _lblInventory.Text = $"Mostrando {shown:N0} de {all.Length:N0} paquete(s).";
        _lblStructure.Text = _catalog.DescribeStructure();
    }
}
