using System.Diagnostics.CodeAnalysis;
using LogisticsSystem.Abstractions;

namespace LogisticsSystem.DataStructures;

/// <summary>
/// Tabla Hash con encadenamiento separado (listas enlazadas por cubeta) y función hash djb2 propia.
/// Hace rehash automático al siguiente primo cuando el factor de carga supera 0.75, logrando O(1) promedio.
/// </summary>
/// <typeparam name="TValue">Tipo de los valores almacenados.</typeparam>
public sealed class ChainedHashTable<TValue> : IIndex<TValue>
{
    private const double MaxLoadFactor = 0.75;

    private sealed class Entry
    {
        public string Key;
        public TValue Value;
        public Entry? Next;

        public Entry(string key, TValue value, Entry? next)
        {
            Key = key;
            Value = value;
            Next = next;
        }
    }

    private Entry?[] _buckets;
    private int _count;
    private long _comparisons;

    /// <summary>Crea una tabla con al menos <paramref name="initialBuckets"/> cubetas (redondeado al siguiente primo).</summary>
    public ChainedHashTable(int initialBuckets = 101)
    {
        if (initialBuckets <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialBuckets));
        }

        _buckets = new Entry?[NextPrime(initialBuckets)];
    }

    /// <inheritdoc />
    public string Name => "Tabla hash (encadenamiento separado)";

    /// <inheritdoc />
    public int Count => _count;

    /// <inheritdoc />
    public long Comparisons => _comparisons;

    /// <inheritdoc />
    public void ResetComparisons() => _comparisons = 0;

    /// <summary>Cantidad de cubetas.</summary>
    public int BucketCount => _buckets.Length;

    /// <summary>Factor de carga = registros almacenados / cubetas.</summary>
    public double LoadFactor => (double)_count / _buckets.Length;

    /// <summary>Cantidad de colisiones (registros que comparten cubeta con otro).</summary>
    public int CollisionCount
    {
        get
        {
            int occupied = 0;
            for (int i = 0; i < _buckets.Length; i++)
            {
                if (_buckets[i] is not null)
                {
                    occupied++;
                }
            }

            return _count - occupied;
        }
    }

    /// <summary>Longitud de la cadena más larga.</summary>
    public int LongestChain
    {
        get
        {
            int longest = 0;
            for (int i = 0; i < _buckets.Length; i++)
            {
                int length = 0;
                for (Entry? e = _buckets[i]; e is not null; e = e.Next)
                {
                    length++;
                }

                if (length > longest)
                {
                    longest = length;
                }
            }

            return longest;
        }
    }

    /// <summary>Función hash djb2: h = h * 33 xor c iniciando en 5381, módulo el total de cubetas.</summary>
    public static int ComputeBucket(string key, int bucketCount)
    {
        unchecked
        {
            uint hash = 5381;
            foreach (char c in key)
            {
                hash = (hash * 33) ^ c;
            }

            return (int)(hash % (uint)bucketCount);
        }
    }

    /// <inheritdoc />
    public void Insert(string key, TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);

        // Rehash automático al superar el factor de carga máximo (0.75)
        if ((double)(_count + 1) / _buckets.Length > MaxLoadFactor)
        {
            Rehash();
        }

        int bucket = ComputeBucket(key, _buckets.Length);
        for (Entry? e = _buckets[bucket]; e is not null; e = e.Next)
        {
            _comparisons++;
            if (string.Equals(e.Key, key, StringComparison.Ordinal))
            {
                throw new DuplicateKeyException(key);
            }
        }

        _buckets[bucket] = new Entry(key, value, _buckets[bucket]);
        _count++;
    }

    /// <inheritdoc />
    public bool TryGet(string key, [MaybeNullWhen(false)] out TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);
        int bucket = ComputeBucket(key, _buckets.Length);
        for (Entry? e = _buckets[bucket]; e is not null; e = e.Next)
        {
            _comparisons++;
            if (string.Equals(e.Key, key, StringComparison.Ordinal))
            {
                value = e.Value;
                return true;
            }
        }

        value = default;
        return false;
    }

    /// <inheritdoc />
    public bool Remove(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        int bucket = ComputeBucket(key, _buckets.Length);
        Entry? previous = null;
        for (Entry? e = _buckets[bucket]; e is not null; e = e.Next)
        {
            _comparisons++;
            if (string.Equals(e.Key, key, StringComparison.Ordinal))
            {
                if (previous is null)
                {
                    _buckets[bucket] = e.Next;
                }
                else
                {
                    previous.Next = e.Next;
                }

                e.Next = null;
                _count--;
                return true;
            }

            previous = e;
        }

        return false;
    }

    /// <inheritdoc />
    public TValue[] ToArray()
    {
        TValue[] result = new TValue[_count];
        int index = 0;
        for (int i = 0; i < _buckets.Length; i++)
        {
            for (Entry? e = _buckets[i]; e is not null; e = e.Next)
            {
                result[index] = e.Value;
                index++;
            }
        }

        return result;
    }

    private void Rehash()
    {
        Entry?[] bigger = new Entry?[NextPrime(_buckets.Length * 2)];
        for (int i = 0; i < _buckets.Length; i++)
        {
            Entry? e = _buckets[i];
            while (e is not null)
            {
                Entry? next = e.Next;
                int bucket = ComputeBucket(e.Key, bigger.Length);
                e.Next = bigger[bucket];
                bigger[bucket] = e;
                e = next;
            }
        }

        _buckets = bigger;
    }

    private static int NextPrime(int number)
    {
        if (number <= 2)
        {
            return 2;
        }

        if (number % 2 == 0)
        {
            number++;
        }

        while (!IsPrime(number))
        {
            number += 2;
        }

        return number;
    }

    private static bool IsPrime(int number)
    {
        if (number < 2)
        {
            return false;
        }

        if (number % 2 == 0)
        {
            return number == 2;
        }

        for (int divisor = 3; (long)divisor * divisor <= number; divisor += 2)
        {
            if (number % divisor == 0)
            {
                return false;
            }
        }

        return true;
    }
}
