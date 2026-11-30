namespace LogisticsSystem.DataStructures;

/// <summary>Raised when an element is requested from an empty structure.</summary>
public sealed class EmptyStructureException : InvalidOperationException
{
    public EmptyStructureException(string structureName)
        : base($"La estructura '{structureName}' está vacía.") { }
}

/// <summary>Raised when an element is inserted into a structure that has no free room.</summary>
public sealed class StructureFullException : InvalidOperationException
{
    public StructureFullException(string structureName)
        : base($"La estructura '{structureName}' está llena (desbordamiento).") { }
}

/// <summary>Raised when a key already exists in an index.</summary>
public sealed class DuplicateKeyException : InvalidOperationException
{
    public DuplicateKeyException(string key)
        : base($"La clave '{key}' ya existe.") => Key = key;

    /// <summary>The duplicated key.</summary>
    public string Key { get; }
}
