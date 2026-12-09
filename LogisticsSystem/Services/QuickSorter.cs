using LogisticsSystem.Abstractions;

namespace LogisticsSystem.Services;

/// <summary>
/// QuickSort implementado desde cero (Fase 6) con tres optimizaciones contra el peor caso:
/// pivote por mediana de tres, recursión solo en la partición menor (pila O(log n))
/// y corte a inserción en subarreglos de 16 elementos o menos.
/// </summary>
public sealed class QuickSorter : ISortAlgorithm
{
    private const int InsertionThreshold = 16;

    /// <inheritdoc />
    public string Name => "QuickSort";

    /// <inheritdoc />
    public string Complexity => "O(n log n) promedio, O(n²) peor caso, O(log n) de pila";

    /// <summary>Profundidad máxima de recursión alcanzada en la última llamada a <see cref="Sort{T}"/>.</summary>
    public int MaxDepth { get; private set; }

    /// <inheritdoc />
    public void Sort<T>(T[] data, IComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(comparer);

        MaxDepth = 0;
        SortRange(data, 0, data.Length - 1, comparer, 1);
    }

    private void SortRange<T>(T[] items, int low, int high, IComparer<T> comparer, int depth)
    {
        if (depth > MaxDepth)
        {
            MaxDepth = depth;
        }

        while (high - low + 1 > InsertionThreshold)
        {
            int p = Partition(items, low, high, comparer);
            if (p - low < high - p)
            {
                SortRange(items, low, p - 1, comparer, depth + 1);   // recursión solo en la partición menor para acotar la pila
                low = p + 1;                                          // la partición mayor continúa en el ciclo
            }
            else
            {
                SortRange(items, p + 1, high, comparer, depth + 1);
                high = p - 1;
            }
        }

        SortSupport.InsertionSortRange(items, low, high, comparer);
    }

    /// <summary>Partición tipo Hoare con pivote mediana de tres. Devuelve el índice final del pivote.</summary>
    private static int Partition<T>(T[] items, int low, int high, IComparer<T> comparer)
    {
        int middle = low + (high - low) / 2;
        if (comparer.Compare(items[middle], items[low]) < 0)
        {
            SortSupport.Swap(items, middle, low);
        }

        if (comparer.Compare(items[high], items[low]) < 0)
        {
            SortSupport.Swap(items, high, low);
        }

        if (comparer.Compare(items[high], items[middle]) < 0)
        {
            SortSupport.Swap(items, high, middle);
        }

        // Con mediana de tres, ambos extremos actúan como centinelas para el recorrido
        SortSupport.Swap(items, middle, high - 1);
        T pivot = items[high - 1];

        int i = low;
        int j = high - 1;
        while (true)
        {
            while (comparer.Compare(items[++i], pivot) < 0)
            {
            }

            while (comparer.Compare(items[--j], pivot) > 0)
            {
            }

            if (i >= j)
            {
                break;
            }

            SortSupport.Swap(items, i, j);
        }

        SortSupport.Swap(items, i, high - 1);
        return i;
    }
}
