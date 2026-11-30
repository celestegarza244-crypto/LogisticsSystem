namespace LogisticsSystem.Models;

/// <summary>
/// Weighted road that leaves a node. Edges of a node form a singly linked list (adjacency list).
/// </summary>
public sealed class RoadEdge
{
    /// <summary>Creates an edge that is linked in front of <paramref name="next"/>.</summary>
    public RoadEdge(DistributionNode target, double distanceKm, RoadEdge? next)
    {
        Target = target;
        DistanceKm = distanceKm;
        Next = next;
    }

    /// <summary>Destination vertex.</summary>
    public DistributionNode Target { get; }

    /// <summary>Weight of the edge in kilometers.</summary>
    public double DistanceKm { get; }

    /// <summary>Next outgoing edge of the same origin node.</summary>
    public RoadEdge? Next { get; }
}
