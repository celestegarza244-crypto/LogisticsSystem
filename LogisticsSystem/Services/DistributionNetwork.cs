using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Grafo ponderado de la red logística mediante listas de adyacencia (Fase 2).
/// Sirve como base para el cálculo de rutas óptimas en <see cref="DijkstraRouter"/> (Fase 5).
/// </summary>
public sealed class DistributionNetwork
{
    private readonly DynamicArray<DistributionNode> _nodes = new();

    /// <summary>Cantidad de nodos en la red.</summary>
    public int NodeCount => _nodes.Count;

    /// <summary>Cantidad de aristas dirigidas.</summary>
    public int EdgeCount { get; private set; }

    /// <summary>Agrega un nodo a la red y lo devuelve.</summary>
    public DistributionNode AddNode(string name, NodeType type, string zipCode = "")
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("El nombre del nodo es obligatorio.");
        }

        string zip = zipCode?.Trim() ?? string.Empty;
        if (zip.Length > 0)
        {
            if (!DistributionNode.IsValidZip(zip))
            {
                throw new ArgumentException("El código postal del nodo debe tener exactamente 5 dígitos.");
            }

            DistributionNode? owner = FindByZip(zip);
            if (owner is not null)
            {
                throw new InvalidOperationException($"El C.P. {zip} ya pertenece al nodo {owner.Code} ({owner.Name}).");
            }
        }

        DistributionNode node = new(_nodes.Count, name.Trim(), type, zip);
        _nodes.Add(node);
        return node;
    }

    /// <summary>Busca el nodo asociado a un código postal, o null si ninguno lo tiene.</summary>
    public DistributionNode? FindByZip(string? zipCode)
    {
        if (string.IsNullOrWhiteSpace(zipCode))
        {
            return null;
        }

        string zip = zipCode.Trim();
        for (int i = 0; i < _nodes.Count; i++)
        {
            if (_nodes[i].ZipCode == zip)
            {
                return _nodes[i];
            }
        }

        return null;
    }

    /// <summary>True si el código postal corresponde a un nodo de entrega con cobertura.</summary>
    public bool HasCoverage(string? zipCode)
    {
        DistributionNode? node = FindByZip(zipCode);
        return node is not null && node.Type == NodeType.DeliveryAddress;
    }

    /// <summary>Primer almacén central de la red (punto de partida de reparto), o null.</summary>
    public DistributionNode? FindCentralWarehouse()
    {
        for (int i = 0; i < _nodes.Count; i++)
        {
            if (_nodes[i].Type == NodeType.CentralWarehouse)
            {
                return _nodes[i];
            }
        }

        return null;
    }

    /// <summary>Nodos de entrega (zonas con cobertura) en orden de alta.</summary>
    public DistributionNode[] GetDeliveryZones()
    {
        int count = 0;
        for (int i = 0; i < _nodes.Count; i++)
        {
            if (_nodes[i].Type == NodeType.DeliveryAddress && _nodes[i].ZipCode.Length > 0)
            {
                count++;
            }
        }

        DistributionNode[] zones = new DistributionNode[count];
        int k = 0;
        for (int i = 0; i < _nodes.Count; i++)
        {
            if (_nodes[i].Type == NodeType.DeliveryAddress && _nodes[i].ZipCode.Length > 0)
            {
                zones[k] = _nodes[i];
                k++;
            }
        }

        return zones;
    }

    /// <summary>Nombre corto de la zona sin el prefijo "Entrega - ", o el mismo C.P. si no existe nodo.</summary>
    public string ZoneName(string? zipCode)
    {
        DistributionNode? node = FindByZip(zipCode);
        if (node is null)
        {
            return zipCode ?? string.Empty;
        }

        string name = node.Name;
        const string prefix = "Entrega - ";
        return name.StartsWith(prefix, StringComparison.Ordinal) ? name.Substring(prefix.Length) : name;
    }

    /// <summary>Texto descriptivo del C.P., por ejemplo "25000 (Col. Centro)".</summary>
    public string DescribeZip(string? zipCode)
    {
        DistributionNode? node = FindByZip(zipCode);
        return node is null ? zipCode ?? string.Empty : $"{node.ZipCode} ({ZoneName(zipCode)})";
    }

    /// <summary>Obtiene un nodo por su índice base cero.</summary>
    public DistributionNode GetNode(int index) => _nodes[index];

    /// <summary>Devuelve todos los nodos de la red.</summary>
    public DistributionNode[] GetNodes() => _nodes.ToArray();

    /// <summary>Agrega una carretera entre dos nodos, de forma unidireccional o en doble sentido.</summary>
    public void AddRoad(int fromIndex, int toIndex, double distanceKm, bool bidirectional)
    {
        DistributionNode from = _nodes[fromIndex];
        DistributionNode to = _nodes[toIndex];
        if (from.HasEdgeTo(to) || (bidirectional && to.HasEdgeTo(from)))
        {
            throw new InvalidOperationException($"Ya existe un camino entre {from.Code} y {to.Code}.");
        }

        from.AddEdge(to, distanceKm);
        EdgeCount++;
        if (bidirectional)
        {
            to.AddEdge(from, distanceKm);
            EdgeCount++;
        }
    }
}
