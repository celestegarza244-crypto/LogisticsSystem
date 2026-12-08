namespace LogisticsSystem.Models;

/// <summary>A vertex of the logistics network (warehouse, collection center or delivery address).</summary>
public sealed class DistributionNode
{
    private RoadEdge? _firstEdge;

    /// <summary>Creates a node.</summary>
    public DistributionNode(int index, string name, NodeType type, string zipCode = "")
    {
        Index = index;
        Code = $"N{index + 1:00}";
        Name = name;
        Type = type;
        ZipCode = zipCode ?? string.Empty;
    }

    /// <summary>
    /// ZIP code (5 digits) served by the node, or an empty text when it has none. Delivery nodes use it as the
    /// service zone: a package whose destination ZIP equals this code is delivered at this node.
    /// </summary>
    public string ZipCode { get; }

    /// <summary>Zero-based position of the node in the network (usable as matrix or array index).</summary>
    public int Index { get; }

    /// <summary>Short code (N01, N02...).</summary>
    public string Code { get; }

    /// <summary>Descriptive name.</summary>
    public string Name { get; }

    /// <summary>Kind of vertex.</summary>
    public NodeType Type { get; }

    /// <summary>Number of outgoing roads.</summary>
    public int EdgeCount { get; private set; }

    /// <summary>Head of the adjacency list.</summary>
    public RoadEdge? FirstEdge => _firstEdge;

    /// <summary>True when there is already a road from this node to <paramref name="target"/>.</summary>
    public bool HasEdgeTo(DistributionNode target)
    {
        for (RoadEdge? e = _firstEdge; e is not null; e = e.Next)
        {
            if (ReferenceEquals(e.Target, target))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Adds an outgoing road in O(1) by inserting it at the head of the list.</summary>
    public void AddEdge(DistributionNode target, double distanceKm)
    {
        ArgumentNullException.ThrowIfNull(target);
        if (ReferenceEquals(target, this))
        {
            throw new ArgumentException("Un nodo no puede tener un camino hacia sí mismo.");
        }

        // "!(x > 0)" also rejects NaN, and IsFinite rejects +/-Infinity: both break Dijkstra's precondition.
        if (!double.IsFinite(distanceKm) || distanceKm <= 0)
        {
            throw new ArgumentException("La distancia debe ser un número finito mayor que 0 km.");
        }

        if (HasEdgeTo(target))
        {
            throw new InvalidOperationException($"Ya existe un camino de {Code} a {target.Code}.");
        }

        _firstEdge = new RoadEdge(target, distanceKm, _firstEdge);
        EdgeCount++;
    }

    /// <summary>Returns the outgoing roads in the order of the list.</summary>
    public RoadEdge[] GetEdges()
    {
        RoadEdge[] edges = new RoadEdge[EdgeCount];
        int i = 0;
        for (RoadEdge? e = _firstEdge; e is not null; e = e.Next)
        {
            edges[i] = e;
            i++;
        }

        return edges;
    }

    /// <inheritdoc />
    public override string ToString() => $"{Code} {Name}";

    /// <summary>True when the text is exactly 5 digits.</summary>
    public static bool IsValidZip(string? zip)
    {
        if (zip is null || zip.Length != 5)
        {
            return false;
        }

        foreach (char c in zip)
        {
            if (c < '0' || c > '9')
            {
                return false;
            }
        }

        return true;
    }
}
