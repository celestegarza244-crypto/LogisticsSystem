using LogisticsSystem.Abstractions;

namespace LogisticsSystem.Services;

/// <summary>
/// HeapSort implementado desde cero sobre un montículo máximo en arreglo: O(n log n) en todos los casos
/// y O(1) de memoria auxiliar (in-place).
/// </summary>
public sealed class HeapSorter : ISortAlgorithm
{
    /// <inheritdoc />
    public string Name => "HeapSort";

    /// <inheritdoc />
    public string Complexity => "O(n log n) siempre, O(1) de memoria extra";

    /// <inheritdoc />
    public void Sort<T>(T[] data, IComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(comparer);

        int n = data.Length;
        if (n < 2)
        {
            return;
        }

        // Construcción del max-heap de abajo hacia arriba en O(n)
        for (int i = (n / 2) - 1; i >= 0; i--)
        {
            SiftDown(data, i, n, comparer);
        }

        // Extrae el máximo al final y restaura el montículo en O(log n)
        for (int end = n - 1; end > 0; end--)
        {
            SortSupport.Swap(data, 0, end);
            SiftDown(data, 0, end, comparer);
        }
    }

    private static void SiftDown<T>(T[] items, int root, int count, IComparer<T> comparer)
    {
        while (true)
        {
            int left = (root * 2) + 1;
            if (left >= count)
            {
                break;
            }

            int largest = root;
            if (comparer.Compare(items[left], items[largest]) > 0)
            {
                largest = left;
            }

            int right = left + 1;
            if (right < count && comparer.Compare(items[right], items[largest]) > 0)
            {
                largest = right;
            }

            if (largest == root)
            {
                break;
            }

            SortSupport.Swap(items, root, largest);
            root = largest;
        }
    }
}
