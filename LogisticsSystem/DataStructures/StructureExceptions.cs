namespace LogisticsSystem.DataStructures;

/// <summary>Raised when an element is requested from an empty structure.</summary>
public sealed class EmptyStructureException : InvalidOperationException
{
    /// <summary>Creates the exception for the named structure.</summary>
    /// <param name="structureName">Name shown in the message (for example "pila").</param>
    public EmptyStructureException(string structureName)
        : base($"La estructura '{structureName}' está vacía.") { }
}

/// <summary>Raised when an element is inserted into a structure that has no free room.</summary>
public sealed class StructureFullException : InvalidOperationException
{
    /// <summary>Creates the exception for the named structure.</summary>
    /// <param name="structureName">Name shown in the message (for example "buffer de recepción").</param>
    public StructureFullException(string structureName)
        : base($"La estructura '{structureName}' está llena (desbordamiento).") { }
}

/// <summary>Raised when a key already exists in an index.</summary>
public sealed class DuplicateKeyException : InvalidOperationException
{
    /// <summary>Creates the exception for the repeated key.</summary>
    /// <param name="key">The key that already exists.</param>
    public DuplicateKeyException(string key)
        : base($"La clave '{key}' ya existe.") => Key = key;

    /// <summary>The duplicated key.</summary>
    public string Key { get; }
}
