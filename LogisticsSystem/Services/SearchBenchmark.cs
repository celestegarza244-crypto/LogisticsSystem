using System.Diagnostics;
using LogisticsSystem.Abstractions;
using LogisticsSystem.DataStructures;

namespace LogisticsSystem.Services;

/// <summary>Measurements obtained for one data-set size.</summary>
public sealed record SearchBenchmarkResult(
    int Size,
    int Searches,
    double SequentialMicros,
    double BstMicros,
    double HashMicros,
    double SequentialComparisons,
    double BstComparisons,
    double HashComparisons,
    double BstInsertMs,
    double HashInsertMs,
    int BstHeight,
    double HashLoadFactor);

/// <summary>
/// Compares the average cost of a successful search in a sequential list, a BST and a hash table.
/// Times are measured with <see cref="Stopwatch"/> on a single thread; "Micros" means microseconds per search.
/// </summary>
public static class SearchBenchmark
{
    /// <summary>Runs the benchmark for one size with random, unique tracking numbers.</summary>
    public static SearchBenchmarkResult Run(int size, int searches, int seed = 2026)
    {
        Random random = new(seed);
        string[] keys = GenerateKeys(size, random);

        SequentialIndex<int> sequential = new();
        BinarySearchTree<int> bst = new();
        ChainedHashTable<int> hash = new();

        for (int i = 0; i < size; i++)
        {
            sequential.Append(keys[i], i);
        }

        double bstInsertMs = TimeInsert(bst, keys);
        double hashInsertMs = TimeInsert(hash, keys);

        string[] probes = new string[searches];
        for (int i = 0; i < searches; i++)
        {
            probes[i] = keys[random.Next(size)];
        }

        // Warm-up so that the JIT compilation does not distort the first measurement.
        Measure(sequential, probes, 1, out _);
        Measure(bst, probes, 5, out _);
        Measure(hash, probes, 5, out _);

        double seqMicros = Measure(sequential, probes, 1, out double seqComparisons);
        double bstMicros = Measure(bst, probes, 50, out double bstComparisons);
        double hashMicros = Measure(hash, probes, 50, out double hashComparisons);

        return new SearchBenchmarkResult(size, searches, seqMicros, bstMicros, hashMicros,
            seqComparisons, bstComparisons, hashComparisons, bstInsertMs, hashInsertMs,
            bst.Height, hash.LoadFactor);
    }

    private static string[] GenerateKeys(int size, Random random)
    {
        int[] permutation = new int[size];
        for (int i = 0; i < size; i++)
        {
            permutation[i] = i;
        }

        for (int i = size - 1; i > 0; i--)   // Fisher-Yates shuffle
        {
            int j = random.Next(i + 1);
            (permutation[i], permutation[j]) = (permutation[j], permutation[i]);
        }

        string[] keys = new string[size];
        for (int i = 0; i < size; i++)
        {
            keys[i] = "MX" + ((long)permutation[i] * 9973L + 1_000_000_000L).ToString();
        }

        return keys;
    }

    private static double TimeInsert(IIndex<int> index, string[] keys)
    {
        long start = Stopwatch.GetTimestamp();
        for (int i = 0; i < keys.Length; i++)
        {
            index.Insert(keys[i], i);
        }

        return Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    }

    private static double Measure(IIndex<int> index, string[] probes, int repeats, out double avgComparisons)
    {
        index.ResetComparisons();
        int found = 0;
        long start = Stopwatch.GetTimestamp();
        for (int r = 0; r < repeats; r++)
        {
            for (int i = 0; i < probes.Length; i++)
            {
                if (index.TryGet(probes[i], out _))
                {
                    found++;
                }
            }
        }

        double micros = Stopwatch.GetElapsedTime(start).TotalMilliseconds * 1000.0;
        long totalSearches = (long)probes.Length * repeats;
        if (found != totalSearches)
        {
            throw new InvalidOperationException("Benchmark integrity check failed: a key was not found.");
        }

        avgComparisons = (double)index.Comparisons / totalSearches;
        return micros / totalSearches;
    }
}
