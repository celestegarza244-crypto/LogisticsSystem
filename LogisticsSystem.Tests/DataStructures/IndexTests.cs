namespace LogisticsSystem.Tests.DataStructures;

/// <summary>
/// Contrato común de IIndex (Fase 4): las tres estructuras (ABB, tabla hash y búsqueda secuencial)
/// deben comportarse igual ante inserción, búsqueda, borrado, claves repetidas y claves nulas.
/// </summary>
public class IndexContractTests
{
    private static IIndex<string> Create(string kind) => kind switch
    {
        "bst" => new BinarySearchTree<string>(),
        "hash" => new ChainedHashTable<string>(),
        _ => new SequentialIndex<string>()
    };

    [Theory]
    [InlineData("bst")]
    [InlineData("hash")]
    [InlineData("seq")]
    public void InsertThenTryGet_FindsTheValue(string kind)
    {
        IIndex<string> index = Create(kind);
        index.Insert("MX001", "uno");
        index.Insert("MX002", "dos");

        Assert.True(index.TryGet("MX002", out string? value));
        Assert.Equal("dos", value);
        Assert.Equal(2, index.Count);
    }

    [Theory]
    [InlineData("bst")]
    [InlineData("hash")]
    [InlineData("seq")]
    public void TryGet_OfMissingKey_ReturnsFalse(string kind)
    {
        IIndex<string> index = Create(kind);
        index.Insert("MX001", "uno");

        Assert.False(index.TryGet("NOPE", out string? value));
        Assert.Null(value);
    }

    [Theory]
    [InlineData("bst")]
    [InlineData("hash")]
    [InlineData("seq")]
    public void TryGet_OnEmptyIndex_ReturnsFalse(string kind)
    {
        IIndex<string> index = Create(kind);

        Assert.False(index.TryGet("MX001", out _));
        Assert.False(index.Remove("MX001"));
    }

    [Theory]
    [InlineData("bst")]
    [InlineData("hash")]
    [InlineData("seq")]
    public void Insert_OfDuplicateKey_ThrowsDuplicateKeyException(string kind)
    {
        IIndex<string> index = Create(kind);
        index.Insert("MX001", "uno");

        DuplicateKeyException ex = Assert.Throws<DuplicateKeyException>(() => index.Insert("MX001", "otro"));

        Assert.Equal("MX001", ex.Key);
        Assert.Equal(1, index.Count);
        index.TryGet("MX001", out string? value);
        Assert.Equal("uno", value);   // the original entry is untouched
    }

    [Theory]
    [InlineData("bst")]
    [InlineData("hash")]
    [InlineData("seq")]
    public void Remove_DeletesOnlyTheRequestedKey(string kind)
    {
        IIndex<string> index = Create(kind);
        index.Insert("A", "a");
        index.Insert("B", "b");
        index.Insert("C", "c");

        Assert.True(index.Remove("B"));
        Assert.False(index.Remove("B"));

        Assert.Equal(2, index.Count);
        Assert.False(index.TryGet("B", out _));
        Assert.True(index.TryGet("A", out _));
        Assert.True(index.TryGet("C", out _));
    }

    [Theory]
    [InlineData("bst")]
    [InlineData("hash")]
    [InlineData("seq")]
    public void KeyCanBeInsertedAgainAfterBeingRemoved(string kind)
    {
        IIndex<string> index = Create(kind);
        index.Insert("A", "1");
        index.Remove("A");

        index.Insert("A", "2");

        index.TryGet("A", out string? value);
        Assert.Equal("2", value);
        Assert.Equal(1, index.Count);
    }

