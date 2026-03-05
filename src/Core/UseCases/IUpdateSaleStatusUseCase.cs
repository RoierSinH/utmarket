using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;

namespace UtMarket.Core.UseCases;

/// <summary>
/// UpdateSaleStatus: Update ONLY the status property of an existing sale.
/// SRP: Specialized in state transition logic for the Sale aggregate.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Changes the status of a sale.
    /// </summary>
    /// <param name="id">Internal Sale ID.</param>
    /// <param name="newStatus">Target SaleStatus.</param>
    /// <param name="ct">Asynchronous cancellation token.</param>
    /// <returns>True if the status was successfully updated.</returns>
    Task<bool> ExecuteAsync(int id, SaleStatus newStatus, CancellationToken ct = default);
}
