using LogisticsSystem.Abstractions;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Algoritmo de Dijkstra sobre <see cref="DistributionNetwork"/> (listas de adyacencia) usando nuestro
/// <see cref="BinaryHeapPriorityQueue{T}"/> con eliminación perezosa. Tiempo O((V + E) log V), espacio O(V + E).
/// </summary>
public sealed class DijkstraRouter : IRouteFinder
{
    private readonly DistributionNetwork _network;

    /// <summary>Crea un calculador de rutas enlazado a la red logística.</summary>
    public DijkstraRouter(DistributionNetwork network)
    {
        ArgumentNullException.ThrowIfNull(network);
        _network = network;
    }

    /// <inheritdoc />
    public RouteResult FindShortestPath(int originIndex, int destinationIndex, bool recordTrace = true)
    {
        int count = _network.NodeCount;
        if ((uint)originIndex >= (uint)count)
        {
            throw new ArgumentOutOfRangeException(nameof(originIndex), "El nodo de origen no existe en la red.");
        }

        if ((uint)destinationIndex >= (uint)count)
        {
            throw new ArgumentOutOfRangeException(nameof(destinationIndex), "El nodo de destino no existe en la red.");
        }

        double[] distances = new double[count];
        int[] previous = new int[count];
        bool[] settled = new bool[count];
        for (int i = 0; i < count; i++)
        {
            distances[i] = double.PositiveInfinity;
            previous[i] = -1;
        }

        distances[originIndex] = 0;
        BinaryHeapPriorityQueue<QueueEntry> queue = new();
        queue.Enqueue(new QueueEntry(originIndex, 0));
        DynamicArray<DijkstraStep> trace = new();
        int stepNumber = 0;

        while (!queue.IsEmpty)
        {
            QueueEntry current = queue.Dequeue();
            int u = current.NodeIndex;
            if (settled[u])
            {
                continue; // entrada obsoleta: el nodo ya se cerró con una distancia menor
            }

            settled[u] = true;
            DistributionNode node = _network.GetNode(u);
            DynamicArray<Relaxation>? relaxations = recordTrace ? new DynamicArray<Relaxation>() : null;

            for (RoadEdge? edge = node.FirstEdge; edge is not null; edge = edge.Next)
            {
                if (edge.IsBlocked)
                {
                    continue;
                }

                int v = edge.Target.Index;
                if (settled[v])
                {
                    continue; // su distancia mínima ya es definitiva
                }

                double candidate = distances[u] + edge.DistanceKm;
                bool improved = candidate < distances[v];
                relaxations?.Add(new Relaxation(edge.Target, distances[v], candidate, improved));
                if (improved)
                {
                    distances[v] = candidate;
                    previous[v] = u;
                    queue.Enqueue(new QueueEntry(v, candidate));
                }
            }

            if (relaxations is not null)
            {
                stepNumber++;
                trace.Add(new DijkstraStep(stepNumber, node, distances[u], relaxations.ToArray(),
                    DescribeQueue(queue, distances, settled)));
            }
        }

        DistributionNode[] path = double.IsPositiveInfinity(distances[destinationIndex])
            ? Array.Empty<DistributionNode>()
            : PathReconstructor.Reconstruct(_network, previous, destinationIndex);

        return new RouteResult(_network.GetNode(originIndex), _network.GetNode(destinationIndex),
            distances, previous, path, trace.ToArray());
    }

    /// <summary>Lista las entradas vigentes de la cola (omitiendo obsoletas) para la tabla de traza.</summary>
    private string DescribeQueue(BinaryHeapPriorityQueue<QueueEntry> queue, double[] distances, bool[] settled)
    {
        QueueEntry[] sorted = queue.ToSortedArray();
        DynamicArray<string> live = new();
        foreach (QueueEntry entry in sorted)
        {
            if (!settled[entry.NodeIndex] && entry.DistanceKm <= distances[entry.NodeIndex])
            {
                live.Add($"{_network.GetNode(entry.NodeIndex).Code}({entry.DistanceKm:0.##})");
            }
        }

        return live.Count == 0 ? "(vacía)" : string.Join(", ", live.ToArray());
    }

    /// <summary>Entrada de la cola de prioridad: nodo y distancia acumulada al encolarlo.</summary>
    private readonly struct QueueEntry : IComparable<QueueEntry>
    {
        public QueueEntry(int nodeIndex, double distanceKm)
        {
            NodeIndex = nodeIndex;
            DistanceKm = distanceKm;
        }

        public int NodeIndex { get; }

        public double DistanceKm { get; }

        public int CompareTo(QueueEntry other)
        {
            int byDistance = DistanceKm.CompareTo(other.DistanceKm);
            return byDistance != 0 ? byDistance : NodeIndex.CompareTo(other.NodeIndex);
        }
    }
}
