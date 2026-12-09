namespace LogisticsSystem.Models;

/// <summary>Paquete físico identificado por un número de guía único.</summary>
public sealed class Package
{
    /// <summary>Crea un paquete a partir de un borrador validado.</summary>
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

    /// <summary>Número de guía único (clave en el catálogo).</summary>
    public string TrackingNumber { get; }

    /// <summary>Peso en kilogramos.</summary>
    public double WeightKg { get; }

    /// <summary>Largo en centímetros.</summary>
    public double LengthCm { get; }

    /// <summary>Ancho en centímetros.</summary>
    public double WidthCm { get; }

    /// <summary>Alto en centímetros.</summary>
    public double HeightCm { get; }

    /// <summary>Código postal de destino (5 dígitos).</summary>
    public string DestinationZip { get; }

    /// <summary>Nivel de servicio.</summary>
    public ServiceType Service { get; }

    /// <summary>Identificador del pedido al que pertenece, o null si es stock de bodega.</summary>
    public string? OrderId { get; }

    /// <summary>Estado actual del paquete.</summary>
    public ShipmentStatus Status { get; set; }

    /// <summary>Ubicación física en almacén (por ejemplo, A-01-03).</summary>
    public string Location { get; set; }

    /// <summary>Volumen en centímetros cúbicos.</summary>
    public double VolumeCm3 => LengthCm * WidthCm * HeightCm;
}
