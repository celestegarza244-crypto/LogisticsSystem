namespace LogisticsSystem.Services;

/// <summary>Utilidades compartidas por los algoritmos de ordenamiento.</summary>
internal static class SortSupport
{
    /// <summary>Intercambia dos posiciones en un arreglo.</summary>
    public static void Swap<T>(T[] items, int i, int j)
    {
        (items[i], items[j]) = (items[j], items[i]);
    }

    /// <summary>Ordenamiento por inserción directa en items[low..high] para subarreglos pequeños.</summary>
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

    /// <summary>True si el arreglo está ordenado de forma no decreciente. O(n).</summary>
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
