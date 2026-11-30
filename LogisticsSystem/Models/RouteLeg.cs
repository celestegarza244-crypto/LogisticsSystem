namespace LogisticsSystem.Models;

/// <summary>One road segment of a route sheet (from one stop to the next).</summary>
public sealed class RouteLeg
{
    /// <summary>Creates a leg.</summary>
    public RouteLeg(DistributionNode from, DistributionNode to, double legKm, double cumulativeKm)
    {
        From = from;
        To = to;
        LegKm = legKm;
        CumulativeKm = cumulativeKm;
    }

    /// <summary>Start of the segment.</summary>
    public DistributionNode From { get; }

    /// <summary>End of the segment.</summary>
    public DistributionNode To { get; }

    /// <summary>Length of the segment in km.</summary>
    public double LegKm { get; }

    /// <summary>Kilometers driven from the origin up to the end of this segment.</summary>
    public double CumulativeKm { get; }
}
