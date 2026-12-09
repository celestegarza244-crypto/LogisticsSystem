namespace LogisticsSystem.Models;

/// <summary>Cliente que solicita envíos de paquetería.</summary>
public sealed class Customer
{
    /// <summary>Crea un cliente.</summary>
    public Customer(string id, string name, string phone, string address, string zipCode = "")
    {
        Id = id;
        Name = name;
        Phone = phone;
        Address = address;
        ZipCode = zipCode ?? string.Empty;
    }

    /// <summary>Identificador único (por ejemplo, C-001).</summary>
    public string Id { get; }

    /// <summary>Nombre completo.</summary>
    public string Name { get; }

    /// <summary>Teléfono de contacto.</summary>
    public string Phone { get; }

    /// <summary>Dirección de entrega.</summary>
    public string Address { get; }

    /// <summary>Código postal del domicilio (zona de servicio predeterminada para sus envíos).</summary>
    public string ZipCode { get; }

    /// <inheritdoc />
    public override string ToString() => $"{Id} - {Name}";
}
