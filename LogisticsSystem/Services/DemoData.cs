using System.Text.Json;
using System.Text.Json.Serialization;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Carga datos ficticios (flota, red de distribución, clientes y pedidos iniciales)
/// desde <c>Data/demo_data.json</c> usando <see cref="JsonSerializer"/> y arreglos planos.
/// </summary>
public static class DemoData
{
    /// <summary>Código postal del almacén central (Frontera).</summary>
    public const string WarehouseZip = "25600";

    /// <summary>Código postal del centro de acopio Monclova.</summary>
    public const string MonclovaCenterZip = "25700";

    /// <summary>Código postal del centro de acopio Castaños.</summary>
    public const string CastanosCenterZip = "25870";

    /// <summary>Zona de servicio "Col. Centro".</summary>
    public const string CentroZip = "25000";

    /// <summary>Zona de servicio "Col. Guadalupe".</summary>
    public const string GuadalupeZip = "25750";

    /// <summary>Zona de servicio "Col. Hidalgo".</summary>
    public const string HidalgoZip = "25871";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>Ruta predeterminada del archivo JSON con los datos de prueba.</summary>
    public static string DefaultJsonPath => Path.Combine(AppContext.BaseDirectory, "Data", "demo_data.json");

    /// <summary>Carga vehículos, red logística y clientes desde el archivo JSON.</summary>
    public static void Seed(WarehouseService warehouse, VehicleFleet fleet, DistributionNetwork network, string? jsonPath = null)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(fleet);
        ArgumentNullException.ThrowIfNull(network);

        DemoDataset dataset = LoadDataset(jsonPath);

        for (int i = 0; i < dataset.Vehicles.Length; i++)
        {
            VehicleDto v = dataset.Vehicles[i];
            fleet.Add(new Vehicle(v.Plate, v.Description, v.CapacityKg, v.CapacityM3));
        }

        DistributionNode[] createdNodes = new DistributionNode[dataset.Nodes.Length];
        for (int i = 0; i < dataset.Nodes.Length; i++)
        {
            NodeDto n = dataset.Nodes[i];
            createdNodes[i] = network.AddNode(n.Name, n.Type, n.ZipCode);
        }

        for (int i = 0; i < dataset.Roads.Length; i++)
        {
            RoadDto r = dataset.Roads[i];
            network.AddRoad(createdNodes[r.FromIndex].Index, createdNodes[r.ToIndex].Index, r.DistanceKm, r.TwoWay);
        }

