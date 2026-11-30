using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Weighted graph of the logistics network (adjacency lists). Phase 2 provides the vertices and edges;
/// the shortest-path algorithm lives in <see cref="DijkstraRouter"/> (Phase 5) and reads this graph.
/// </summary>
public sealed class DistributionNetwork
{
    private readonly DynamicArray<DistributionNode> _nodes = new();

    /// <summary>Number of vertices.</summary>
    public int NodeCount => _nodes.Count;

    /// <summary>Number of directed edges.</summary>
    public int EdgeCount { get; private set; }

    /// <summary>Adds a vertex and returns it.</summary>
    public DistributionNode AddNode(string name, NodeType type)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("El nombre del nodo es obligatorio.");
        }

        DistributionNode node = new(_nodes.Count, name.Trim(), type);
        _nodes.Add(node);
        return node;
    }

    /// <summary>Gets a vertex by its zero-based index.</summary>
    public DistributionNode GetNode(int index) => _nodes[index];

    /// <summary>Returns all vertices.</summary>
    public DistributionNode[] GetNodes() => _nodes.ToArray();

    /// <summary>Adds a road between two nodes; optionally in both directions.</summary>
    public void AddRoad(int fromIndex, int toIndex, double distanceKm, bool bidirectional)
    {
        DistributionNode from = _nodes[fromIndex];
        DistributionNode to = _nodes[toIndex];
        if (from.HasEdgeTo(to) || (bidirectional && to.HasEdgeTo(from)))
        {
            throw new InvalidOperationException($"Ya existe un camino entre {from.Code} y {to.Code}.");
        }

        from.AddEdge(to, distanceKm);
        EdgeCount++;
        if (bidirectional)
        {
            to.AddEdge(from, distanceKm);
            EdgeCount++;
        }
    }
}
