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
    public DistributionNode AddNode(string name, NodeType type, string zipCode = "")
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("El nombre del nodo es obligatorio.");
        }

        string zip = zipCode?.Trim() ?? string.Empty;
        if (zip.Length > 0)
        {
            if (!DistributionNode.IsValidZip(zip))
            {
                throw new ArgumentException("El código postal del nodo debe tener exactamente 5 dígitos.");
            }

            DistributionNode? owner = FindByZip(zip);
            if (owner is not null)
            {
                throw new InvalidOperationException($"El C.P. {zip} ya pertenece al nodo {owner.Code} ({owner.Name}).");
            }
        }

        DistributionNode node = new(_nodes.Count, name.Trim(), type, zip);
        _nodes.Add(node);
        return node;
    }

    /// <summary>Finds the node that owns a ZIP code (linear search), or null when no node has it.</summary>
    public DistributionNode? FindByZip(string? zipCode)
    {
        if (string.IsNullOrWhiteSpace(zipCode))
        {
            return null;
        }

        string zip = zipCode.Trim();
        for (int i = 0; i < _nodes.Count; i++)
        {
            if (_nodes[i].ZipCode == zip)
            {
                return _nodes[i];
            }
        }

        return null;
    }

    /// <summary>True when the ZIP code belongs to a delivery node, i.e. the company delivers there.</summary>
    public bool HasCoverage(string? zipCode)
    {
        DistributionNode? node = FindByZip(zipCode);
        return node is not null && node.Type == NodeType.DeliveryAddress;
    }

    /// <summary>First central warehouse of the network (the departure point of every delivery route), or null.</summary>
    public DistributionNode? FindCentralWarehouse()
    {
        for (int i = 0; i < _nodes.Count; i++)
        {
            if (_nodes[i].Type == NodeType.CentralWarehouse)
            {
                return _nodes[i];
            }
        }

        return null;
    }

    /// <summary>Delivery nodes (the service zones the company covers), in creation order.</summary>
    public DistributionNode[] GetDeliveryZones()
    {
        int count = 0;
        for (int i = 0; i < _nodes.Count; i++)
        {
            if (_nodes[i].Type == NodeType.DeliveryAddress && _nodes[i].ZipCode.Length > 0)
            {
                count++;
            }
        }

        DistributionNode[] zones = new DistributionNode[count];
        int k = 0;
        for (int i = 0; i < _nodes.Count; i++)
        {
            if (_nodes[i].Type == NodeType.DeliveryAddress && _nodes[i].ZipCode.Length > 0)
            {
                zones[k] = _nodes[i];
                k++;
            }
        }

        return zones;
    }

    /// <summary>Name of the zone of a ZIP code without the "Entrega - " prefix ("Col. Centro"), or the ZIP code itself when no node owns it.</summary>
    public string ZoneName(string? zipCode)
    {
        DistributionNode? node = FindByZip(zipCode);
        if (node is null)
        {
            return zipCode ?? string.Empty;
        }

        string name = node.Name;
        const string prefix = "Entrega - ";
        return name.StartsWith(prefix, StringComparison.Ordinal) ? name.Substring(prefix.Length) : name;
    }

    /// <summary>Short text for a ZIP code: "25000 (Col. Centro)" when a node owns it, otherwise just the ZIP code.</summary>
    public string DescribeZip(string? zipCode)
    {
        DistributionNode? node = FindByZip(zipCode);
        return node is null ? zipCode ?? string.Empty : $"{node.ZipCode} ({ZoneName(zipCode)})";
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
