namespace LogisticsSystem.Models;

/// <summary>A physical package identified by a unique tracking number.</summary>
public sealed class Package
{
    /// <summary>Creates a package from validated data.</summary>
    public Package(string trackingNumber, PackageDraft data, string? orderId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(trackingNumber);
        ArgumentNullException.ThrowIfNull(data);
        data.Validate();

        TrackingNumber = trackingNumber;
        WeightKg = data.WeightKg;
        LengthCm = data.LengthCm;
        WidthCm = data.WidthCm;
        HeightCm = data.HeightCm;
        DestinationZip = data.DestinationZip;
        Service = data.Service;
        OrderId = orderId;
        Status = ShipmentStatus.Received;
        Location = "Sin asignar";
    }

    /// <summary>Unique tracking number (key of the catalog).</summary>
    public string TrackingNumber { get; }

    /// <summary>Weight in kilograms.</summary>
    public double WeightKg { get; }

    /// <summary>Length in centimeters.</summary>
    public double LengthCm { get; }

    /// <summary>Width in centimeters.</summary>
    public double WidthCm { get; }

    /// <summary>Height in centimeters.</summary>
    public double HeightCm { get; }

    /// <summary>Destination ZIP code (5 digits).</summary>
    public string DestinationZip { get; }

    /// <summary>Service level.</summary>
    public ServiceType Service { get; }

    /// <summary>Identifier of the order that owns the package, or null for stand-alone inventory packages.</summary>
    public string? OrderId { get; }

    /// <summary>Current life-cycle state.</summary>
    public ShipmentStatus Status { get; set; }

    /// <summary>Position inside the warehouse (for example A-01-03).</summary>
    public string Location { get; set; }

    /// <summary>Volume in cubic centimeters.</summary>
    public double VolumeCm3 => LengthCm * WidthCm * HeightCm;
}
