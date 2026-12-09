using LogisticsSystem.Abstractions;

namespace LogisticsSystem.Services;

/// <summary>MergeSort de referencia: O(n log n) en todos los casos, estable y O(n) de memoria auxiliar.</summary>
public sealed class MergeSorter : ISortAlgorithm
{
    /// <inheritdoc />
    public string Name => "MergeSort";

    /// <inheritdoc />
    public string Complexity => "O(n log n) siempre, O(n) de memoria extra";

    /// <inheritdoc />
    public void Sort<T>(T[] data, IComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(comparer);

        if (data.Length < 2)
        {
            return;
        }

        SortRange(data, new T[data.Length], 0, data.Length - 1, comparer);
    }

    private static void SortRange<T>(T[] items, T[] buffer, int low, int high, IComparer<T> comparer)
    {
        if (high <= low)
        {
            return;
        }

        int middle = low + (high - low) / 2;
        SortRange(items, buffer, low, middle, comparer);
        SortRange(items, buffer, middle + 1, high, comparer);

        if (comparer.Compare(items[middle], items[middle + 1]) <= 0)
        {
            return;   // ambas mitades ya quedaron ordenadas
        }

        for (int k = low; k <= high; k++)
        {
            buffer[k] = items[k];
        }

        int left = low;
        int right = middle + 1;
        for (int k = low; k <= high; k++)
        {
            if (left > middle)
            {
                items[k] = buffer[right++];
            }
            else if (right > high)
            {
                items[k] = buffer[left++];
            }
            else if (comparer.Compare(buffer[right], buffer[left]) < 0)
            {
                items[k] = buffer[right++];
            }
            else
            {
                items[k] = buffer[left++];
            }
        }
    }
}
