namespace LogisticsSystem.DataStructures;

/// <summary>Se lanza al solicitar un elemento de una estructura vacía.</summary>
public sealed class EmptyStructureException : InvalidOperationException
{
    /// <summary>Crea la excepción para la estructura indicada.</summary>
    /// <param name="structureName">Nombre mostrado en el mensaje (por ejemplo, "pila").</param>
    public EmptyStructureException(string structureName)
        : base($"La estructura '{structureName}' está vacía.") { }
}

/// <summary>Se lanza al intentar insertar en una estructura sin espacio disponible.</summary>
public sealed class StructureFullException : InvalidOperationException
{
    /// <summary>Crea la excepción para la estructura indicada.</summary>
    /// <param name="structureName">Nombre mostrado en el mensaje (por ejemplo, "buffer de recepción").</param>
    public StructureFullException(string structureName)
        : base($"La estructura '{structureName}' está llena (desbordamiento).") { }
}

/// <summary>Se lanza cuando una clave ya existe en un índice.</summary>
public sealed class DuplicateKeyException : InvalidOperationException
{
    /// <summary>Crea la excepción para la clave repetida.</summary>
    /// <param name="key">Clave que ya estaba registrada.</param>
    public DuplicateKeyException(string key)
        : base($"La clave '{key}' ya existe.") => Key = key;

    /// <summary>Clave duplicada.</summary>
    public string Key { get; }
}
