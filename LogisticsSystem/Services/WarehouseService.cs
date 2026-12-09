using LogisticsSystem.Abstractions;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Lógica de recepción y almacén: alta de clientes, creación de pedidos, buffer circular e inventario.
/// </summary>
public sealed class WarehouseService
{
    private readonly ChainedHashTable<Customer> _customerIndex = new();
    private readonly DynamicArray<Customer> _customerList = new();
    private readonly Random _random = new();
    private int _customerSequence;
    private int _orderSequence;
    private long _arrivalSequence;

    /// <summary>Crea el servicio con un buffer estático de la capacidad indicada.</summary>
    /// <param name="catalog">Índice del catálogo de paquetes.</param>
    /// <param name="staticBufferCapacity">Capacidad inicial del buffer de recepción.</param>
    /// <param name="network">
    /// Red logística para validar cobertura por C.P.; si es null no se valida cobertura.
    /// </param>
    public WarehouseService(PackageCatalog catalog, int staticBufferCapacity = 10, DistributionNetwork? network = null)
    {
        Catalog = catalog;
        Network = network;
        Buffer = new StaticBuffer<Order>(staticBufferCapacity);
    }

    /// <summary>Red utilizada para validar cobertura de códigos postales (null: sin validación).</summary>
    public DistributionNetwork? Network { get; }

    /// <summary>Ubicación inicial de un paquete recién recibido en almacén.</summary>
    public const string ReceptionLocation = "Recepción";

    /// <summary>
    /// Lanza <see cref="ArgumentException"/> si la red no cubre el código postal indicado.
    /// No hace nada si el servicio no tiene red asignada.
    /// </summary>
    public void EnsureCovered(string zipCode)
    {
        if (Network is not null && !Network.HasCoverage(zipCode))
        {
            throw new ArgumentException(
                $"El C.P. {zipCode} no está en la zona de cobertura. Zonas con servicio: {DescribeCoverage()}.");
        }
    }

    /// <summary>Lista los códigos postales con cobertura y su nombre de zona para mensajes de aviso.</summary>
    public string DescribeCoverage()
    {
        if (Network is null)
        {
            return "sin restricción";
        }

        DistributionNode[] zones = Network.GetDeliveryZones();
        if (zones.Length == 0)
        {
            return "ninguna (agrega nodos de entrega con C.P. en la pestaña 4)";
        }

        string[] parts = new string[zones.Length];
        for (int i = 0; i < zones.Length; i++)
        {
            parts[i] = Network.DescribeZip(zones[i].ZipCode);
        }

        return string.Join(", ", parts);
    }

    /// <summary>Catálogo donde se indexan todos los paquetes registrados.</summary>
    public PackageCatalog Catalog { get; }

    /// <summary>Buffer de recepción activo (estático o dinámico).</summary>
    public IReceivingBuffer<Order> Buffer { get; private set; }

    /// <summary>Registra un cliente y le asigna un identificador consecutivo.</summary>
    public Customer RegisterCustomer(string name, string phone, string address, string zipCode = "")
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("El nombre del cliente es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new ArgumentException("El teléfono del cliente es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            throw new ArgumentException("La dirección del cliente es obligatoria.");
        }

        string zip = zipCode?.Trim() ?? string.Empty;
        if (Network is not null)
        {
            // Con red activa, el cliente debe vivir en una zona con cobertura de entrega
            if (zip.Length == 0)
            {
                throw new ArgumentException("Elige la zona (C.P.) del cliente.");
            }

            EnsureCovered(zip);
        }

        _customerSequence++;
        Customer customer = new($"C-{_customerSequence:000}", name.Trim(), phone.Trim(), address.Trim(), zip);
        _customerIndex.Insert(customer.Id, customer);
        _customerList.Add(customer);
        return customer;
    }

    /// <summary>Busca un cliente por identificador mediante tabla hash en O(1) promedio.</summary>
    public Customer? FindCustomer(string id) =>
        _customerIndex.TryGet(id, out Customer? customer) ? customer : null;

    /// <summary>Devuelve todos los clientes en orden de registro.</summary>
    public Customer[] GetCustomers() => _customerList.ToArray();

    /// <summary>
    /// Crea un pedido con sus paquetes, lo guarda en el buffer de recepción e indexa sus guías.
    /// Si el buffer se desborda, no registra nada.
    /// </summary>
    public Order CreateOrder(Customer customer, PackageDraft[] drafts)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(drafts);
        if (drafts.Length == 0)
        {
            throw new ArgumentException("Agrega al menos un paquete al pedido.");
        }

        foreach (PackageDraft draft in drafts)
        {
            draft.Validate();
            EnsureCovered(draft.DestinationZip);
        }

        if (Buffer.IsFull)
        {
            throw new StructureFullException("buffer de recepción");
        }

        string orderId = $"ORD-{_orderSequence + 1:0000}";
        Package[] packages = new Package[drafts.Length];
        for (int i = 0; i < drafts.Length; i++)
        {
            packages[i] = new Package(GenerateTrackingNumber(), drafts[i], orderId);
        }

        _orderSequence++;
        _arrivalSequence++;
        Order order = new(orderId, customer, packages, _arrivalSequence);

        if (!Buffer.TryEnqueue(order))
        {
            throw new StructureFullException("buffer de recepción");
        }

        foreach (Package package in packages)
        {
            package.Location = ReceptionLocation;
            Catalog.Register(package);
        }

        return order;
    }

    /// <summary>
    /// Reemplaza el buffer de recepción (solo se permite cuando está vacío para no perder pedidos).
    /// </summary>
    public bool ConfigureBuffer(bool dynamicMode, int capacity)
    {
        if (!Buffer.IsEmpty)
        {
            return false;
        }

        Buffer = dynamicMode
            ? new DynamicBuffer<Order>(Math.Max(capacity, 1))
            : new StaticBuffer<Order>(Math.Max(capacity, 1));
        return true;
    }

    /// <summary>Inventario completo de paquetes indexados en el almacén.</summary>
    public Package[] GetInventory() => Catalog.GetAll();

    /// <summary>Genera un número de guía único con formato "MX" seguido de 10 dígitos aleatorios.</summary>
    public string GenerateTrackingNumber()
    {
        while (true)
        {
            string candidate = "MX" + _random.NextInt64(1_000_000_000L, 9_999_999_999L).ToString();
            if (!Catalog.Contains(candidate))
            {
                return candidate;
            }
        }
    }
}
