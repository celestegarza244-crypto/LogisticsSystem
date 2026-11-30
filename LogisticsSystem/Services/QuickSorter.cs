using LogisticsSystem.Abstractions;

namespace LogisticsSystem.Services;

/// <summary>
/// QuickSort written from scratch (Phase 6). Three measures avoid the quadratic worst case in practice:
/// <list type="number">
/// <item>the pivot is the median of three (first, middle, last element);</item>
/// <item>the recursion goes into the SMALLER partition and the larger one is processed by the loop,
/// so the call stack never exceeds O(log n) frames;</item>
/// <item>partitions of 16 elements or fewer are finished with insertion sort.</item>
/// </list>
/// It is not stable, so package comparers break ties by tracking number to obtain a total order.
/// </summary>
public sealed class QuickSorter : ISortAlgorithm
{
    private const int InsertionThreshold = 16;

    /// <inheritdoc />
    public string Name => "QuickSort";

    /// <inheritdoc />
    public string Complexity => "O(n log n) promedio, O(n²) peor caso, O(log n) de pila";

    /// <summary>Deepest recursion reached by the last call to <see cref="Sort{T}"/> (instance is not thread-safe).</summary>
    public int MaxDepth { get; private set; }

    /// <inheritdoc />
    public void Sort<T>(T[] data, IComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(comparer);

        MaxDepth = 0;
        SortRange(data, 0, data.Length - 1, comparer, 1);
    }

    private void SortRange<T>(T[] items, int low, int high, IComparer<T> comparer, int depth)
    {
        if (depth > MaxDepth)
        {
            MaxDepth = depth;
        }

        while (high - low + 1 > InsertionThreshold)
        {
            int p = Partition(items, low, high, comparer);
            if (p - low < high - p)
            {
                SortRange(items, low, p - 1, comparer, depth + 1);   // recursion on the smaller part
                low = p + 1;                                          // loop on the larger one
            }
            else
            {
                SortRange(items, p + 1, high, comparer, depth + 1);
                high = p - 1;
            }
        }

        SortSupport.InsertionSortRange(items, low, high, comparer);
    }

    /// <summary>Hoare-style partition with median-of-three pivot. Returns the final position of the pivot.</summary>
    private static int Partition<T>(T[] items, int low, int high, IComparer<T> comparer)
    {
        int middle = low + (high - low) / 2;
        if (comparer.Compare(items[middle], items[low]) < 0)
        {
            SortSupport.Swap(items, middle, low);
        }

        if (comparer.Compare(items[high], items[low]) < 0)
        {
            SortSupport.Swap(items, high, low);
        }

        if (comparer.Compare(items[high], items[middle]) < 0)
        {
            SortSupport.Swap(items, high, middle);
        }

        // Now items[low] <= items[middle] <= items[high]: both ends act as sentinels for the scans.
        SortSupport.Swap(items, middle, high - 1);
        T pivot = items[high - 1];

        int i = low;
        int j = high - 1;
        while (true)
        {
            while (comparer.Compare(items[++i], pivot) < 0)
            {
            }

            while (comparer.Compare(items[--j], pivot) > 0)
            {
            }

            if (i >= j)
            {
                break;
            }

            SortSupport.Swap(items, i, j);
        }

        SortSupport.Swap(items, i, high - 1);
        return i;
    }
}
