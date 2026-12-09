using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>Criterio para ordenar lotes de paquetes.</summary>
public enum SortCriterion
{
    /// <summary>Peso ascendente.</summary>
    Weight,

    /// <summary>Código postal de destino ascendente.</summary>
    ZipCode,

    /// <summary>Paquetes Express primero y luego por código postal.</summary>
    Urgency
}

/// <summary>
/// Comparadores de paquetes con desempate por número de guía único para garantizar un orden total.
/// </summary>
public static class PackageComparers
{
    /// <summary>Devuelve el comparador correspondiente al criterio elegido.</summary>
    public static IComparer<Package> For(SortCriterion criterion) => criterion switch
    {
        SortCriterion.Weight => new ByWeight(),
        SortCriterion.ZipCode => new ByZip(),
        SortCriterion.Urgency => new ByUrgency(),
        _ => throw new ArgumentOutOfRangeException(nameof(criterion))
    };

    /// <summary>Descripción legible de cada criterio para la interfaz.</summary>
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
            int result = string.CompareOrdinal(x!.DestinationZip, y!.DestinationZip);   // 5 dígitos: orden ordinal equivale al numérico
            return result != 0 ? result : string.CompareOrdinal(x.TrackingNumber, y.TrackingNumber);
        }
    }

    private sealed class ByUrgency : IComparer<Package>
    {
        public int Compare(Package? x, Package? y)
        {
            int result = y!.Service.CompareTo(x!.Service);   // Express (1) antes que Estándar (0)
            if (result != 0)
            {
                return result;
            }

            result = string.CompareOrdinal(x.DestinationZip, y.DestinationZip);
            return result != 0 ? result : string.CompareOrdinal(x.TrackingNumber, y.TrackingNumber);
        }
    }
}
