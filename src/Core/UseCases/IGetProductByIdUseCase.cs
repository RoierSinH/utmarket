using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;

namespace UtMarket.Core.UseCases;

/// <summary>
/// Use case for retrieving a single product by its unique identifier.
/// </summary>
public interface IGetProductByIdUseCase
{
    /// <summary>
    /// Executes the search for a specific product.
    /// </summary>
    /// <param name="id">Product ID.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The product domain model or null if not found.</returns>
    Task<Product?> ExecuteAsync(int id, CancellationToken ct = default);
}
