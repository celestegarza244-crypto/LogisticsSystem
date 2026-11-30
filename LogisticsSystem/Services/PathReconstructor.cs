using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Recursive reconstruction of the minimum path (Phase 5). The predecessor array produced by Dijkstra is followed
/// backwards from the destination; the recursion unwinds forwards, so the nodes are appended from origin to destination.
/// Time O(k) and recursion depth k, where k is the number of nodes of the route (not of the whole network).
/// </summary>
public static class PathReconstructor
{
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

        DynamicArray<int> indices = new();
        Build(previous, destinationIndex, indices, 0);

        DistributionNode[] path = new DistributionNode[indices.Count];
        for (int i = 0; i < path.Length; i++)
        {
            path[i] = network.GetNode(indices[i]);
        }

        return path;
    }

    /// <summary>Recursive step: first the predecessors (origin side), then the current node.</summary>
    private static void Build(int[] previous, int current, DynamicArray<int> indices, int depth)
    {
        if (depth >= previous.Length)
        {
            throw new InvalidOperationException("La cadena de predecesores es inválida (contiene un ciclo).");
        }

        int before = previous[current];
        if (before < -1 || before >= previous.Length)
        {
            throw new InvalidOperationException("La cadena de predecesores es inválida (índice fuera de rango).");
        }

        if (before != -1)
        {
            Build(previous, before, indices, depth + 1); // base case: the origin has no predecessor
        }

        indices.Add(current);
    }
}
