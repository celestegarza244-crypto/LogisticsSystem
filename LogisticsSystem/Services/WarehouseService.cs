using LogisticsSystem.Abstractions;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Services;

/// <summary>
/// Reception and warehouse logic: customers, creation of orders, reception buffer and inventory.
/// </summary>
public sealed class WarehouseService
{
    private readonly ChainedHashTable<Customer> _customerIndex = new();
    private readonly DynamicArray<Customer> _customerList = new();
    private readonly Random _random = new();
    private int _customerSequence;
    private int _orderSequence;
    private long _arrivalSequence;

    /// <summary>Creates the service with a static buffer of the given capacity.</summary>
    /// <param name="catalog">Index of packages.</param>
    /// <param name="staticBufferCapacity">Capacity of the initial reception buffer.</param>
    /// <param name="network">
    /// Logistics network. When it is given, customers and packages must belong to a delivery zone of the network
    /// (a ZIP code that the company covers). When it is null no coverage check is made.
    /// </param>
    public WarehouseService(PackageCatalog catalog, int staticBufferCapacity = 10, DistributionNetwork? network = null)
    {
        Catalog = catalog;
        Network = network;
        Buffer = new StaticBuffer<Order>(staticBufferCapacity);
    }

    /// <summary>Network used to validate the coverage of destination ZIP codes (null: no validation).</summary>
    public DistributionNetwork? Network { get; }

    /// <summary>Location text of a package that has just arrived at the warehouse.</summary>
    public const string ReceptionLocation = "Recepción";

    /// <summary>
    /// Throws <see cref="ArgumentException"/> when the network does not cover the ZIP code
    /// (no delivery node owns it). Does nothing when the service has no network.
    /// </summary>
    public void EnsureCovered(string zipCode)
    {
        if (Network is not null && !Network.HasCoverage(zipCode))
        {
            throw new ArgumentException(
                $"El C.P. {zipCode} no está en la zona de cobertura. Zonas con servicio: {DescribeCoverage()}.");
        }
    }

    /// <summary>Lists the covered ZIP codes with their zone name, for error and help messages.</summary>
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

    /// <summary>Catalog where every package of every order is indexed.</summary>
    public PackageCatalog Catalog { get; }

    /// <summary>Reception buffer (static or dynamic).</summary>
    public IReceivingBuffer<Order> Buffer { get; private set; }

    /// <summary>Registers a customer and assigns it an identifier.</summary>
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
            // With a network the customer must live in a covered zone, otherwise its orders could never be delivered.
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

    /// <summary>Finds a customer by identifier (hash lookup, O(1) on average).</summary>
    public Customer? FindCustomer(string id) =>
        _customerIndex.TryGet(id, out Customer? customer) ? customer : null;

    /// <summary>Returns all customers in registration order.</summary>
    public Customer[] GetCustomers() => _customerList.ToArray();

    /// <summary>
    /// Creates an order with its packages, stores it in the reception buffer and indexes the packages
    /// in the catalog. Nothing is registered when the buffer overflows.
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
    /// Replaces the reception buffer. Only allowed while the current buffer is empty so that no order is lost.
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

    /// <summary>Inventory of packages stored in the warehouse (every indexed package).</summary>
    public Package[] GetInventory() => Catalog.GetAll();

    /// <summary>Generates a unique tracking number: "MX" followed by 10 random digits.</summary>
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
