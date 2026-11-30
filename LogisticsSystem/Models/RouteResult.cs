namespace LogisticsSystem.Models;

/// <summary>Outcome of a shortest-path query: distances from the origin, the route and the optional trace.</summary>
public sealed class RouteResult
{
    private readonly double[] _distances;
    private readonly int[] _previous;

    /// <summary>Creates a result. Arrays are copied so the result is immutable.</summary>
    public RouteResult(
        DistributionNode origin,
        DistributionNode destination,
        double[] distances,
        int[] previous,
        DistributionNode[] path,
        DijkstraStep[] trace)
    {
        Origin = origin;
        Destination = destination;
        _distances = (double[])distances.Clone();
        _previous = (int[])previous.Clone();
        Path = (DistributionNode[])path.Clone();
        Trace = trace;
    }

    /// <summary>Origin node.</summary>
    public DistributionNode Origin { get; }

    /// <summary>Destination node.</summary>
    public DistributionNode Destination { get; }

    /// <summary>True when the destination can be reached from the origin.</summary>
    public bool Found => Path.Length > 0;

    /// <summary>Total distance of the route in km (infinity when there is no route).</summary>
    public double TotalKm => _distances[Destination.Index];

    /// <summary>Nodes of the route from origin to destination (empty when there is no route).</summary>
    public DistributionNode[] Path { get; }

    /// <summary>Step-by-step trace of the algorithm (empty when it was not requested).</summary>
    public DijkstraStep[] Trace { get; }

    /// <summary>Number of nodes of the network the distances refer to.</summary>
    public int NodeCount => _distances.Length;

    /// <summary>Minimum distance from the origin to the node with the given index (infinity if unreachable).</summary>
    public double DistanceTo(int nodeIndex) => _distances[nodeIndex];

    /// <summary>Index of the node that precedes the given node in its shortest path, or -1.</summary>
    public int PreviousOf(int nodeIndex) => _previous[nodeIndex];

    /// <summary>True when the node belongs to the route.</summary>
    public bool PathContains(int nodeIndex)
    {
        foreach (DistributionNode node in Path)
        {
            if (node.Index == nodeIndex)
            {
                return true;
            }
        }

        return false;
    }
}
