using System.Collections.Generic;
using System.Threading;
using UtMarket.Core.Entities;

namespace UtMarket.Core.UseCases;

/// <summary>
/// Use case for retrieving all available products in the system.
/// </summary>
public interface IGetAllProductsUseCase
{
    /// <summary>
    /// Executes the streaming of all products.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Async stream of products.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default);
}
