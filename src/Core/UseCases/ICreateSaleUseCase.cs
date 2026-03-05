using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;

namespace UtMarket.Core.UseCases;

/// <summary>
/// CreateSale: Orchestrates the logic for creating and persisting a new sale transaction.
/// SRP: Handles the creation of the Sale aggregate and its details.
/// </summary>
public interface ICreateSaleUseCase
{
    /// <summary>
    /// Persists a new sale in the system.
    /// </summary>
    /// <param name="sale">Domain Sale object to be created.</param>
    /// <param name="ct">Asynchronous cancellation token.</param>
    /// <returns>The created Sale with its database-generated ID and folio.</returns>
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken ct = default);
}
