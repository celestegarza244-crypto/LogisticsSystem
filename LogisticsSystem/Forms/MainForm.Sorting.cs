using System.Diagnostics;
using System.Text;
using LogisticsSystem.Abstractions;
using LogisticsSystem.Models;
using LogisticsSystem.Services;

namespace LogisticsSystem.Forms;

public partial class MainForm
{
    private const int SortedDisplayLimit = 300;
    private const int InsertionSortCatalogLimit = 30_000;

    private SortBenchmarkResult[] _sortResults = Array.Empty<SortBenchmarkResult>();

    private SortCriterion SelectedSortCriterion => _cmbSortCriterion.SelectedIndex switch
    {
        1 => SortCriterion.ZipCode,
        2 => SortCriterion.Urgency,
        _ => SortCriterion.Weight
    };

    private ISortAlgorithm CreateSelectedSorter() => _cmbSortAlgorithm.SelectedIndex switch
    {
        1 => new MergeSorter(),
        2 => new InsertionSorter(),
        _ => new QuickSorter()
    };

    /// <summary>Ordena una copia del catálogo con el algoritmo y el criterio elegidos y muestra los primeros registros.</summary>
    private void SortCatalog()
    {
        Package[] packages = _catalog.GetAll();
        if (packages.Length == 0)
        {
            throw new InvalidOperationException("El catálogo está vacío. Registra pedidos en «Recepción y Pedidos» o genera paquetes de bodega en esta misma sección.");
        }

        ISortAlgorithm sorter = CreateSelectedSorter();
        if (sorter is InsertionSorter && packages.Length > InsertionSortCatalogLimit)
        {
            throw new InvalidOperationException(
                $"InsertionSort es O(n²): con más de {InsertionSortCatalogLimit:N0} paquetes la ventana se congelaría. Usa QuickSort o MergeSort.");
        }

        SortCriterion criterion = SelectedSortCriterion;
        IComparer<Package> comparer = PackageComparers.For(criterion);

        Package[] forCount = (Package[])packages.Clone();
        long start = Stopwatch.GetTimestamp();
        sorter.Sort(packages, comparer);
        double milliseconds = Stopwatch.GetElapsedTime(start).TotalMilliseconds;

        CountingComparer<Package> counter = new(comparer);
        sorter.Sort(forCount, counter);

        if (!SortSupport.IsSorted(packages, comparer))
        {
            throw new InvalidOperationException("Error interno: el resultado no quedó ordenado.");
        }

        int shown = Math.Min(packages.Length, SortedDisplayLimit);
        ListViewItem[] rows = new ListViewItem[shown];
        for (int i = 0; i < shown; i++)
        {
            Package p = packages[i];
            rows[i] = Ui.Row(p, (i + 1).ToString(), p.TrackingNumber, p.WeightKg.ToString("0.##"), _network.DescribeZip(p.DestinationZip),
                ServiceText(p.Service), p.Status.ToString(), p.OrderId ?? "-", p.Location);
        }

        Ui.Fill(_lvSortedCatalog, rows);
        subTabsCatalog.SelectedIndex = 1;
        _lblSortResult.Text = $"{sorter.Name}: {packages.Length:N0} paquete(s) por {PackageComparers.Describe(criterion)} en " +
                              $"{milliseconds:0.##} ms, {counter.Count:N0} comparaciones. Orden verificado. Se muestran {shown:N0}.";
        SetStatus($"Catálogo ordenado con {sorter.Name}.");
    }

    /// <summary>Mide QuickSort, MergeSort e InsertionSort con 10,000, 50,000 y 100,000 paquetes.</summary>
    private async Task RunSortBenchmarkAsync()
    {
        if (!int.TryParse(_txtSortReps.Text, out int repetitions) || repetitions < 1 || repetitions > 20)
        {
            MessageBox.Show(this, "Las repeticiones deben ser un entero entre 1 y 20.", "Prueba de ordenamiento",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool includeQuadratic = _chkSortQuadratic.Checked;
        SortCriterion criterion = SelectedSortCriterion;
        int[] sizes = SortBenchmark.OfficialSizes;
        SortBenchmarkResult[] results = new SortBenchmarkResult[sizes.Length];

        btnSortBenchmark.Enabled = false;
        btnSortCatalog.Enabled = false;
        btnSortExport.Enabled = false;
        _lvSortBench.Items.Clear();
        _sortChart.SetResults(Array.Empty<SortBenchmarkResult>());
        _sortResults = Array.Empty<SortBenchmarkResult>();

        try
        {
            for (int i = 0; i < sizes.Length; i++)
            {
                int size = sizes[i];
                _lblSortBenchmark.Text = $"Ejecutando n = {size:N0} ...";
                SetStatus($"Prueba de ordenamiento en ejecución para n = {size:N0}.");
                results[i] = await Task.Run(() => SortBenchmark.Run(size, repetitions, includeQuadratic, criterion));
                if (IsDisposed)
                {
                    return;   // the window was closed while the benchmark was running
                }

                SortBenchmarkResult r = results[i];
                string insertionMs = r.Insertion is null ? "-" : r.Insertion.Milliseconds.ToString("N1");
                string insertionCmp = r.Insertion is null ? "-" : r.Insertion.Comparisons.ToString("N0");
                _lvSortBench.Items.Add(Ui.Row(r, r.Size.ToString("N0"), r.Quick.Milliseconds.ToString("N2"),
                    r.Merge.Milliseconds.ToString("N2"), insertionMs, r.Quick.Comparisons.ToString("N0"),
                    r.Merge.Comparisons.ToString("N0"), insertionCmp, r.QuickMaxDepth.ToString()));
                _sortChart.SetResults(results[..(i + 1)]);
            }

            _sortResults = results;
            _lblSortBenchmark.Text = $"Terminado ({PackageComparers.Describe(criterion)}). Tiempos: mediana de {repetitions} repeticiones.";
            SetStatus("Prueba de ordenamiento terminada.");
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or OutOfMemoryException)
        {
            SetStatus("Error: " + ex.Message);
            MessageBox.Show(this, ex.Message, "Prueba de ordenamiento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnSortBenchmark.Enabled = true;
                btnSortCatalog.Enabled = true;
                btnSortExport.Enabled = true;
            }
        }
    }

    /// <summary>Guarda los resultados de la prueba de ordenamiento en un archivo CSV.</summary>
    private void SaveSortBenchmark()
    {
        if (_sortResults.Length == 0)
        {
            throw new InvalidOperationException("Primero ejecuta la prueba de ordenamiento.");
        }

        using SaveFileDialog dialog = new()
        {
            Title = "Guardar resultados de ordenamiento",
            Filter = "CSV (*.csv)|*.csv",
            FileName = "resultados_ordenamiento.csv"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            File.WriteAllText(dialog.FileName, SortBenchmark.ToCsv(_sortResults), Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException("No se pudo guardar el archivo: " + ex.Message);
        }

        SetStatus("Resultados guardados en " + dialog.FileName);
    }
}
