using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;

namespace UtMarket.Core.UseCases;

/// <summary>
/// FetchSaleById: Retrieve a specific sale transaction by its unique database identifier.
/// SRP: Specialized in point lookup of aggregate roots.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    /// <summary>
    /// Searches for a sale record.
    /// </summary>
    /// <param name="id">Internal Sale ID.</param>
    /// <param name="ct">Asynchronous cancellation token.</param>
    /// <returns>The Sale domain model if found; otherwise, null.</returns>
    Task<Sale?> ExecuteAsync(int id, CancellationToken ct = default);
}