        // Los clientes se registran después de la red porque el almacén valida cobertura por C.P.
        for (int i = 0; i < dataset.Customers.Length; i++)
        {
            CustomerDto c = dataset.Customers[i];
            warehouse.RegisterCustomer(c.Name, c.Phone, c.Address, c.ZipCode);
        }
    }

    /// <summary>
    /// Registra los pedidos iniciales definidos en el JSON para los clientes cargados.
    /// No hace nada si no existen clientes registrados.
    /// </summary>
    public static void SeedOrders(DispatchService dispatch, WarehouseService warehouse, string? jsonPath = null)
    {
        ArgumentNullException.ThrowIfNull(dispatch);
        ArgumentNullException.ThrowIfNull(warehouse);

        DemoDataset dataset = LoadDataset(jsonPath);
        Customer[] customers = warehouse.GetCustomers();
        if (customers.Length == 0 || dataset.Orders.Length == 0)
        {
            return;
        }

        for (int i = 0; i < dataset.Orders.Length; i++)
        {
            OrderDto orderDto = dataset.Orders[i];
            if (orderDto.CustomerIndex < 0 || orderDto.CustomerIndex >= customers.Length || orderDto.Packages.Length == 0)
            {
                continue;
            }

            PackageDraft[] drafts = new PackageDraft[orderDto.Packages.Length];
            for (int j = 0; j < orderDto.Packages.Length; j++)
            {
                PackageDto p = orderDto.Packages[j];
                drafts[j] = new PackageDraft(p.WeightKg, p.LengthCm, p.WidthCm, p.HeightCm, p.DestinationZip, p.Service);
            }

            dispatch.SubmitOrder(customers[orderDto.CustomerIndex], drafts);
        }
    }

    /// <summary>
    /// Genera un paquete aleatorio para stock de bodega hacia una zona válida de la red,
    /// con dimensiones proporcionales a su peso.
    /// </summary>
    public static PackageDraft RandomDraft(Random random, DistributionNode[] zones)
    {
        ArgumentNullException.ThrowIfNull(random);
        ArgumentNullException.ThrowIfNull(zones);
        if (zones.Length == 0)
        {
            throw new InvalidOperationException("La red no tiene zonas de entrega con C.P. Agrega nodos de entrega en la pestaña Red y Unidades.");
        }

        double weight = Math.Round(0.3 + Math.Pow(random.NextDouble(), 2) * 29.7, 1);
        double side = Math.Round(15 + Math.Cbrt(weight) * 12);
        double length = side + random.Next(0, 15);
        double height = Math.Max(8, Math.Round(side * 0.6));
        string zip = zones[random.Next(zones.Length)].ZipCode;
        ServiceType service = random.Next(4) == 0 ? ServiceType.Express : ServiceType.Standard;
        return new PackageDraft(weight, length, side, height, zip, service);
    }

    /// <summary>Código de estante en bodega: un pasillo por zona (A, B, C...), fila y nivel.</summary>
    public static string ShelfFor(Random random, DistributionNode[] zones, string zip)
    {
        ArgumentNullException.ThrowIfNull(random);
        ArgumentNullException.ThrowIfNull(zones);
        int aisle = 0;
        for (int i = 0; i < zones.Length; i++)
        {
            if (zones[i].ZipCode == zip)
            {
                aisle = i;
                break;
            }
        }

        char letter = (char)('A' + aisle % 26);
        return $"{letter}-{random.Next(1, 21):00}-{random.Next(1, 5):00}";
    }

    private static DemoDataset LoadDataset(string? jsonPath)
    {
        string path = string.IsNullOrWhiteSpace(jsonPath) ? DefaultJsonPath : jsonPath;
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"No se encontró el archivo de datos precargados en '{path}'. Verifica que Data/demo_data.json esté copiado al directorio de salida.",
                path);
        }

        string json = File.ReadAllText(path);
        DemoDataset? dataset = JsonSerializer.Deserialize<DemoDataset>(json, JsonOptions);
        if (dataset is null)
        {
            throw new InvalidOperationException($"El archivo '{path}' no contiene un formato JSON válido.");
        }

        return dataset;
    }

    private sealed class DemoDataset
    {
        public VehicleDto[] Vehicles { get; set; } = Array.Empty<VehicleDto>();
        public NodeDto[] Nodes { get; set; } = Array.Empty<NodeDto>();
        public RoadDto[] Roads { get; set; } = Array.Empty<RoadDto>();
        public CustomerDto[] Customers { get; set; } = Array.Empty<CustomerDto>();
        public OrderDto[] Orders { get; set; } = Array.Empty<OrderDto>();
    }

    private sealed class VehicleDto
    {
        public string Plate { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double CapacityKg { get; set; }
        public double CapacityM3 { get; set; }
    }

    private sealed class NodeDto
    {
        public string Name { get; set; } = string.Empty;
        public NodeType Type { get; set; }
        public string ZipCode { get; set; } = string.Empty;
    }

    private sealed class RoadDto
    {
        public int FromIndex { get; set; }
        public int ToIndex { get; set; }
        public double DistanceKm { get; set; }
        public bool TwoWay { get; set; }
    }

    private sealed class CustomerDto
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
    }

    private sealed class OrderDto
    {
        public int CustomerIndex { get; set; }
        public PackageDto[] Packages { get; set; } = Array.Empty<PackageDto>();
    }

    private sealed class PackageDto
    {
        public double WeightKg { get; set; }
        public double LengthCm { get; set; }
        public double WidthCm { get; set; }
        public double HeightCm { get; set; }
        public string DestinationZip { get; set; } = string.Empty;
        public ServiceType Service { get; set; }
    }
}
