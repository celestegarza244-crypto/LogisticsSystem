namespace LogisticsSystem.Models;

/// <summary>Data entered by the operator before a package receives its tracking number.</summary>
public sealed record PackageDraft(
    double WeightKg,
    double LengthCm,
    double WidthCm,
    double HeightCm,
    string DestinationZip,
    ServiceType Service)
{
    /// <summary>Throws <see cref="ArgumentException"/> when a field is invalid.</summary>
    public void Validate()
    {
        if (!double.IsFinite(WeightKg) || WeightKg <= 0 || WeightKg > 1000)
        {
            throw new ArgumentException("El peso debe ser mayor que 0 y de máximo 1000 kg.");
        }

        if (!double.IsFinite(LengthCm) || !double.IsFinite(WidthCm) || !double.IsFinite(HeightCm)
            || LengthCm <= 0 || WidthCm <= 0 || HeightCm <= 0)
        {
            throw new ArgumentException("Las dimensiones deben ser mayores que 0 cm.");
        }

        if (string.IsNullOrWhiteSpace(DestinationZip) || DestinationZip.Length != 5)
        {
            throw new ArgumentException("El código postal de destino debe tener exactamente 5 dígitos.");
        }

        foreach (char c in DestinationZip)
        {
            if (c < '0' || c > '9')
            {
                throw new ArgumentException("El código postal de destino solo debe contener dígitos.");
            }
        }
    }
}
