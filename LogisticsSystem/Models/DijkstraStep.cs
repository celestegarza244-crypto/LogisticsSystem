namespace LogisticsSystem.Models;

/// <summary>One edge relaxation evaluated while a node is being settled.</summary>
public sealed class Relaxation
{
    /// <summary>Creates the record of one relaxation.</summary>
    public Relaxation(DistributionNode target, double previousKm, double candidateKm, bool improved)
    {
        Target = target;
        PreviousKm = previousKm;
        CandidateKm = candidateKm;
        Improved = improved;
    }

    /// <summary>Neighbour whose distance was evaluated.</summary>
    public DistributionNode Target { get; }

    /// <summary>Best known distance to the neighbour before this step (infinity when unknown).</summary>
    public double PreviousKm { get; }

    /// <summary>Distance obtained going through the node being settled.</summary>
    public double CandidateKm { get; }

    /// <summary>True when the candidate is shorter and replaced the previous value.</summary>
    public bool Improved { get; }
}

/// <summary>Trace of one iteration of Dijkstra: the node that left the queue and its relaxations.</summary>
public sealed class DijkstraStep
{
    /// <summary>Creates a step.</summary>
    public DijkstraStep(int number, DistributionNode settled, double distanceKm, Relaxation[] relaxations, string queueSnapshot)
    {
        Number = number;
        Settled = settled;
        DistanceKm = distanceKm;
        Relaxations = relaxations;
        QueueSnapshot = queueSnapshot;
    }

    /// <summary>Iteration number, starting at 1.</summary>
    public int Number { get; }

    /// <summary>Node extracted from the priority queue (its distance is now final).</summary>
    public DistributionNode Settled { get; }

    /// <summary>Final minimum distance from the origin to <see cref="Settled"/>.</summary>
    public double DistanceKm { get; }

    /// <summary>Outgoing edges evaluated in this iteration.</summary>
    public Relaxation[] Relaxations { get; }

    /// <summary>Text with the live entries of the priority queue after the iteration.</summary>
    public string QueueSnapshot { get; }
}
