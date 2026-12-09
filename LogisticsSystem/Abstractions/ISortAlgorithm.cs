namespace LogisticsSystem.Abstractions;

/// <summary>
/// Contrato abstracto de un algoritmo de ordenamiento interno en memoria (Fase 6).
/// Recibe el criterio mediante <see cref="IComparer{T}"/> para ordenar por peso, C.P. o urgencia sin cambiar el algoritmo.
/// </summary>
public interface ISortAlgorithm
{
    /// <summary>Nombre corto del algoritmo.</summary>
    string Name { get; }

    /// <summary>Complejidad teórica de tiempo y espacio para reportes.</summary>
    string Complexity { get; }

    /// <summary>Ordena el arreglo en orden no decreciente según el comparador.</summary>
    /// <exception cref="ArgumentNullException">El arreglo o el comparador es nulo.</exception>
    void Sort<T>(T[] data, IComparer<T> comparer);
}
