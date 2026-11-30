using System.Diagnostics;
using System.Globalization;
using System.Text;
using LogisticsSystem.Abstractions;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>Time and comparisons measured for one algorithm and one size.</summary>
public sealed record SortMeasure(string Algorithm, double Milliseconds, long Comparisons);

/// <summary>Measurements obtained for one batch size.</summary>
public sealed record SortBenchmarkResult(
    int Size,
    int Repetitions,
    SortCriterion Criterion,
    SortMeasure Quick,
    SortMeasure Merge,
    SortMeasure? Insertion,
    int QuickMaxDepth);

/// <summary>
/// Automated benchmark of the sorting algorithms over batches of real <see cref="Package"/> objects.
/// Times are wall-clock milliseconds measured with <see cref="Stopwatch"/> on a single thread
/// (so they equal CPU time); the median of several repetitions is reported. Comparisons are counted in a
/// separate run and do not depend on the machine.
/// </summary>
public static class SortBenchmark
{
    /// <summary>Sizes required by the project guide.</summary>
    public static readonly int[] OfficialSizes = { 10_000, 50_000, 100_000 };

    /// <summary>Runs QuickSort, MergeSort and (optionally) InsertionSort for one size.</summary>
    /// <param name="size">Number of packages in the batch.</param>
    /// <param name="repetitions">Timed repetitions for the O(n log n) algorithms (InsertionSort uses one).</param>
    /// <param name="includeQuadratic">Whether to measure the O(n²) baseline (takes seconds with 100,000).</param>
    /// <param name="criterion">Ordering criterion.</param>
    /// <param name="seed">Random seed: the same seed produces the same batch.</param>
    public static SortBenchmarkResult Run(int size, int repetitions, bool includeQuadratic,
        SortCriterion criterion, int seed = 2026)
    {
        if (size < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(size));
        }

        if (repetitions < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(repetitions));
        }

        Package[] source = GeneratePackages(size, new Random(seed));
        IComparer<Package> comparer = PackageComparers.For(criterion);

        QuickSorter quick = new();
        SortMeasure quickMeasure = Measure(quick, source, comparer, repetitions);
        int quickDepth = quick.MaxDepth;
        SortMeasure mergeMeasure = Measure(new MergeSorter(), source, comparer, repetitions);
        SortMeasure? insertionMeasure = includeQuadratic ? Measure(new InsertionSorter(), source, comparer, 1) : null;

        return new SortBenchmarkResult(size, repetitions, criterion, quickMeasure, mergeMeasure, insertionMeasure, quickDepth);
    }

    /// <summary>Generates a reproducible batch: weight 0.5-30 kg, random 5-digit ZIP, 25 % Express.</summary>
    public static Package[] GeneratePackages(int size, Random random)
    {
        Package[] packages = new Package[size];
        for (int i = 0; i < size; i++)
        {
            double weight = Math.Round(0.5 + random.NextDouble() * 29.5, 1);
            string zip = random.Next(0, 100_000).ToString("00000");
            ServiceType service = random.Next(4) == 0 ? ServiceType.Express : ServiceType.Standard;
            PackageDraft draft = new(weight, 20, 20, 20, zip, service);
            packages[i] = new Package("MX" + (1_000_000_000L + i).ToString(CultureInfo.InvariantCulture), draft, null);
        }

        return packages;
    }

    /// <summary>Formats the results as CSV (one row per algorithm and size) to build charts in a spreadsheet.</summary>
    public static string ToCsv(SortBenchmarkResult[] results)
    {
        StringBuilder csv = new();
        csv.AppendLine("Algoritmo,N,Criterio,Repeticiones,TiempoMs,Comparaciones");
        foreach (SortBenchmarkResult r in results)
        {
            AppendRow(csv, r, r.Quick);
            AppendRow(csv, r, r.Merge);
            if (r.Insertion is not null)
            {
                AppendRow(csv, r, r.Insertion);
            }
        }

        return csv.ToString();
    }

    private static void AppendRow(StringBuilder csv, SortBenchmarkResult r, SortMeasure m)
    {
        csv.Append(m.Algorithm).Append(',')
           .Append(r.Size.ToString(CultureInfo.InvariantCulture)).Append(',')
           .Append(r.Criterion).Append(',')
           .Append(r.Repetitions.ToString(CultureInfo.InvariantCulture)).Append(',')
           .Append(m.Milliseconds.ToString("0.###", CultureInfo.InvariantCulture)).Append(',')
           .Append(m.Comparisons.ToString(CultureInfo.InvariantCulture)).AppendLine();
    }

    private static SortMeasure Measure(ISortAlgorithm algorithm, Package[] source, IComparer<Package> comparer, int repetitions)
    {
        // Warm-up on a small copy so that the JIT compilation does not distort the first measurement.
        Package[] warmUp = new Package[Math.Min(source.Length, 2000)];
        Array.Copy(source, warmUp, warmUp.Length);
        algorithm.Sort(warmUp, comparer);

        double[] times = new double[repetitions];
        for (int r = 0; r < repetitions; r++)
        {
            Package[] copy = (Package[])source.Clone();
            long start = Stopwatch.GetTimestamp();
            algorithm.Sort(copy, comparer);
            times[r] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;

            if (!SortSupport.IsSorted(copy, comparer))   // outside the timed section
            {
                throw new InvalidOperationException($"Sort integrity check failed: {algorithm.Name} left the batch unsorted.");
            }
        }

        CountingComparer<Package> counter = new(comparer);
        algorithm.Sort((Package[])source.Clone(), counter);
        return new SortMeasure(algorithm.Name, Median(times), counter.Count);
    }

    private static double Median(double[] values)
    {
        double[] sorted = (double[])values.Clone();
        for (int i = 1; i < sorted.Length; i++)   // insertion sort: only a few repetitions
        {
            double current = sorted[i];
            int j = i - 1;
            while (j >= 0 && sorted[j] > current)
            {
                sorted[j + 1] = sorted[j];
                j--;
            }

            sorted[j + 1] = current;
        }

        int middle = sorted.Length / 2;
        return sorted.Length % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2.0;
    }
}
