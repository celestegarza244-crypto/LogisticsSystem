namespace LogisticsSystem.Models;

/// <summary>
/// Carretera ponderada que sale de un nodo. Las aristas de cada nodo forman una lista enlazada de adyacencia.
/// </summary>
public sealed class RoadEdge
{
    /// <summary>Crea una arista enlazada delante de <paramref name="next"/>.</summary>
    public RoadEdge(DistributionNode target, double distanceKm, RoadEdge? next)
    {
        Target = target;
        DistanceKm = distanceKm;
        Next = next;
    }

    /// <summary>Nodo destino.</summary>
    public DistributionNode Target { get; }

    /// <summary>Distancia de la carretera en kilómetros.</summary>
    public double DistanceKm { get; }

    /// <summary>Siguiente arista saliente del mismo nodo origen.</summary>
    public RoadEdge? Next { get; }

    /// <summary>True si el tramo está cerrado o bloqueado temporalmente al tránsito.</summary>
    public bool IsBlocked { get; set; }
}
