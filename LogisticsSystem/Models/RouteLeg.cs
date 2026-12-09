namespace LogisticsSystem.Models;

/// <summary>Tramo de carretera dentro de una hoja de ruta (entre dos nodos consecutivos).</summary>
public sealed class RouteLeg
{
    /// <summary>Crea un tramo de ruta.</summary>
    public RouteLeg(DistributionNode from, DistributionNode to, double legKm, double cumulativeKm)
    {
        From = from;
        To = to;
        LegKm = legKm;
        CumulativeKm = cumulativeKm;
    }

    /// <summary>Nodo de inicio del tramo.</summary>
    public DistributionNode From { get; }

    /// <summary>Nodo final del tramo.</summary>
    public DistributionNode To { get; }

    /// <summary>Distancia del tramo en kilómetros.</summary>
    public double LegKm { get; }

    /// <summary>Kilómetros acumulados desde el origen hasta el final del tramo.</summary>
    public double CumulativeKm { get; }
}
