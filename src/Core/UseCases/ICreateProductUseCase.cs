using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;

namespace UtMarket.Core.UseCases;

/// <summary>
/// Use case for registering a new product in the system.
/// </summary>
public interface ICreateProductUseCase
{
    /// <summary>
    /// Executes the product creation logic.
    /// </summary>
    /// <param name="product">Domain model to persist.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>True if the creation was successful.</returns>
    Task<bool> ExecuteAsync(Product product, CancellationToken ct = default);
}
