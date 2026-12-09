namespace LogisticsSystem.Models;

/// <summary>Relajación de una arista evaluada al cerrar un nodo en Dijkstra.</summary>
public sealed class Relaxation
{
    /// <summary>Crea el registro de una relajación.</summary>
    public Relaxation(DistributionNode target, double previousKm, double candidateKm, bool improved)
    {
        Target = target;
        PreviousKm = previousKm;
        CandidateKm = candidateKm;
        Improved = improved;
    }

    /// <summary>Nodo vecino cuya distancia fue evaluada.</summary>
    public DistributionNode Target { get; }

    /// <summary>Mejor distancia conocida al vecino antes de este paso (infinito si era desconocida).</summary>
    public double PreviousKm { get; }

    /// <summary>Distancia candidata pasando por el nodo actual.</summary>
    public double CandidateKm { get; }

    /// <summary>True cuando la distancia candidata mejora el valor anterior.</summary>
    public bool Improved { get; }
}

/// <summary>Traza de una iteración de Dijkstra: nodo extraído de la cola y sus relajaciones.</summary>
public sealed class DijkstraStep
{
    /// <summary>Crea un paso de traza.</summary>
    public DijkstraStep(int number, DistributionNode settled, double distanceKm, Relaxation[] relaxations, string queueSnapshot)
    {
        Number = number;
        Settled = settled;
        DistanceKm = distanceKm;
        Relaxations = relaxations;
        QueueSnapshot = queueSnapshot;
    }

    /// <summary>Número de iteración iniciando en 1.</summary>
    public int Number { get; }

    /// <summary>Nodo extraído de la cola de prioridad con su distancia definitiva.</summary>
    public DistributionNode Settled { get; }

    /// <summary>Distancia mínima final desde el origen hasta <see cref="Settled"/>.</summary>
    public double DistanceKm { get; }

    /// <summary>Aristas salientes evaluadas en esta iteración.</summary>
    public Relaxation[] Relaxations { get; }

    /// <summary>Texto con las entradas vigentes de la cola tras la iteración.</summary>
    public string QueueSnapshot { get; }
}
