using System.Diagnostics.CodeAnalysis;

namespace LogisticsSystem.Abstractions;

/// <summary>
/// Contrato abstracto de un índice clave/valor con claves de texto (por ejemplo, números de guía).
/// Implementaciones: árbol binario de búsqueda, tabla hash encadenada y lista secuencial.
/// </summary>
/// <typeparam name="TValue">Tipo de los valores almacenados.</typeparam>
public interface IIndex<TValue>
{
    /// <summary>Nombre descriptivo de la estructura interna.</summary>
    string Name { get; }

    /// <summary>Cantidad de registros almacenados.</summary>
    int Count { get; }

    /// <summary>Comparaciones de clave realizadas desde el último reinicio (métrica empírica).</summary>
    long Comparisons { get; }

    /// <summary>Reinicia el contador de comparaciones a cero.</summary>
    void ResetComparisons();

    /// <summary>
    /// Inserta un nuevo registro. Lanza <c>DuplicateKeyException</c> si la clave ya existe y
    /// <see cref="ArgumentNullException"/> si es nula.
    /// </summary>
    void Insert(string key, TValue value);

    /// <summary>Busca una clave. Lanza <see cref="ArgumentNullException"/> si la clave es nula.</summary>
    bool TryGet(string key, [MaybeNullWhen(false)] out TValue value);

    /// <summary>
    /// Elimina el registro de la clave indicada. Devuelve false si no existe.
    /// Lanza <see cref="ArgumentNullException"/> si la clave es nula.
    /// </summary>
    bool Remove(string key);

    /// <summary>Devuelve todos los valores almacenados (el orden depende de la estructura).</summary>
    TValue[] ToArray();
}
