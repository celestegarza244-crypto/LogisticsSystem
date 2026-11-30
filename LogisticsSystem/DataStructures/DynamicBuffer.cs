namespace LogisticsSystem.DataStructures;

/// <summary>
/// Reception buffer that doubles its array when it becomes full (amortized O(1) insertion)
/// until a safety limit is reached. The limit prevents unbounded memory consumption.
/// </summary>
/// <typeparam name="T">Type of the stored elements.</typeparam>
public sealed class DynamicBuffer<T> : CircularBuffer<T>
{
    private readonly int _maxCapacity;

    /// <summary>Creates a growable buffer.</summary>
    /// <param name="initialCapacity">Starting number of slots.</param>
    /// <param name="maxCapacity">Hard limit; once reached, new elements are rejected.</param>
    public DynamicBuffer(int initialCapacity = 4, int maxCapacity = 100_000) : base(initialCapacity)
    {
        if (maxCapacity < initialCapacity)
        {
            throw new ArgumentOutOfRangeException(nameof(maxCapacity));
        }

        _maxCapacity = maxCapacity;
    }

    /// <inheritdoc />
    public override string Kind => "Dinámico";

    /// <summary>Hard limit of slots.</summary>
    public int MaxCapacity => _maxCapacity;

    /// <inheritdoc />
    public override bool IsFull => Count == Capacity && Capacity >= _maxCapacity;

    /// <inheritdoc />
    protected override bool MakeRoom()
    {
        if (Capacity >= _maxCapacity)
        {
            return false;
        }

        long doubled = (long)Capacity * 2;
        int newCapacity = (int)Math.Min(doubled, _maxCapacity);
        Resize(newCapacity);
        return true;
    }
}
