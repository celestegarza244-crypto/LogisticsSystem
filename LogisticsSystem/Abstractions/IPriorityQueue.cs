namespace LogisticsSystem.Abstractions;

/// <summary>
/// Contrato abstracto de una cola de prioridad. El elemento considerado "menor"
/// (<see cref="IComparable{T}.CompareTo"/> &lt; 0) sale primero.
/// </summary>
/// <typeparam name="T">Tipo de los elementos almacenados.</typeparam>
public interface IPriorityQueue<T> where T : IComparable<T>
{
    /// <summary>Cantidad de elementos almacenados actualmente.</summary>
    int Count { get; }

    /// <summary>True cuando la cola no tiene elementos.</summary>
    bool IsEmpty { get; }

    /// <summary>Inserta un elemento en la cola.</summary>
    void Enqueue(T item);

    /// <summary>Extrae y devuelve el elemento de mayor prioridad. Lanza excepción si está vacía.</summary>
    T Dequeue();

    /// <summary>Devuelve el elemento de mayor prioridad sin extraerlo. Lanza excepción si está vacía.</summary>
    T Peek();

    /// <summary>Elimina un elemento específico (usado en cancelaciones y deshacer). Devuelve false si no existe.</summary>
    bool Remove(T item);

    /// <summary>Vacía todos los elementos de la cola.</summary>
    void Clear();

    /// <summary>Devuelve una copia en orden de despacho (mayor prioridad primero) sin alterar la cola.</summary>
    T[] ToSortedArray();
}
