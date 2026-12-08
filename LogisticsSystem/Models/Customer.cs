namespace LogisticsSystem.Models;

/// <summary>A customer that requests shipments.</summary>
public sealed class Customer
{
    /// <summary>Creates a customer.</summary>
    public Customer(string id, string name, string phone, string address, string zipCode = "")
    {
        Id = id;
        Name = name;
        Phone = phone;
        Address = address;
        ZipCode = zipCode ?? string.Empty;
    }

    /// <summary>Unique identifier (for example C-001).</summary>
    public string Id { get; }

    /// <summary>Full name.</summary>
    public string Name { get; }

    /// <summary>Contact phone.</summary>
    public string Phone { get; }

    /// <summary>Delivery address.</summary>
    public string Address { get; }

    /// <summary>ZIP code of the customer's address (the service zone where its packages are delivered by default).</summary>
    public string ZipCode { get; }

    /// <inheritdoc />
    public override string ToString() => $"{Id} - {Name}";
}
