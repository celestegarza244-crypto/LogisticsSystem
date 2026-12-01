using System.Diagnostics.CodeAnalysis;

namespace LogisticsSystem.Abstractions;

/// <summary>
/// Abstract contract for a key/value index whose keys are strings (for example, tracking numbers).
/// Implementations: binary search tree, chained hash table and sequential list.
/// </summary>
/// <typeparam name="TValue">Type of the stored values.</typeparam>
public interface IIndex<TValue>
{
    /// <summary>Descriptive name of the underlying structure.</summary>
    string Name { get; }

    /// <summary>Number of stored entries.</summary>
    int Count { get; }

    /// <summary>Number of key comparisons performed since the last reset (empirical complexity metric).</summary>
    long Comparisons { get; }

    /// <summary>Sets the comparison counter back to zero.</summary>
    void ResetComparisons();

    /// <summary>
    /// Inserts a new entry. Throws <c>DuplicateKeyException</c> when the key already exists and
    /// <see cref="ArgumentNullException"/> when the key is null.
    /// </summary>
    void Insert(string key, TValue value);

    /// <summary>Looks up a key. Throws <see cref="ArgumentNullException"/> when the key is null.</summary>
    bool TryGet(string key, [MaybeNullWhen(false)] out TValue value);

    /// <summary>
    /// Removes the entry with the given key. Returns false when it does not exist.
    /// Throws <see cref="ArgumentNullException"/> when the key is null.
    /// </summary>
    bool Remove(string key);

    /// <summary>Returns every stored value (order depends on the structure).</summary>
    TValue[] ToArray();
}
