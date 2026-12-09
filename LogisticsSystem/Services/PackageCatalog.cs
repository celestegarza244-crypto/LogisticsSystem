using LogisticsSystem.Abstractions;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>Estructura utilizada para indexar paquetes por número de guía.</summary>
public enum IndexKind
{
    /// <summary>Árbol binario de búsqueda, O(log n) promedio.</summary>
    BinarySearchTree,

    /// <summary>Tabla hash con encadenamiento, O(1) promedio.</summary>
    HashTable
}

/// <summary>
/// Catálogo de paquetes indexado por guía. Permite intercambiar entre ABB y Tabla Hash
/// en tiempo de ejecución (patrón Strategy) sin afectar a las demás capas.
/// </summary>
public sealed class PackageCatalog
{
    private IIndex<Package> _index;

    /// <summary>Crea un catálogo vacío con el índice indicado.</summary>
    public PackageCatalog(IndexKind kind = IndexKind.HashTable)
    {
        _index = CreateIndex(kind);
        Kind = kind;
    }

    /// <summary>Tipo de índice activo actualmente.</summary>
    public IndexKind Kind { get; private set; }

    /// <summary>Nombre descriptivo del índice activo.</summary>
    public string IndexName => _index.Name;

    /// <summary>Cantidad de paquetes indexados.</summary>
    public int Count => _index.Count;

    /// <summary>Comparaciones realizadas desde el último reinicio.</summary>
    public long Comparisons => _index.Comparisons;

    /// <summary>Reinicia el contador de comparaciones a cero.</summary>
    public void ResetComparisons() => _index.ResetComparisons();

    /// <summary>Inserta un paquete. Lanza <see cref="DuplicateKeyException"/> si la guía ya existe.</summary>
    public void Register(Package package)
    {
        ArgumentNullException.ThrowIfNull(package);
        _index.Insert(package.TrackingNumber, package);
    }

    /// <summary>Busca un paquete por número de guía; devuelve null si no existe.</summary>
    public Package? Find(string trackingNumber)
    {
        if (string.IsNullOrWhiteSpace(trackingNumber))
        {
            return null;
        }

        return _index.TryGet(trackingNumber.Trim(), out Package? package) ? package : null;
    }

    /// <summary>True si el número de guía existe en el catálogo.</summary>
    public bool Contains(string trackingNumber) => Find(trackingNumber) is not null;

    /// <summary>Elimina un paquete por número de guía.</summary>
    public bool Remove(string trackingNumber)
    {
        if (string.IsNullOrWhiteSpace(trackingNumber))
        {
            return false;
        }

        return _index.Remove(trackingNumber.Trim());
    }

    /// <summary>Actualiza la ubicación física en bodega de un paquete.</summary>
    public bool UpdateLocation(string trackingNumber, string location)
    {
        Package? package = Find(trackingNumber);
        if (package is null)
        {
            return false;
        }

        package.Location = string.IsNullOrWhiteSpace(location) ? "Sin asignar" : location.Trim();
        return true;
    }

    /// <summary>Devuelve todos los paquetes (ABB: ordenados por guía; Hash: por cubeta).</summary>
    public Package[] GetAll() => _index.ToArray();

    /// <summary>Cambia el índice activo y reindexa todos los paquetes existentes.</summary>
    public void SwitchTo(IndexKind kind)
    {
        if (kind == Kind)
        {
            return;
        }

        Package[] all = _index.ToArray();
        IIndex<Package> next = CreateIndex(kind);
        foreach (Package package in all)
        {
            next.Insert(package.TrackingNumber, package);
        }

        _index = next;
        Kind = kind;
        _index.ResetComparisons();
    }

    /// <summary>Resumen en una línea del estado interno del índice (altura, factor de carga, colisiones).</summary>
    public string DescribeStructure()
    {
        switch (_index)
        {
            case BinarySearchTree<Package> tree:
                return $"{tree.Name}: {tree.Count:N0} nodos, altura {tree.Height:N0}";
            case ChainedHashTable<Package> table:
                return $"{table.Name}: {table.Count:N0} entradas, {table.BucketCount:N0} cubetas, " +
                       $"factor de carga {table.LoadFactor:0.00}, colisiones {table.CollisionCount:N0}, " +
                       $"cadena más larga {table.LongestChain}";
            default:
                return $"{_index.Name}: {_index.Count:N0} entradas";
        }
    }

    private static IIndex<Package> CreateIndex(IndexKind kind) => kind switch
    {
        IndexKind.BinarySearchTree => new BinarySearchTree<Package>(),
        IndexKind.HashTable => new ChainedHashTable<Package>(),
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
}
