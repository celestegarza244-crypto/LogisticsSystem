namespace LogisticsSystem.Abstractions;

/// <summary>
/// Abstract contract of an internal (in-memory) sorting algorithm (Phase 6).
/// The ordering criterion is supplied as an <see cref="IComparer{T}"/>, so the same algorithm sorts
/// packages by weight, ZIP code or urgency without changing its code.
/// </summary>
public interface ISortAlgorithm
{
    /// <summary>Short name of the algorithm.</summary>
    string Name { get; }

    /// <summary>Theoretical time and space complexity, for reports.</summary>
    string Complexity { get; }

    /// <summary>Sorts the array in place in non-decreasing order according to the comparer.</summary>
    /// <exception cref="ArgumentNullException">The array or the comparer is null.</exception>
    void Sort<T>(T[] data, IComparer<T> comparer);
}
