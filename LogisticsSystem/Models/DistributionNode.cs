namespace LogisticsSystem.Models;

/// <summary>Vértice de la red logística (almacén central, centro de acopio o domicilio de entrega).</summary>
public sealed class DistributionNode
{
    private RoadEdge? _firstEdge;

    /// <summary>Crea un nodo de la red.</summary>
    public DistributionNode(int index, string name, NodeType type, string zipCode = "")
    {
        Index = index;
        Code = $"N{index + 1:00}";
        Name = name;
        Type = type;
        ZipCode = zipCode ?? string.Empty;
    }

    /// <summary>
    /// Código postal (5 dígitos) atendido por el nodo, o vacío si no tiene. Los nodos de entrega lo usan
    /// como clave de zona para emparejar paquetes y clientes.
    /// </summary>
    public string ZipCode { get; }

    /// <summary>Índice base cero del nodo en la red (usable en arreglos).</summary>
    public int Index { get; }

    /// <summary>Código corto del nodo (N01, N02...).</summary>
    public string Code { get; }

    /// <summary>Nombre descriptivo del nodo.</summary>
    public string Name { get; }

    /// <summary>Tipo de nodo en la red.</summary>
    public NodeType Type { get; }

    /// <summary>Cantidad de carreteras salientes.</summary>
    public int EdgeCount { get; private set; }

    /// <summary>Inicio de la lista de adyacencia.</summary>
    public RoadEdge? FirstEdge => _firstEdge;

    /// <summary>Busca la carretera saliente hacia <paramref name="target"/>, o null si no existe.</summary>
    public RoadEdge? FindEdgeTo(DistributionNode target)
    {
        for (RoadEdge? e = _firstEdge; e is not null; e = e.Next)
        {
            if (ReferenceEquals(e.Target, target))
            {
                return e;
            }
        }

        return null;
    }

    /// <summary>True si ya existe una carretera desde este nodo hacia <paramref name="target"/>.</summary>
    public bool HasEdgeTo(DistributionNode target) => FindEdgeTo(target) is not null;

    /// <summary>Agrega una carretera saliente en O(1) al inicio de la lista de adyacencia.</summary>
    public void AddEdge(DistributionNode target, double distanceKm)
    {
        ArgumentNullException.ThrowIfNull(target);
        if (ReferenceEquals(target, this))
        {
            throw new ArgumentException("Un nodo no puede tener un camino hacia sí mismo.");
        }

        // Rechaza valores <= 0, NaN e infinito para respetar la precondición de Dijkstra
        if (!double.IsFinite(distanceKm) || distanceKm <= 0)
        {
            throw new ArgumentException("La distancia debe ser un número finito mayor que 0 km.");
        }

        if (HasEdgeTo(target))
        {
            throw new InvalidOperationException($"Ya existe un camino de {Code} a {target.Code}.");
        }

        _firstEdge = new RoadEdge(target, distanceKm, _firstEdge);
        EdgeCount++;
    }

    /// <summary>Devuelve las carreteras salientes en el orden de la lista.</summary>
    public RoadEdge[] GetEdges()
    {
        RoadEdge[] edges = new RoadEdge[EdgeCount];
        int i = 0;
        for (RoadEdge? e = _firstEdge; e is not null; e = e.Next)
        {
            edges[i] = e;
            i++;
        }

        return edges;
    }

    /// <inheritdoc />
    public override string ToString() => $"{Code} {Name}";

    /// <summary>True si el texto tiene exactamente 5 dígitos numéricos.</summary>
    public static bool IsValidZip(string? zip)
    {
        if (zip is null || zip.Length != 5)
        {
            return false;
        }

        foreach (char c in zip)
        {
            if (c < '0' || c > '9')
            {
                return false;
            }
        }

        return true;
    }
}
