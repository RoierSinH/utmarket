using System.Collections.Generic;
using System.Threading;
using UtMarket.Core.Entities;

namespace UtMarket.Core.UseCases;

/// <summary>
/// FetchAllSales: Retrieve all sales records as an asynchronous stream.
/// SRP: Exclusively handles high-volume data streaming of transactions.
/// </summary>
public interface IFetchAllSalesUseCase
{
    /// <summary>
    /// Executes the retrieval of all recorded sales.
    /// </summary>
    /// <param name="ct">Asynchronous cancellation token.</param>
    /// <returns>Asynchronous stream of Domain Sales.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken ct = default);
}
