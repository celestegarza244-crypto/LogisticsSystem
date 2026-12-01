using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Recursive reconstruction of the minimum path (Phase 5). The predecessor array produced by Dijkstra is followed
/// backwards from the destination; the recursion unwinds forwards, so the nodes are appended from origin to destination.
/// Time O(k) and recursion depth k, where k is the number of nodes of the route (not of the whole network).
/// </summary>
/// <remarks>
/// Phase 7 hardening: the chain is validated first with an iterative pass (cycle and index checks, O(k) and no recursion).
/// A stack overflow cannot be caught in .NET, so routes longer than <see cref="MaxRecursiveDepth"/> nodes are rebuilt
/// with a loop instead of recursion. Every realistic route uses the recursive version required by the project guide.
/// </remarks>
public static class PathReconstructor
{
    /// <summary>Longest route (in nodes) that is rebuilt recursively; longer ones use the iterative fallback.</summary>
    public const int MaxRecursiveDepth = 1_000;

    /// <summary>
    /// Returns the nodes from the origin (the node whose predecessor is -1) to <paramref name="destinationIndex"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">The predecessor chain is corrupted (invalid index or cycle).</exception>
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

    /// <summary>Counts the nodes of the chain destination -> origin, rejecting cycles and invalid indices. O(k).</summary>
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

    /// <summary>Recursive step: first the predecessors (origin side), then the current node.</summary>
    private static void Build(int[] previous, int current, DynamicArray<int> indices)
    {
        int before = previous[current];
        if (before != -1)
        {
            Build(previous, before, indices); // base case: the origin has no predecessor
        }

        indices.Add(current);
    }

    /// <summary>Iterative fallback for very long routes: fills the array from the destination backwards.</summary>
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
