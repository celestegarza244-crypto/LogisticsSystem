namespace LogisticsSystem.Abstractions;

/// <summary>
/// Contrato abstracto de una pila LIFO (último en entrar, primero en salir).
/// </summary>
/// <typeparam name="T">Tipo de los elementos almacenados.</typeparam>
public interface IStack<T>
{
    /// <summary>Cantidad de elementos almacenados actualmente.</summary>
    int Count { get; }

    /// <summary>True cuando la pila está vacía.</summary>
    bool IsEmpty { get; }

    /// <summary>Coloca un elemento en el tope de la pila.</summary>
    void Push(T item);

    /// <summary>Extrae y devuelve el elemento del tope. Lanza excepción si la pila está vacía.</summary>
    T Pop();

    /// <summary>Devuelve el elemento del tope sin extraerlo. Lanza excepción si la pila está vacía.</summary>
    T Peek();

    /// <summary>Vacía todos los elementos de la pila.</summary>
    void Clear();

    /// <summary>Devuelve una copia de los elementos ordenados del tope hacia la base.</summary>
    T[] ToArray();
}
