using LogisticsSystem.Models;

namespace LogisticsSystem.Abstractions;

/// <summary>
/// Abstract contract of a shortest-path algorithm over the logistics network (Phase 5).
/// </summary>
public interface IRouteFinder
{
    /// <summary>
    /// Computes the minimum-distance route between two nodes.
    /// Throws <see cref="ArgumentOutOfRangeException"/> when an index is not a node of the network.
    /// When there is no road path the result has <see cref="RouteResult.Found"/> = false (it does not throw).
    /// </summary>
    /// <param name="originIndex">Zero-based index of the origin node.</param>
    /// <param name="destinationIndex">Zero-based index of the destination node.</param>
    /// <param name="recordTrace">When true the step-by-step trace of the algorithm is stored in the result.</param>
    RouteResult FindShortestPath(int originIndex, int destinationIndex, bool recordTrace = true);
}
