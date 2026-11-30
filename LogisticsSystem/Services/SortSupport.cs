namespace LogisticsSystem.Services;

/// <summary>Helpers shared by the sorting algorithms.</summary>
internal static class SortSupport
{
    /// <summary>Swaps two positions of an array.</summary>
    public static void Swap<T>(T[] items, int i, int j)
    {
        (items[i], items[j]) = (items[j], items[i]);
    }

    /// <summary>Straight insertion sort over items[low..high]. O(k²) with k = high - low + 1.</summary>
    public static void InsertionSortRange<T>(T[] items, int low, int high, IComparer<T> comparer)
    {
        for (int i = low + 1; i <= high; i++)
        {
            T current = items[i];
            int j = i - 1;
            while (j >= low && comparer.Compare(items[j], current) > 0)
            {
                items[j + 1] = items[j];
                j--;
            }

            items[j + 1] = current;
        }
    }

    /// <summary>True when the array is in non-decreasing order. O(n).</summary>
    public static bool IsSorted<T>(T[] items, IComparer<T> comparer)
    {
        for (int i = 1; i < items.Length; i++)
        {
            if (comparer.Compare(items[i - 1], items[i]) > 0)
            {
                return false;
            }
        }

        return true;
    }
}
