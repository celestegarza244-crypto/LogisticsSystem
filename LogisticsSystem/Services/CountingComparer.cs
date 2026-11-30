namespace LogisticsSystem.Services;

/// <summary>Wraps a comparer and counts how many comparisons the sorting algorithm performs.</summary>
public sealed class CountingComparer<T> : IComparer<T>
{
    private readonly IComparer<T> _inner;

    /// <summary>Creates the counting wrapper.</summary>
    public CountingComparer(IComparer<T> inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        _inner = inner;
    }

    /// <summary>Number of comparisons since creation.</summary>
    public long Count { get; private set; }

    /// <inheritdoc />
    public int Compare(T? x, T? y)
    {
        Count++;
        return _inner.Compare(x, y);
    }
}
