namespace LogisticsSystem.Models;

/// <summary>Resultado de una consulta de ruta más corta: distancias desde el origen, camino y traza opcional.</summary>
public sealed class RouteResult
{
    private readonly double[] _distances;
    private readonly int[] _previous;

    /// <summary>Crea un resultado copiando los arreglos para mantenerlo inmutable.</summary>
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

    /// <summary>Nodo origen.</summary>
    public DistributionNode Origin { get; }

    /// <summary>Nodo destino.</summary>
    public DistributionNode Destination { get; }

    /// <summary>True cuando existe un camino desde el origen hasta el destino.</summary>
    public bool Found => Path.Length > 0;

    /// <summary>Distancia total de la ruta en km (infinito si no hay camino).</summary>
    public double TotalKm => _distances[Destination.Index];

    /// <summary>Nodos de la ruta del origen al destino (vacío si no hay camino).</summary>
    public DistributionNode[] Path { get; }

    /// <summary>Traza paso a paso del algoritmo (vacía si no se solicitó).</summary>
    public DijkstraStep[] Trace { get; }

    /// <summary>Cantidad de nodos de la red considerados en las distancias.</summary>
    public int NodeCount => _distances.Length;

    /// <summary>Distancia mínima del origen al nodo indicado (infinito si es inalcanzable).</summary>
    public double DistanceTo(int nodeIndex) => _distances[nodeIndex];

    /// <summary>Índice del nodo predecesor en la ruta mínima, o -1 si no tiene.</summary>
    public int PreviousOf(int nodeIndex) => _previous[nodeIndex];

    /// <summary>True cuando el nodo forma parte de la ruta encontrada.</summary>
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
