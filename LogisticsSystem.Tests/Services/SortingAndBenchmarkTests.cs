using LogisticsSystem.Tests.Support;

namespace LogisticsSystem.Tests.Services;

/// <summary>Algoritmos de ordenamiento propios (RF-17): casos de borde y comparación con un oráculo.</summary>
public class SortAlgorithmTests
{
    private static ISortAlgorithm Create(string name) => name switch
    {
        "quick" => new QuickSorter(),
        "merge" => new MergeSorter(),
        _ => new InsertionSorter()
    };

    [Theory]
    [InlineData("quick")]
    [InlineData("merge")]
    [InlineData("insertion")]
    public void EmptyAndSingleElementArrays_AreLeftUntouched(string name)
    {
        ISortAlgorithm sorter = Create(name);
        int[] empty = Array.Empty<int>();
        int[] single = { 42 };

        sorter.Sort(empty, Comparer<int>.Default);
        sorter.Sort(single, Comparer<int>.Default);

        Assert.Empty(empty);
        Assert.Equal(new[] { 42 }, single);
    }

    [Theory]
    [InlineData("quick")]
    [InlineData("merge")]
    [InlineData("insertion")]
    public void NullArrayOrNullComparer_ThrowsArgumentNullException(string name)
    {
        ISortAlgorithm sorter = Create(name);

        Assert.Throws<ArgumentNullException>(() => sorter.Sort<int>(null!, Comparer<int>.Default));
        Assert.Throws<ArgumentNullException>(() => sorter.Sort(new[] { 2, 1 }, null!));
    }

    [Theory]
    [InlineData("quick")]
    [InlineData("merge")]
    [InlineData("insertion")]
    public void EverySizeAroundTheInsertionThreshold_IsSortedCorrectly(string name)
    {
        ISortAlgorithm sorter = Create(name);
        Random random = new(99);

        for (int size = 0; size <= 70; size++)
        {
            int[] data = Enumerable.Range(0, size).Select(_ => random.Next(0, 50)).ToArray();
            int[] expected = (int[])data.Clone();
            Array.Sort(expected);   // oracle used only inside the tests

            sorter.Sort(data, Comparer<int>.Default);

            Assert.Equal(expected, data);
        }
    }

    [Theory]
    [InlineData("quick")]
    [InlineData("merge")]
    [InlineData("insertion")]
    public void SortedReversedAndConstantInputs_AreHandled(string name)
    {
        ISortAlgorithm sorter = Create(name);
        int[] sorted = Enumerable.Range(0, 2000).ToArray();
        int[] reversed = sorted.Reverse().ToArray();
        int[] constant = Enumerable.Repeat(7, 2000).ToArray();
        int[] fewValues = Enumerable.Range(0, 2000).Select(i => i % 4).ToArray();

        sorter.Sort(sorted, Comparer<int>.Default);
        sorter.Sort(reversed, Comparer<int>.Default);
        sorter.Sort(constant, Comparer<int>.Default);
        sorter.Sort(fewValues, Comparer<int>.Default);

        Assert.True(SortSupport.IsSorted(sorted, Comparer<int>.Default));
        Assert.Equal(Enumerable.Range(0, 2000), reversed);
        Assert.All(constant, v => Assert.Equal(7, v));
        Assert.True(SortSupport.IsSorted(fewValues, Comparer<int>.Default));
        Assert.Equal(500, fewValues.Count(v => v == 0));
    }

    [Theory]
    [InlineData("quick")]
    [InlineData("merge")]
    public void LargeRandomArray_MatchesTheOracle(string name)
    {
        ISortAlgorithm sorter = Create(name);
        Random random = new(2026);
        int[] data = Enumerable.Range(0, 50_000).Select(_ => random.Next()).ToArray();
        int[] expected = (int[])data.Clone();
        Array.Sort(expected);

        sorter.Sort(data, Comparer<int>.Default);

        Assert.Equal(expected, data);
    }

    [Fact]
    public void SortingKeepsTheSameElements_NothingIsLostOrDuplicated()
    {
        Random random = new(5);
        int[] data = Enumerable.Range(0, 3000).Select(_ => random.Next(0, 100)).ToArray();
        int sumBefore = data.Sum();

        new QuickSorter().Sort(data, Comparer<int>.Default);

        Assert.Equal(sumBefore, data.Sum());
        Assert.Equal(3000, data.Length);
    }

    [Fact]
    public void CustomComparer_DescendingOrderWorks()
    {
        int[] data = { 3, 9, 1, 7, 5 };

        new QuickSorter().Sort(data, Comparer<int>.Create((a, b) => b.CompareTo(a)));

        Assert.Equal(new[] { 9, 7, 5, 3, 1 }, data);
    }

