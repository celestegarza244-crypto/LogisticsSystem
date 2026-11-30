using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>Criterion used to classify batches of packages.</summary>
public enum SortCriterion
{
    /// <summary>Ascending weight.</summary>
    Weight,

    /// <summary>Ascending destination ZIP code.</summary>
    ZipCode,

    /// <summary>Express packages first, then by ZIP code.</summary>
    Urgency
}

/// <summary>
/// Comparers of packages. All of them break ties by tracking number (unique), so the order is total
/// and the result does not depend on whether the algorithm is stable.
/// </summary>
public static class PackageComparers
{
    /// <summary>Returns the comparer of a criterion.</summary>
    public static IComparer<Package> For(SortCriterion criterion) => criterion switch
    {
        SortCriterion.Weight => new ByWeight(),
        SortCriterion.ZipCode => new ByZip(),
        SortCriterion.Urgency => new ByUrgency(),
        _ => throw new ArgumentOutOfRangeException(nameof(criterion))
    };

    /// <summary>Text shown to the user for each criterion.</summary>
    public static string Describe(SortCriterion criterion) => criterion switch
    {
        SortCriterion.Weight => "peso",
        SortCriterion.ZipCode => "código postal",
        SortCriterion.Urgency => "urgencia (Express primero)",
        _ => throw new ArgumentOutOfRangeException(nameof(criterion))
    };

    private sealed class ByWeight : IComparer<Package>
    {
        public int Compare(Package? x, Package? y)
        {
            int result = x!.WeightKg.CompareTo(y!.WeightKg);
            return result != 0 ? result : string.CompareOrdinal(x.TrackingNumber, y.TrackingNumber);
        }
    }

    private sealed class ByZip : IComparer<Package>
    {
        public int Compare(Package? x, Package? y)
        {
            int result = string.CompareOrdinal(x!.DestinationZip, y!.DestinationZip);   // 5 digits: ordinal = numeric
            return result != 0 ? result : string.CompareOrdinal(x.TrackingNumber, y.TrackingNumber);
        }
    }

    private sealed class ByUrgency : IComparer<Package>
    {
        public int Compare(Package? x, Package? y)
        {
            int result = y!.Service.CompareTo(x!.Service);   // Express (1) before Standard (0)
            if (result != 0)
            {
                return result;
            }

            result = string.CompareOrdinal(x.DestinationZip, y.DestinationZip);
            return result != 0 ? result : string.CompareOrdinal(x.TrackingNumber, y.TrackingNumber);
        }
    }
}
