using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Reconstrucción recursiva de la ruta mínima (Fase 5) siguiendo el arreglo de predecesores de Dijkstra
/// en tiempo O(k), donde k es el número de nodos de la ruta.
/// </summary>
/// <remarks>
/// Valida primero la cadena de forma iterativa para rechazar ciclos o índices inválidos y cambia a un ciclo
/// iterativo solo si la ruta supera <see cref="MaxRecursiveDepth"/> nodos para evitar desbordamiento de pila.
/// </remarks>
public static class PathReconstructor
{
    /// <summary>Longitud máxima de ruta reconstruida recursivamente antes de usar respaldo iterativo.</summary>
    public const int MaxRecursiveDepth = 1_000;

    /// <summary>
    /// Devuelve los nodos desde el origen (predecesor -1) hasta <paramref name="destinationIndex"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">La cadena de predecesores contiene un ciclo o índice inválido.</exception>
    public static DistributionNode[] Reconstruct(DistributionNetwork network, int[] previous, int destinationIndex)
    {
        ArgumentNullException.ThrowIfNull(network);
        ArgumentNullException.ThrowIfNull(previous);
        if ((uint)destinationIndex >= (uint)previous.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(destinationIndex));
        }

        int length = CountChain(previous, destinationIndex);
        int[] ordered = new int[length];
        if (length <= MaxRecursiveDepth)
        {
            DynamicArray<int> indices = new(length);
            Build(previous, destinationIndex, indices);
            for (int i = 0; i < length; i++)
            {
                ordered[i] = indices[i];
            }
        }
        else
        {
            FillIteratively(previous, destinationIndex, ordered);
        }

        DistributionNode[] path = new DistributionNode[length];
        for (int i = 0; i < length; i++)
        {
            path[i] = network.GetNode(ordered[i]);
        }

        return path;
    }

    /// <summary>Cuenta los nodos desde destino hasta origen rechazando ciclos e índices inválidos. O(k).</summary>
    private static int CountChain(int[] previous, int destinationIndex)
    {
        int length = 0;
        int current = destinationIndex;
        while (current != -1)
        {
            if (length >= previous.Length)
            {
                throw new InvalidOperationException("La cadena de predecesores es inválida (contiene un ciclo).");
            }

            length++;
            int before = previous[current];
            if (before < -1 || before >= previous.Length)
            {
                throw new InvalidOperationException("La cadena de predecesores es inválida (índice fuera de rango).");
            }

            current = before;
        }

        return length;
    }

    /// <summary>Paso recursivo: primero agrega los predecesores y al volver agrega el nodo actual.</summary>
    private static void Build(int[] previous, int current, DynamicArray<int> indices)
    {
        int before = previous[current];
        if (before != -1)
        {
            Build(previous, before, indices); // caso base: el origen no tiene predecesor
        }

        indices.Add(current);
    }

    /// <summary>Respaldo iterativo para rutas muy largas: llena el arreglo desde el destino hacia atrás.</summary>
    private static void FillIteratively(int[] previous, int destinationIndex, int[] ordered)
    {
        int current = destinationIndex;
        for (int i = ordered.Length - 1; i >= 0; i--)
        {
            ordered[i] = current;
            current = previous[current];
        }
    }
}
