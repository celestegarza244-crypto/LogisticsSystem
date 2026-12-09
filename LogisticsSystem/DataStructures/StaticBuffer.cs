namespace LogisticsSystem.DataStructures;

/// <summary>
/// Buffer de recepción de capacidad fija. Usa memoria constante y reporta desbordamiento al llenarse.
/// </summary>
/// <typeparam name="T">Tipo de los elementos almacenados.</typeparam>
public sealed class StaticBuffer<T> : CircularBuffer<T>
{
    /// <summary>Crea un buffer con un límite fijo de <paramref name="capacity"/> elementos.</summary>
    public StaticBuffer(int capacity) : base(capacity) { }

    /// <inheritdoc />
    public override string Kind => "Estático";

    /// <inheritdoc />
    protected override bool MakeRoom() => false;
}