    [Theory]
    [InlineData(0)]   // sorted
    [InlineData(1)]   // reversed
    [InlineData(2)]   // constant
    [InlineData(3)]   // random
    public void QuickSort_RecursionDepthStaysLogarithmic_ForEveryInputShape(int shape)
    {
        const int n = 100_000;
        Random random = new(3);
        int[] data = shape switch
        {
            0 => Enumerable.Range(0, n).ToArray(),
            1 => Enumerable.Range(0, n).Reverse().ToArray(),
            2 => Enumerable.Repeat(1, n).ToArray(),
            _ => Enumerable.Range(0, n).Select(_ => random.Next()).ToArray()
        };
        QuickSorter sorter = new();

        sorter.Sort(data, Comparer<int>.Default);

        Assert.True(SortSupport.IsSorted(data, Comparer<int>.Default));
        Assert.InRange(sorter.MaxDepth, 1, 25);   // the stack never grows near n
    }

    [Fact]
    public void QuickSort_ComparisonsStayWithinAFewTimesNLogN()
    {
        const int n = 20_000;
        Random random = new(8);
        int[] data = Enumerable.Range(0, n).Select(_ => random.Next()).ToArray();
        CountingComparer<int> counter = new(Comparer<int>.Default);

        new QuickSorter().Sort(data, counter);

        double nLogN = n * Math.Log2(n);
        Assert.InRange((double)counter.Count, nLogN * 0.5, nLogN * 2.5);
    }

    [Fact]
    public void InsertionSort_IsQuadraticOnReversedInput()
    {
        const int n = 1000;
        int[] data = Enumerable.Range(0, n).Reverse().ToArray();
        CountingComparer<int> counter = new(Comparer<int>.Default);

        new InsertionSorter().Sort(data, counter);

        Assert.True(counter.Count >= (long)n * (n - 1) / 2);
    }

    [Fact]
    public void Algorithms_DescribeThemselves()
    {
        Assert.Equal("QuickSort", new QuickSorter().Name);
        Assert.Contains("O(n log n)", new MergeSorter().Complexity);
        Assert.Contains("O(n²)", new InsertionSorter().Complexity);
    }

    [Fact]
    public void CountingComparer_CountsEveryCall_AndRejectsNull()
    {
        CountingComparer<int> counter = new(Comparer<int>.Default);

        counter.Compare(1, 2);
        counter.Compare(2, 1);

        Assert.Equal(2, counter.Count);
        Assert.Throws<ArgumentNullException>(() => new CountingComparer<int>(null!));
    }

    [Fact]
    public void SortSupport_Helpers_BehaveAsDocumented()
    {
        int[] data = { 5, 4, 3, 2, 1 };

        Assert.False(SortSupport.IsSorted(data, Comparer<int>.Default));
        SortSupport.InsertionSortRange(data, 1, 3, Comparer<int>.Default);   // only the middle part
        Assert.Equal(new[] { 5, 2, 3, 4, 1 }, data);
        SortSupport.Swap(data, 0, 4);
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, data);
        Assert.True(SortSupport.IsSorted(data, Comparer<int>.Default));
        Assert.True(SortSupport.IsSorted(Array.Empty<int>(), Comparer<int>.Default));
    }
}

/// <summary>Comparadores de paquetes por peso, código postal y urgencia (CP-O01 a CP-O03, CP-O08).</summary>
public class PackageSortingTests
{
    private static Package[] Batch(int size) => SortBenchmark.GeneratePackages(size, new Random(77));

    [Fact]
    public void ByWeight_IsNonDecreasing_AndTiesAreBrokenByGuide()
    {
        Package[] packages = Batch(3000);

        new QuickSorter().Sort(packages, PackageComparers.For(SortCriterion.Weight));

        for (int i = 1; i < packages.Length; i++)
        {
            Assert.True(packages[i - 1].WeightKg <= packages[i].WeightKg);
            if (packages[i - 1].WeightKg == packages[i].WeightKg)
            {
                Assert.True(string.CompareOrdinal(packages[i - 1].TrackingNumber, packages[i].TrackingNumber) < 0);
            }
        }
    }

    [Fact]
    public void ByZipCode_IsNonDecreasing()
    {
        Package[] packages = Batch(3000);

        new QuickSorter().Sort(packages, PackageComparers.For(SortCriterion.ZipCode));

        for (int i = 1; i < packages.Length; i++)
        {
            Assert.True(string.CompareOrdinal(packages[i - 1].DestinationZip, packages[i].DestinationZip) <= 0);
        }
    }

    [Fact]
    public void ByUrgency_PutsEveryExpressPackageFirst()
    {
        Package[] packages = Batch(3000);
        int express = packages.Count(p => p.Service == ServiceType.Express);
        Assert.InRange(express, 1, 2999);

        new QuickSorter().Sort(packages, PackageComparers.For(SortCriterion.Urgency));

        Assert.All(packages.Take(express), p => Assert.Equal(ServiceType.Express, p.Service));
        Assert.All(packages.Skip(express), p => Assert.Equal(ServiceType.Standard, p.Service));
    }

