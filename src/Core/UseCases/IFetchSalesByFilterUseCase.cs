using System.Collections.Generic;
using System.Threading;
using UtMarket.Core.Entities;

namespace UtMarket.Core.UseCases;

/// <summary>
/// FetchSalesByFilter: Retrieve sales based on domain criteria (Folio, Status, Date Range).
/// SRP: Orchestrates advanced search logic without infrastructure leaks.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    /// <summary>
    /// Executes a filtered search for sales.
    /// </summary>
    /// <param name="filter">Domain filtering object.</param>
    /// <param name="ct">Asynchronous cancellation token.</param>
    /// <returns>Filtered asynchronous stream of Domain Sales.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken ct = default);
}
