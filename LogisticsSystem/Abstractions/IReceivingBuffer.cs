namespace LogisticsSystem.Abstractions;

/// <summary>
/// Contrato abstracto del buffer de recepción que almacena elementos en orden de llegada (FIFO).
/// </summary>
/// <typeparam name="T">Tipo de los elementos almacenados.</typeparam>
public interface IReceivingBuffer<T>
{
    /// <summary>Tipo legible del buffer ("Estático" o "Dinámico").</summary>
    string Kind { get; }

    /// <summary>Cantidad de elementos almacenados actualmente.</summary>
    int Count { get; }

    /// <summary>Capacidad actual de espacios reservados.</summary>
    int Capacity { get; }

    /// <summary>True cuando no hay elementos.</summary>
    bool IsEmpty { get; }

    /// <summary>True cuando ya no puede aceptar más elementos.</summary>
    bool IsFull { get; }

    /// <summary>Memoria estimada en bytes del arreglo interno (referencias más encabezado).</summary>
    long EstimatedMemoryBytes { get; }

    /// <summary>Agrega un elemento al final. Devuelve false (desbordamiento) si no hay espacio.</summary>
    bool TryEnqueue(T item);

    /// <summary>Extrae y devuelve el elemento más antiguo. Lanza excepción si está vacío.</summary>
    T Dequeue();

    /// <summary>Devuelve el elemento más antiguo sin extraerlo. Lanza excepción si está vacío.</summary>
    T Peek();

    /// <summary>Elimina un elemento específico conservando el orden del resto. Devuelve false si no existe.</summary>
    bool Remove(T item);

    /// <summary>Devuelve una copia ordenada del elemento más antiguo al más reciente.</summary>
    T[] ToArray();
}
