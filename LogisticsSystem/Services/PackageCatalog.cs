using LogisticsSystem.Abstractions;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>Structure used to index the packages by tracking number.</summary>
public enum IndexKind
{
    /// <summary>Binary search tree, O(log n) on average.</summary>
    BinarySearchTree,

    /// <summary>Hash table with separate chaining, O(1) on average.</summary>
    HashTable
}

/// <summary>
/// Catalog of packages indexed by tracking number. The underlying structure (BST or hash table)
/// can be exchanged at run time (Strategy pattern) without changing the callers.
/// </summary>
public sealed class PackageCatalog
{
    private IIndex<Package> _index;

    /// <summary>Creates an empty catalog.</summary>
    public PackageCatalog(IndexKind kind = IndexKind.HashTable)
    {
        _index = CreateIndex(kind);
        Kind = kind;
    }

    /// <summary>Structure currently in use.</summary>
    public IndexKind Kind { get; private set; }

    /// <summary>Descriptive name of the structure in use.</summary>
    public string IndexName => _index.Name;

    /// <summary>Number of indexed packages.</summary>
    public int Count => _index.Count;

    /// <summary>Key comparisons since the last reset.</summary>
    public long Comparisons => _index.Comparisons;

    /// <summary>Sets the comparison counter to zero.</summary>
    public void ResetComparisons() => _index.ResetComparisons();

    /// <summary>Inserts a package. Throws <see cref="DuplicateKeyException"/> if the guide already exists.</summary>
    public void Register(Package package)
    {
        ArgumentNullException.ThrowIfNull(package);
        _index.Insert(package.TrackingNumber, package);
    }

    /// <summary>Searches a package by tracking number; returns null when it does not exist.</summary>
    public Package? Find(string trackingNumber)
    {
        if (string.IsNullOrWhiteSpace(trackingNumber))
        {
            return null;
        }

        return _index.TryGet(trackingNumber.Trim(), out Package? package) ? package : null;
    }

    /// <summary>True when the tracking number exists.</summary>
    public bool Contains(string trackingNumber) => Find(trackingNumber) is not null;

    /// <summary>Deletes a package by tracking number.</summary>
    public bool Remove(string trackingNumber)
    {
        if (string.IsNullOrWhiteSpace(trackingNumber))
        {
            return false;
        }

        return _index.Remove(trackingNumber.Trim());
    }

    /// <summary>Updates the warehouse location of a package.</summary>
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

    /// <summary>Returns every package (BST: sorted by guide; hash: bucket order).</summary>
    public Package[] GetAll() => _index.ToArray();

    /// <summary>Replaces the structure and re-inserts all packages in the new one.</summary>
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

    /// <summary>One-line description of the internal state of the structure (height, load factor...).</summary>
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
