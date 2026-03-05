using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;

namespace UtMarket.Core.UseCases;

/// <summary>
/// Use case for updating an existing product's information.
/// </summary>
public interface IUpdateProductUseCase
{
    /// <summary>
    /// Executes the update operation.
    /// </summary>
    /// <param name="product">Updated domain model.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>True if the update was successful.</returns>
    Task<bool> ExecuteAsync(Product product, CancellationToken ct = default);
}
