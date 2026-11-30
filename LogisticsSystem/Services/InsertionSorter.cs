using LogisticsSystem.Abstractions;

namespace LogisticsSystem.Services;

/// <summary>Straight insertion sort: quadratic baseline used to contrast with the O(n log n) algorithms.</summary>
public sealed class InsertionSorter : ISortAlgorithm
{
    /// <inheritdoc />
    public string Name => "InsertionSort";

    /// <inheritdoc />
    public string Complexity => "O(n²) promedio y peor caso, O(n) mejor caso";

    /// <inheritdoc />
    public void Sort<T>(T[] data, IComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(comparer);

        SortSupport.InsertionSortRange(data, 0, data.Length - 1, comparer);
    }
}
