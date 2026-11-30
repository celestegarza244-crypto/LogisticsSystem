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
    public WarehouseService(PackageCatalog catalog, int staticBufferCapacity = 10)
    {
        Catalog = catalog;
        Buffer = new StaticBuffer<Order>(staticBufferCapacity);
    }

    /// <summary>Catalog where every package of every order is indexed.</summary>
    public PackageCatalog Catalog { get; }

    /// <summary>Reception buffer (static or dynamic).</summary>
    public IReceivingBuffer<Order> Buffer { get; private set; }

    /// <summary>Registers a customer and assigns it an identifier.</summary>
    public Customer RegisterCustomer(string name, string phone, string address)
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

        _customerSequence++;
        Customer customer = new($"C-{_customerSequence:000}", name.Trim(), phone.Trim(), address.Trim());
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