    [Theory]
    [InlineData("bst")]
    [InlineData("hash")]
    [InlineData("seq")]
    public void NullKey_IsRejectedByEveryOperation(string kind)
    {
        IIndex<string> index = Create(kind);

        Assert.Throws<ArgumentNullException>(() => index.Insert(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => index.TryGet(null!, out _));
        Assert.Throws<ArgumentNullException>(() => index.Remove(null!));
    }

    [Theory]
    [InlineData("bst")]
    [InlineData("hash")]
    [InlineData("seq")]
    public void ToArray_ReturnsEveryStoredValue(string kind)
    {
        IIndex<string> index = Create(kind);
        for (int i = 0; i < 50; i++)
        {
            index.Insert("K" + i.ToString("000"), "v" + i);
        }

        string[] values = index.ToArray();

        Assert.Equal(50, values.Length);
        Assert.Equal(50, values.Distinct().Count());
    }

    [Theory]
    [InlineData("bst")]
    [InlineData("hash")]
    [InlineData("seq")]
    public void ComparisonCounter_CountsAndResets(string kind)
    {
        IIndex<string> index = Create(kind);
        index.Insert("A", "a");
        index.Insert("B", "b");
        index.ResetComparisons();
        Assert.Equal(0, index.Comparisons);

        index.TryGet("B", out _);

        Assert.True(index.Comparisons >= 1);
        index.ResetComparisons();
        Assert.Equal(0, index.Comparisons);
    }

    [Theory]
    [InlineData("bst")]
    [InlineData("hash")]
    [InlineData("seq")]
    public void ManyRandomOperations_KeepTheIndexConsistent(string kind)
    {
        IIndex<string> index = Create(kind);
        Random random = new(7);
        string[] keys = new string[1500];
        for (int i = 0; i < keys.Length; i++)
        {
            keys[i] = "MX" + (1_000_000_000L + i * 7919L);
        }

        for (int i = keys.Length - 1; i > 0; i--)   // shuffle
        {
            int j = random.Next(i + 1);
            (keys[i], keys[j]) = (keys[j], keys[i]);
        }

        foreach (string key in keys)
        {
            index.Insert(key, key);
        }

        for (int i = 0; i < keys.Length; i += 2)
        {
            Assert.True(index.Remove(keys[i]));
        }

        Assert.Equal(750, index.Count);
        for (int i = 0; i < keys.Length; i++)
        {
            bool found = index.TryGet(keys[i], out string? value);
            Assert.Equal(i % 2 == 1, found);
            if (found)
            {
                Assert.Equal(keys[i], value);
            }
        }
    }

    [Fact]
    public void DuplicateKeyException_CarriesTheKeyInItsMessage()
    {
        DuplicateKeyException ex = new("MX9");

        Assert.Contains("MX9", ex.Message);
        Assert.IsAssignableFrom<InvalidOperationException>(ex);
    }
}

/// <summary>Detalles propios del árbol binario de búsqueda.</summary>
public class BinarySearchTreeTests
{
    private static BinarySearchTree<string> Build(params string[] keys)
    {
        BinarySearchTree<string> tree = new();
        foreach (string key in keys)
        {
            tree.Insert(key, key);
        }

        return tree;
    }

    [Fact]
    public void ToArray_IsOrderedByKey_RegardlessOfInsertionOrder()
    {
        BinarySearchTree<string> tree = Build("m", "f", "t", "c", "h", "p", "w");

        Assert.Equal(new[] { "c", "f", "h", "m", "p", "t", "w" }, tree.ToArray());
    }

    [Fact]
    public void Remove_Leaf_OneChild_AndTwoChildren()
    {
        BinarySearchTree<string> tree = Build("m", "f", "t", "c", "h", "p", "w", "g");

        Assert.True(tree.Remove("c"));   // leaf
        Assert.True(tree.Remove("h"));   // one child (g)
        Assert.True(tree.Remove("t"));   // two children (p and w)

        Assert.Equal(new[] { "f", "g", "m", "p", "w" }, tree.ToArray());
        Assert.Equal(5, tree.Count);
    }

    [Fact]
    public void Remove_TheRoot_KeepsTheOrder()
    {
        BinarySearchTree<string> tree = Build("m", "f", "t", "p");

        Assert.True(tree.Remove("m"));

        Assert.Equal(new[] { "f", "p", "t" }, tree.ToArray());
        Assert.True(tree.TryGet("p", out _));
    }

    [Fact]
    public void Remove_TheOnlyNode_LeavesAnEmptyTree()
    {
        BinarySearchTree<string> tree = Build("a");

        Assert.True(tree.Remove("a"));

        Assert.Equal(0, tree.Count);
        Assert.Equal(0, tree.Height);
        Assert.Empty(tree.ToArray());
        tree.Insert("b", "b");
        Assert.Equal(1, tree.Count);
    }

    [Fact]
    public void Height_OfEmptyAndBalancedTrees()
    {
        Assert.Equal(0, new BinarySearchTree<int>().Height);
        Assert.Equal(3, Build("m", "f", "t", "c", "h", "p", "w").Height);
    }