    [Theory]
    [InlineData(SortCriterion.Weight)]
    [InlineData(SortCriterion.ZipCode)]
    [InlineData(SortCriterion.Urgency)]
    public void CPO08_QuickSortAndMergeSort_ProduceTheSameArray(SortCriterion criterion)
    {
        Package[] source = Batch(4000);
        Package[] viaQuick = (Package[])source.Clone();
        Package[] viaMerge = (Package[])source.Clone();
        Package[] viaInsertion = source.Take(800).ToArray();
        IComparer<Package> comparer = PackageComparers.For(criterion);

        new QuickSorter().Sort(viaQuick, comparer);
        new MergeSorter().Sort(viaMerge, comparer);
        new InsertionSorter().Sort(viaInsertion, comparer);

        for (int i = 0; i < source.Length; i++)
        {
            Assert.Same(viaMerge[i], viaQuick[i]);   // the order is total, so both must agree element by element
        }

        Assert.True(SortSupport.IsSorted(viaInsertion, comparer));
    }

    [Fact]
    public void Describe_AndFor_CoverEveryCriterion()
    {
        foreach (SortCriterion criterion in Enum.GetValues<SortCriterion>())
        {
            Assert.NotNull(PackageComparers.For(criterion));
            Assert.False(string.IsNullOrWhiteSpace(PackageComparers.Describe(criterion)));
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => PackageComparers.For((SortCriterion)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => PackageComparers.Describe((SortCriterion)99));
    }
}

/// <summary>Bancos de pruebas (RF-18, RF-19) con tamaños pequeños para que las pruebas sean rápidas.</summary>
public class BenchmarkTests
{
    [Fact]
    public void OfficialSizes_AreTheOnesRequiredByTheGuide()
    {
        Assert.Equal(new[] { 10_000, 50_000, 100_000 }, SortBenchmark.OfficialSizes);
    }

    [Fact]
    public void GeneratePackages_IsReproducible_AndWithinTheDocumentedRanges()
    {
        Package[] first = SortBenchmark.GeneratePackages(500, new Random(5));
        Package[] second = SortBenchmark.GeneratePackages(500, new Random(5));

        for (int i = 0; i < first.Length; i++)
        {
            Assert.Equal(first[i].TrackingNumber, second[i].TrackingNumber);
            Assert.Equal(first[i].WeightKg, second[i].WeightKg);
            Assert.InRange(first[i].WeightKg, 0.5, 30.0);
            Assert.Equal(5, first[i].DestinationZip.Length);
        }

        Assert.Equal(500, first.Select(p => p.TrackingNumber).Distinct().Count());
    }

    [Fact]
    public void SortBenchmark_Run_MeasuresEveryAlgorithm()
    {
        SortBenchmarkResult result = SortBenchmark.Run(400, 2, includeQuadratic: true, SortCriterion.Weight);

        Assert.Equal(400, result.Size);
        Assert.Equal(2, result.Repetitions);
        Assert.NotNull(result.Insertion);
        Assert.True(result.Quick.Comparisons > 0);
        Assert.True(result.Merge.Comparisons > 0);
        Assert.True(result.Insertion!.Comparisons > result.Quick.Comparisons);
        Assert.True(result.QuickMaxDepth >= 1);
        Assert.True(result.Quick.Milliseconds >= 0);
    }

    [Fact]
    public void SortBenchmark_WithoutQuadratic_LeavesInsertionEmpty()
    {
        SortBenchmarkResult result = SortBenchmark.Run(300, 1, includeQuadratic: false, SortCriterion.ZipCode);

        Assert.Null(result.Insertion);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-5, 1)]
    [InlineData(100, 0)]
    public void SortBenchmark_RejectsInvalidParameters(int size, int repetitions)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SortBenchmark.Run(size, repetitions, false, SortCriterion.Weight));
    }

    [Fact]
    public void ToCsv_HasSixColumnsAndOneRowPerAlgorithmAndSize()
    {
        SortBenchmarkResult[] results =
        {
            SortBenchmark.Run(300, 1, includeQuadratic: true, SortCriterion.Weight),
            SortBenchmark.Run(600, 1, includeQuadratic: false, SortCriterion.Weight)
        };

        string[] lines = SortBenchmark.ToCsv(results)
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.TrimEnd('\r'))
            .ToArray();

        Assert.Equal("Algoritmo,N,Criterio,Repeticiones,TiempoMs,Comparaciones", lines[0]);
        Assert.Equal(1 + 3 + 2, lines.Length);   // header + 3 algorithms + 2 algorithms
        Assert.All(lines, l => Assert.Equal(6, l.Split(',').Length));
    }

    [Fact]
    public void SearchBenchmark_ShowsTheAdvantageOfTheIndexes()
    {
        SearchBenchmarkResult result = SearchBenchmark.Run(2000, 200);

        Assert.Equal(2000, result.Size);
        Assert.True(result.SequentialComparisons > 10 * result.BstComparisons);
        Assert.True(result.SequentialComparisons > 10 * result.HashComparisons);
        Assert.True(result.HashComparisons < 5);
        Assert.True(result.BstHeight >= 11);   // at least log2(2000)
        Assert.True(result.HashLoadFactor > 0 && result.HashLoadFactor <= 0.75);
    }
}
