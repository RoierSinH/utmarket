using System.Collections.Generic;
using System.Threading;
using UtMarket.Core.Entities;

namespace UtMarket.Core.UseCases;

/// <summary>
/// Contrato para el caso de uso de alertas de bajo inventario.
/// </summary>
public interface ILowStockAlertUseCase
{
    /// <summary>
    /// Ejecuta la detección de productos con stock crítico.
    /// </summary>
    /// <param name="threshold">Umbral máximo de stock.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Flujo asíncrono de productos bajo el umbral.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(int threshold, CancellationToken ct = default);
}
