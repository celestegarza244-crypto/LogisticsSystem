namespace LogisticsSystem.DataStructures;

/// <summary>
/// Reception buffer with a fixed capacity. Memory use is constant and predictable,
/// and an overflow is reported as soon as the array is full.
/// </summary>
/// <typeparam name="T">Type of the stored elements.</typeparam>
public sealed class StaticBuffer<T> : CircularBuffer<T>
{
    /// <summary>Creates a buffer that can never hold more than <paramref name="capacity"/> elements.</summary>
    public StaticBuffer(int capacity) : base(capacity) { }

    /// <inheritdoc />
    public override string Kind => "Estático";

    /// <inheritdoc />
    protected override bool MakeRoom() => false;
}
