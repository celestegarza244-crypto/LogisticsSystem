namespace LogisticsSystem.Services;

/// <summary>Envuelve un comparador y cuenta cuántas comparaciones realiza un algoritmo de ordenamiento.</summary>
public sealed class CountingComparer<T> : IComparer<T>
{
    private readonly IComparer<T> _inner;

    /// <summary>Crea el comparador contador.</summary>
    public CountingComparer(IComparer<T> inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        _inner = inner;
    }

    /// <summary>Total de comparaciones acumuladas desde su creación.</summary>
    public long Count { get; private set; }

    /// <inheritdoc />
    public int Compare(T? x, T? y)
    {
        Count++;
        return _inner.Compare(x, y);
    }
}
