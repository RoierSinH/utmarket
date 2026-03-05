using System.Collections.Generic;
using System.Threading;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;

namespace UtMarket.Core.UseCases;

/// <summary>
/// Use case for retrieving products based on dynamic filter criteria.
/// </summary>
public interface ISearchProductsUseCase
{
    /// <summary>
    /// Executes the search based on filters.
    /// </summary>
    /// <param name="filter">Search criteria (Record DTO).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Filtered async stream of products.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken ct = default);
}
