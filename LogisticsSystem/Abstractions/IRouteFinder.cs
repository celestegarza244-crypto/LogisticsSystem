using LogisticsSystem.Models;

namespace LogisticsSystem.Abstractions;

/// <summary>
/// Contrato abstracto de un algoritmo de ruta más corta sobre la red logística (Fase 5).
/// </summary>
public interface IRouteFinder
{
    /// <summary>
    /// Calcula la ruta de distancia mínima entre dos nodos.
    /// Lanza <see cref="ArgumentOutOfRangeException"/> si algún índice no existe en la red.
    /// Si no hay camino conectado, devuelve <see cref="RouteResult.Found"/> = false sin lanzar excepción.
    /// </summary>
    /// <param name="originIndex">Índice base cero del nodo origen.</param>
    /// <param name="destinationIndex">Índice base cero del nodo destino.</param>
    /// <param name="recordTrace">Si es true, guarda la traza paso a paso del algoritmo en el resultado.</param>
    RouteResult FindShortestPath(int originIndex, int destinationIndex, bool recordTrace = true);
}
