namespace LogisticsSystem.DataStructures;

/// <summary>
/// Buffer de recepción que duplica su arreglo al llenarse (O(1) amortizado)
/// hasta alcanzar un límite máximo de seguridad.
/// </summary>
/// <typeparam name="T">Tipo de los elementos almacenados.</typeparam>
public sealed class DynamicBuffer<T> : CircularBuffer<T>
{
    private readonly int _maxCapacity;

    /// <summary>Crea un buffer con capacidad expansible.</summary>
    /// <param name="initialCapacity">Capacidad inicial de espacios.</param>
    /// <param name="maxCapacity">Límite máximo; al alcanzarlo se rechazan nuevos elementos.</param>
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

    /// <summary>Límite máximo de espacios permitidos.</summary>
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
