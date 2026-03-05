using System.Threading;
using System.Threading.Tasks;

namespace UtMarket.Core.UseCases;

/// <summary>
/// Specific use case for performing an atomic stock update for a product.
/// </summary>
public interface IUpdateProductStockUseCase
{
    /// <summary>
    /// Executes the stock update.
    /// </summary>
    /// <param name="id">Product ID.</param>
    /// <param name="newQuantity">New stock quantity.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>True if the stock was updated.</returns>
    Task<bool> ExecuteAsync(int id, int newQuantity, CancellationToken ct = default);
}