    [Fact]
    public void KeysInSortedOrder_DegenerateIntoAList_ButNothingOverflows()
    {
        // Worst case: 5,000 keys inserted in order give a height of 5,000 (O(n) search).
        // Every operation is iterative, so the call stack is not affected.
        BinarySearchTree<int> tree = new();
        for (int i = 0; i < 5000; i++)
        {
            tree.Insert("K" + i.ToString("00000"), i);
        }

        Assert.Equal(5000, tree.Height);
        Assert.True(tree.TryGet("K04999", out int last));
        Assert.Equal(4999, last);
        Assert.Equal(5000, tree.ToArray().Length);
        Assert.True(tree.Remove("K00000"));
        Assert.Equal(4999, tree.Height);
    }
}

/// <summary>Detalles propios de la tabla hash con encadenamiento separado.</summary>
public class ChainedHashTableTests
{
    [Fact]
    public void Constructor_RejectsNonPositiveBuckets()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ChainedHashTable<int>(0));
    }

    [Fact]
    public void BucketCount_IsAlwaysPrime()
    {
        int[] sizes = { 1, 10, 100, 101, 1000 };
        foreach (int size in sizes)
        {
            int buckets = new ChainedHashTable<int>(size).BucketCount;
            Assert.True(IsPrime(buckets), $"{buckets} is not prime");
        }
    }

    [Fact]
    public void ComputeBucket_IsDeterministicAndInRange()
    {
        for (int i = 0; i < 2000; i++)
        {
            string key = "MX" + (1_000_000_000L + i);
            int bucket = ChainedHashTable<int>.ComputeBucket(key, 101);

            Assert.InRange(bucket, 0, 100);
            Assert.Equal(bucket, ChainedHashTable<int>.ComputeBucket(key, 101));
        }
    }

    [Fact]
    public void Rehash_KeepsEveryEntryAndTheLoadFactorBounded()
    {
        ChainedHashTable<int> table = new(1);   // starts with the smallest table: forces many rehashes
        for (int i = 0; i < 1000; i++)
        {
            table.Insert("K" + i, i);
            Assert.True(table.LoadFactor <= 0.75 + 1e-9);
        }

        Assert.True(table.BucketCount > 1000 / 0.75 - 1);
        for (int i = 0; i < 1000; i++)
        {
            Assert.True(table.TryGet("K" + i, out int value));
            Assert.Equal(i, value);
        }
    }

    [Fact]
    public void Collisions_AreResolvedByChaining_AndRemovalFromTheMiddleWorks()
    {
        // Look for three different keys that land in the same bucket of a 101-bucket table.
        Dictionary<int, List<string>> byBucket = new();
        List<string>? colliding = null;
        for (int i = 0; i < 5000 && colliding is null; i++)
        {
            string key = "G" + i;
            int bucket = ChainedHashTable<int>.ComputeBucket(key, 101);
            if (!byBucket.TryGetValue(bucket, out List<string>? list))
            {
                list = new List<string>();
                byBucket[bucket] = list;
            }

            list.Add(key);
            if (list.Count == 3)
            {
                colliding = list;
            }
        }

        Assert.NotNull(colliding);
        ChainedHashTable<int> table = new(101);   // 3 entries: no rehash happens
        for (int i = 0; i < 3; i++)
        {
            table.Insert(colliding![i], i);
        }

        Assert.Equal(3, table.LongestChain);
        Assert.Equal(2, table.CollisionCount);

        Assert.True(table.Remove(colliding![1]));   // the key inserted second sits in the middle of the chain

        Assert.True(table.TryGet(colliding[0], out int first));
        Assert.True(table.TryGet(colliding[2], out int third));
        Assert.False(table.TryGet(colliding[1], out _));
        Assert.Equal(0, first);
        Assert.Equal(2, third);
        Assert.Equal(1, table.CollisionCount);
    }

    [Fact]
    public void AverageSearchCost_StaysNearOneComparison()
    {
        ChainedHashTable<int> table = new();
        for (int i = 0; i < 20_000; i++)
        {
            table.Insert("MX" + (1_000_000_000L + i * 31L), i);
        }

        table.ResetComparisons();
        for (int i = 0; i < 20_000; i++)
        {
            Assert.True(table.TryGet("MX" + (1_000_000_000L + i * 31L), out _));
        }

        double average = (double)table.Comparisons / 20_000;
        Assert.True(average < 5.0, $"average comparisons per search was {average:0.00}");
    }

    private static bool IsPrime(int n)
    {
        if (n < 2)
        {
            return false;
        }

        for (int d = 2; (long)d * d <= n; d++)
        {
            if (n % d == 0)
            {
                return false;
            }
        }

        return true;
    }
}

/// <summary>La búsqueda secuencial es la línea base O(n) del banco de pruebas.</summary>
public class SequentialIndexTests
{
    [Fact]
    public void Search_ComparesWithEveryEarlierKey()
    {
        SequentialIndex<int> index = new();
        for (int i = 0; i < 100; i++)
        {
            index.Append("K" + i, i);
        }

        index.ResetComparisons();
        index.TryGet("K99", out _);

        Assert.Equal(100, index.Comparisons);   // the last key needs n comparisons
    }

    [Fact]
    public void Append_DoesNotCheckForDuplicates_ButInsertDoes()
    {
        SequentialIndex<int> index = new();
        index.Append("A", 1);

        Assert.Throws<DuplicateKeyException>(() => index.Insert("A", 2));
        index.Append("A", 3);   // documented: Append is only for loading benchmark data
        Assert.Equal(2, index.Count);
    }
}
